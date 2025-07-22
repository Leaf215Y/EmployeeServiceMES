using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using SqlsugarService.Domain;
using SqlsugarService.Infrastructure.DbContext;

namespace SqlsugarService.API.Controllers
{
    /// <summary>
    /// 测试控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly SqlSugarDbContext _dbContext;
        private readonly ILogger<TestController> _logger;

        public TestController(SqlSugarDbContext dbContext, ILogger<TestController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        /// <summary>
        /// 测试数据库连接
        /// </summary>
        /// <returns></returns>
        [HttpGet("connection")]
        public IActionResult TestConnection()
        {
            try
            {
                // 检查配置信息
                var connectionConfig = _dbContext.Db.CurrentConnectionConfig;

                return Ok(new
                {
                    message = "数据库配置检查成功",
                    databaseType = connectionConfig.DbType.ToString(),
                    connectionString = connectionConfig.ConnectionString?.Split(';').FirstOrDefault()?.Split('=').LastOrDefault(),
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "数据库配置检查失败");
                return StatusCode(500, new { message = "数据库配置检查失败", error = ex.Message });
            }
        }

        /// <summary>
        /// 测试创建用户
        /// </summary>
        /// <returns></returns>
        [HttpPost("create-user")]
        public async Task<IActionResult> TestCreateUser()
        {
            try
            {
                var testUser = new Users
                {
                    Username = $"testuser_{DateTime.Now:yyyyMMddHHmmss}",
                    Email = $"test_{DateTime.Now:yyyyMMddHHmmss}@example.com",
                    DisplayName = "测试用户",
                    PasswordHash = "test123",
                    PasswordSalt = "test_salt",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedBy = "test",
                    UpdatedBy = "test"
                };

                await _dbContext.Db.Insertable(testUser).ExecuteCommandAsync();

                return Ok(new
                {
                    message = "测试用户创建成功",
                    userId = testUser.Id,
                    username = testUser.Username
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "测试创建用户失败");
                return StatusCode(500, new { message = "测试创建用户失败", error = ex.Message });
            }
        }

        /// <summary>
        /// 测试查询用户
        /// </summary>
        /// <returns></returns>
        [HttpGet("users")]
        public async Task<IActionResult> TestQueryUsers()
        {
            try
            {
                var users = await _dbContext.Db.Queryable<Users>()
                    .Where(u => !u.IsDeleted)
                    .Take(10)
                    .ToListAsync();

                return Ok(new
                {
                    message = "查询用户成功",
                    count = users.Count,
                    users = users
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "测试查询用户失败");
                return StatusCode(500, new { message = "测试查询用户失败", error = ex.Message });
            }
        }

        /// <summary>
        /// 获取数据库信息
        /// </summary>
        /// <returns></returns>
        [HttpGet("db-info")]
        public async Task<IActionResult> GetDatabaseInfo()
        {
            try
            {
                var userCount = await _dbContext.Db.Queryable<Users>().CountAsync();

                return Ok(new
                {
                    DatabaseExists = true,
                    TableCount = 1,
                    UserCount = userCount,
                    ConnectionString = _dbContext.Db.CurrentConnectionConfig.ConnectionString?.Split(';').FirstOrDefault()?.Split('=').LastOrDefault(),
                    DatabaseType = _dbContext.Db.CurrentConnectionConfig.DbType.ToString(),
                    Timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取数据库信息失败");
                return StatusCode(500, new { message = "获取数据库信息失败", error = ex.Message });
            }
        }
    }
}