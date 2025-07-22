using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SqlSugar;
using SqlsugarService.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourNamespace.Infrastructure.DbContext
{
    /// <summary>
    /// SqlSugar数据库上下文（PostgreSQL专用）
    /// </summary>
    public class SqlSugarDbContext : IDisposable
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SqlSugarDbContext> _logger;
        private readonly SqlSugarClient _db;

        public SqlSugarDbContext(IConfiguration configuration, ILogger<SqlSugarDbContext> logger)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("数据库连接字符串未配置。");

            _db = new SqlSugarClient(new ConnectionConfig
            {
                ConnectionString = connectionString,
                DbType = DbType.PostgreSQL,
                IsAutoCloseConnection = true,
                InitKeyType = InitKeyType.Attribute,
                // ConfigureExternalServices = new ConfigureExternalServices
                // {
                //     // 可选：自动驼峰转下划线
                //     EntityService = (prop, col) =>
                //     {
                //         col.DbColumnName = UtilMethods.ToUnderLine(col.DbColumnName);
                //     },
                //     // EntityNameService = (type, table) =>
                //     // {
                //     //     table.DbTableName = UtilMethods.ToUnderLine(table.DbTableName);
                //     // }
                // },
                MoreSettings = new ConnMoreSettings
                {
                    // 可选：不区分大小写LIKE
                    EnableILike = true
                }
            });

            // 日志与错误处理
            _db.Aop.OnLogExecuting = (sql, pars) =>
            {
                _logger.LogInformation($"SQL：{sql}");
                if (pars != null && pars.Length > 0)
                    _logger.LogInformation("参数：" + string.Join(", ", pars.Select(p => $"{p.ParameterName}={p.Value}")));
            };
            _db.Aop.OnError = (ex) =>
            {
                _logger.LogError(ex, "SqlSugar执行异常");
            };

            // 兼容时间类型
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

        // 自动建表
            _db.CodeFirst.InitTables<Users>();

            
        }

        public SqlSugarClient Db => _db;

        public void Dispose()
        {
            _db?.Dispose();
        }
    }
}
