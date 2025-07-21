//using Microsoft.Extensions.Logging;
//using SqlSugar;
//using SqlsugarService.Domain;
//using YourNamespace.Infrastructure.DbContext;

//namespace SqlsugarService.Infrastructure.Services
//{
//    /// <summary>
//    /// 数据库初始化服务
//    /// </summary>
//    public class DatabaseInitializer
//    {
//        private readonly SqlSugarDbContext _dbContext;
//        private readonly ILogger<DatabaseInitializer> _logger;

//        public DatabaseInitializer(SqlSugarDbContext dbContext, ILogger<DatabaseInitializer> logger)
//        {
//            _dbContext = dbContext;
//            _logger = logger;
//        }

//        /// <summary>
//        /// 初始化数据库
//        /// </summary>
//        public async Task InitializeDatabaseAsync()
//        {
//            try
//            {
//                _logger.LogInformation("开始初始化数据库...");

//                // 1. 创建数据库（如果不存在）
//                await CreateDatabaseIfNotExistsAsync();

//                // 2. 创建表（如果不存在）
//                await CreateTablesIfNotExistsAsync();

//                // 3. 初始化种子数据
//                await InitializeSeedDataAsync();

//                _logger.LogInformation("数据库初始化完成");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "数据库初始化失败");
//                throw;
//            }
//        }

//        /// <summary>
//        /// 创建数据库（如果不存在）
//        /// </summary>
//        private async Task CreateDatabaseIfNotExistsAsync()
//        {
//            try
//            {
//                // 检查数据库是否存在
//                var dbExists = await _dbContext.Db.DbMaintenance.IsAnyDatabaseAsync();
//                if (!dbExists)
//                {
//                    _logger.LogInformation("数据库不存在，正在创建...");
//                    await _dbContext.Db.DbMaintenance.CreateDatabaseAsync();
//                    _logger.LogInformation("数据库创建成功");
//                }
//                else
//                {
//                    _logger.LogInformation("数据库已存在");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "创建数据库时发生错误");
//                throw;
//            }
//        }

//        /// <summary>
//        /// 创建表（如果不存在）
//        /// </summary>
//        private async Task CreateTablesIfNotExistsAsync()
//        {
//            try
//            {
//                _logger.LogInformation("开始创建表...");

//                // 获取所有实体类型
//                var entityTypes = new Type[]
//                {
//                    typeof(Users),
//                    // 在这里添加更多实体类型
//                };

//                // 创建表
//                foreach (var entityType in entityTypes)
//                {
//                    var tableExists = await _dbContext.Db.DbMaintenance.IsAnyTableAsync(entityType.Name);
//                    if (!tableExists)
//                    {
//                        _logger.LogInformation($"创建表: {entityType.Name}");
//                        await _dbContext.Db.CodeFirst.InitTablesAsync(entityType);
//                    }
//                    else
//                    {
//                        _logger.LogInformation($"表 {entityType.Name} 已存在");
//                    }
//                }

//                _logger.LogInformation("表创建完成");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "创建表时发生错误");
//                throw;
//            }
//        }

//        /// <summary>
//        /// 初始化种子数据
//        /// </summary>
//        private async Task InitializeSeedDataAsync()
//        {
//            try
//            {
//                _logger.LogInformation("开始初始化种子数据...");

//                // 检查是否已有数据
//                var userCount = await _dbContext.Db.Queryable<Users>().CountAsync();
//                if (userCount == 0)
//                {
//                    _logger.LogInformation("创建默认管理员用户...");
                    
//                    // 创建默认管理员用户
//                    var adminUser = new Users
//                    {
//                        Username = "admin",
//                        Email = "admin@example.com",
//                        DisplayName = "系统管理员",
//                        PasswordHash = "admin123", // 实际项目中应该使用加密的密码
//                        PasswordSalt = "default_salt", // 实际项目中应该使用随机盐值
//                        CreatedAt = DateTime.UtcNow,
//                        UpdatedAt = DateTime.UtcNow,
//                        CreatedBy = "system",
//                        UpdatedBy = "system"
//                    };

//                    await _dbContext.Db.Insertable(adminUser).ExecuteCommandAsync();
//                    _logger.LogInformation("默认管理员用户创建成功");
//                }
//                else
//                {
//                    _logger.LogInformation("种子数据已存在，跳过初始化");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "初始化种子数据时发生错误");
//                throw;
//            }
//        }

//        /// <summary>
//        /// 重置数据库（谨慎使用）
//        /// </summary>
//        public async Task ResetDatabaseAsync()
//        {
//            try
//            {
//                _logger.LogWarning("开始重置数据库...");

//                // 删除所有表
//                await _dbContext.Db.DbMaintenance.DropAllTableAsync();

//                // 重新创建表
//                await CreateTablesIfNotExistsAsync();

//                // 重新初始化种子数据
//                await InitializeSeedDataAsync();

//                _logger.LogInformation("数据库重置完成");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "重置数据库时发生错误");
//                throw;
//            }
//        }
//    }
//} 