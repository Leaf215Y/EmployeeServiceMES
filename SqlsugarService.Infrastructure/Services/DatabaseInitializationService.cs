using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SqlsugarService.Infrastructure.DbContext;

namespace SqlsugarService.Infrastructure.Services
{
    /// <summary>
    /// 数据库初始化服务
    /// 提供手动初始化数据库表的功能
    /// </summary>
    public class DatabaseInitializationService
    {
        private readonly SqlSugarDbContext _dbContext;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DatabaseInitializationService> _logger;

        public DatabaseInitializationService(
            SqlSugarDbContext dbContext,
            IConfiguration configuration,
            ILogger<DatabaseInitializationService> logger)
        {
            _dbContext = dbContext;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// 手动初始化所有表
        /// </summary>
        /// <param name="forceRecreate">是否强制重新创建表</param>
        /// <returns></returns>
        public async Task<bool> InitializeTablesAsync(bool forceRecreate = false)
        {
            try
            {
                _logger.LogInformation("开始手动初始化数据库表...");

                // 临时修改配置以启用建表
                var originalConfig = _configuration["Database:EnableAutoCreateTables"];
                var originalMode = _configuration["Database:CreateMode"];

                // 设置临时配置
                _configuration["Database:EnableAutoCreateTables"] = "true";
                _configuration["Database:CreateMode"] = forceRecreate ? "Always" : "IfNotExists";

                // 创建新的DbContext实例来执行初始化
                using var tempDbContext = new SqlSugarDbContext(_configuration, _logger);

                // 恢复原始配置
                if (originalConfig != null)
                    _configuration["Database:EnableAutoCreateTables"] = originalConfig;
                if (originalMode != null)
                    _configuration["Database:CreateMode"] = originalMode;

                _logger.LogInformation("数据库表初始化完成");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "数据库表初始化失败");
                return false;
            }
        }

        /// <summary>
        /// 检查数据库连接
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CheckDatabaseConnectionAsync()
        {
            try
            {
                await _dbContext.Db.Ado.GetDataTableAsync("SELECT 1");
                _logger.LogInformation("数据库连接正常");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "数据库连接失败");
                return false;
            }
        }

        /// <summary>
        /// 获取数据库中所有表的信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> GetAllTablesAsync()
        {
            try
            {
                var tables = _dbContext.Db.DbMaintenance.GetTableInfoList();
                return tables.Select(t => t.Name).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取表信息失败");
                return new List<string>();
            }
        }
    }
}