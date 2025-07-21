using Microsoft.AspNetCore.Mvc;
using SqlsugarService.Domain;
using SqlSugar;
using YourNamespace.Infrastructure.DbContext;

namespace SqlsugarService.API.Controllers
{
    /// <summary>
    /// 用户管理控制器
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly SqlSugarDbContext _dbContext;
        private readonly ILogger<UsersController> _logger;

        public UsersController(SqlSugarDbContext dbContext, ILogger<UsersController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        /// <summary>
        /// 获取所有用户
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _dbContext.Db.Queryable<Users>()
                    .Where(u => !u.IsDeleted)
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户列表失败");
                return StatusCode(500, new { message = "获取用户列表失败", error = ex.Message });
            }
        }

        /// <summary>
        /// 根据ID获取用户
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            try
            {
                var user = await _dbContext.Db.Queryable<Users>()
                    .Where(u => u.Id == id && !u.IsDeleted)
                    .FirstAsync();

                if (user == null)
                {
                    return NotFound(new { message = "用户不存在" });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "获取用户失败");
                return StatusCode(500, new { message = "获取用户失败", error = ex.Message });
            }
        }

        /// <summary>
        /// 创建新用户
        /// </summary>
        /// <param name="user">用户信息</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] Users user)
        {
            try
            {
                if (user == null)
                {
                    return BadRequest(new { message = "用户信息不能为空" });
                }

                // 检查用户名是否已存在
                var existingUser = await _dbContext.Db.Queryable<Users>()
                    .Where(u => u.Username == user.Username && !u.IsDeleted)
                    .FirstAsync();

                if (existingUser != null)
                {
                    return BadRequest(new { message = "用户名已存在" });
                }

                // 设置创建时间
                user.CreatedAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;
                user.CreatedBy = "system";
                user.UpdatedBy = "system";

                await _dbContext.Db.Insertable(user).ExecuteCommandAsync();

                return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "创建用户失败");
                return StatusCode(500, new { message = "创建用户失败", error = ex.Message });
            }
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <param name="user">更新的用户信息</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(Guid id, [FromBody] Users user)
        {
            try
            {
                if (user == null)
                {
                    return BadRequest(new { message = "用户信息不能为空" });
                }

                var existingUser = await _dbContext.Db.Queryable<Users>()
                    .Where(u => u.Id == id && !u.IsDeleted)
                    .FirstAsync();

                if (existingUser == null)
                {
                    return NotFound(new { message = "用户不存在" });
                }

                // 更新用户信息
                existingUser.Username = user.Username;
                existingUser.Email = user.Email;
                existingUser.DisplayName = user.DisplayName;
                existingUser.UpdatedAt = DateTime.UtcNow;
                existingUser.UpdatedBy = "system";

                await _dbContext.Db.Updateable(existingUser).ExecuteCommandAsync();

                return Ok(existingUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "更新用户失败");
                return StatusCode(500, new { message = "更新用户失败", error = ex.Message });
            }
        }

        /// <summary>
        /// 删除用户（软删除）
        /// </summary>
        /// <param name="id">用户ID</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            try
            {
                var user = await _dbContext.Db.Queryable<Users>()
                    .Where(u => u.Id == id && !u.IsDeleted)
                    .FirstAsync();

                if (user == null)
                {
                    return NotFound(new { message = "用户不存在" });
                }

                // 软删除
                user.MarkAsDeleted("system");
                await _dbContext.Db.Updateable(user).ExecuteCommandAsync();

                return Ok(new { message = "用户删除成功" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "删除用户失败");
                return StatusCode(500, new { message = "删除用户失败", error = ex.Message });
            }
        }
    }
} 