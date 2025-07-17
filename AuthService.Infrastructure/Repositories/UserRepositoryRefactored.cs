using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AuthService.Infrastructure.Repositories;

/// <summary>
/// 用户仓储实现类（重构版本）
/// 展示如何使用BaseRepository简化代码
/// </summary>
public class UserRepositoryRefactored : BaseRepository<User, Guid>, IUserRepository
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="configuration">配置</param>
    /// <param name="logger">日志记录器</param>
    public UserRepositoryRefactored(IConfiguration configuration, ILogger<UserRepositoryRefactored> logger)
        : base(configuration, logger)
    {
    }

    /// <summary>
    /// 获取表名
    /// </summary>
    protected override string GetTableName()
    {
        return "Users";
    }

    #region 业务特定方法

    /// <summary>
    /// 根据用户名获取用户
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户实体</returns>
    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await FindFirstAsync("Username = @Username", new { Username = username }, cancellationToken);
    }

    /// <summary>
    /// 根据邮箱获取用户
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户实体</returns>
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await FindFirstAsync("Email = @Email", new { Email = email }, cancellationToken);
    }

    /// <summary>
    /// 检查用户名是否存在
    /// </summary>
    /// <param name="username">用户名</param>
    /// <param name="excludeUserId">排除的用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    public async Task<bool> ExistsByUsernameAsync(string username, Guid? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var whereClause = "Username = @Username";
        object parameters = new { Username = username };

        if (excludeUserId.HasValue)
        {
            whereClause += " AND Id != @ExcludeUserId";
            parameters = new { Username = username, ExcludeUserId = excludeUserId.Value };
        }

        return await ExistsAsync(whereClause, parameters, cancellationToken);
    }

    /// <summary>
    /// 检查邮箱是否存在
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <param name="excludeUserId">排除的用户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否存在</returns>
    public async Task<bool> ExistsByEmailAsync(string email, Guid? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var whereClause = "Email = @Email";
        object parameters = new { Email = email };

        if (excludeUserId.HasValue)
        {
            whereClause += " AND Id != @ExcludeUserId";
            parameters = new { Email = email, ExcludeUserId = excludeUserId.Value };
        }

        return await ExistsAsync(whereClause, parameters, cancellationToken);
    }

    /// <summary>
    /// 根据角色获取用户列表
    /// </summary>
    /// <param name="role">角色</param>
    /// <param name="tenantId">租户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户列表</returns>
    public async Task<IEnumerable<User>> GetByRoleAsync(string role, string? tenantId = null, CancellationToken cancellationToken = default)
    {
        var whereClause = "Role = @Role";
        object parameters = new { Role = role };

        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            whereClause += " AND TenantId = @TenantId";
            parameters = new { Role = role, TenantId = tenantId };
        }

        return await FindAsync(whereClause, parameters, cancellationToken);
    }

    /// <summary>
    /// 根据权限获取用户列表
    /// </summary>
    /// <param name="permission">权限</param>
    /// <param name="tenantId">租户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户列表</returns>
    public async Task<IEnumerable<User>> GetByPermissionAsync(string permission, string? tenantId = null, CancellationToken cancellationToken = default)
    {
        var whereClause = "Permissions @> @Permission";
        object parameters = new { Permission = $"[\"{permission}\"]" };

        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            whereClause += " AND TenantId = @TenantId";
            parameters = new { Permission = $"[\"{permission}\"]", TenantId = tenantId };
        }

        return await FindAsync(whereClause, parameters, cancellationToken);
    }

    /// <summary>
    /// 获取用户统计信息
    /// </summary>
    /// <param name="tenantId">租户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>统计信息</returns>
    public async Task<UserStatistics> GetStatisticsAsync(string? tenantId = null, CancellationToken cancellationToken = default)
    {
        var whereClause = string.IsNullOrWhiteSpace(tenantId) ? "1=1" : "TenantId = @TenantId";
        var parameters = string.IsNullOrWhiteSpace(tenantId) ? null : new { TenantId = tenantId };

        var totalUsers = await CountAsync(whereClause, parameters, cancellationToken);
        var activeUsers = await CountAsync($"{whereClause} AND IsActive = true", parameters, cancellationToken);
        var todayRegistrations = await CountAsync($"{whereClause} AND DATE(CreatedAt) = CURRENT_DATE", parameters, cancellationToken);

        return new UserStatistics
        {
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            LockedUsers = 0, // 需要单独查询
            EmailVerifiedUsers = 0, // 需要单独查询
            PhoneVerifiedUsers = 0, // 需要单独查询
            TodayNewUsers = todayRegistrations,
            WeekNewUsers = 0, // 需要单独查询
            MonthNewUsers = 0, // 需要单独查询
            ActiveUsersLast30Days = 0 // 需要单独查询
        };
    }

    /// <summary>
    /// 分页获取用户列表（带搜索）
    /// </summary>
    /// <param name="pageNumber">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="searchTerm">搜索关键词</param>
    /// <param name="role">角色过滤</param>
    /// <param name="tenantId">租户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<(IEnumerable<User> Users, int TotalCount)> GetPagedUsersAsync(
        int pageNumber = 1,
        int pageSize = 20,
        string? searchTerm = null,
        string? role = null,
        string? tenantId = null,
        CancellationToken cancellationToken = default)
    {
        var conditions = new List<string>();
        var parameters = new Dictionary<string, object>();

        // 搜索条件
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            conditions.Add("(Username ILIKE @SearchTerm OR Email ILIKE @SearchTerm OR DisplayName ILIKE @SearchTerm)");
            parameters.Add("SearchTerm", $"%{searchTerm}%");
        }

        // 角色过滤
        if (!string.IsNullOrWhiteSpace(role))
        {
            conditions.Add("Roles @> @Role");
            parameters.Add("Role", $"[\"{role}\"]");
        }

        // 租户过滤
        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            conditions.Add("TenantId = @TenantId");
            parameters.Add("TenantId", tenantId);
        }

        var whereClause = conditions.Any() ? string.Join(" AND ", conditions) : null;
        var orderBy = "CreatedAt DESC";

        return await GetPagedAsync(pageNumber, pageSize, whereClause, orderBy, parameters, cancellationToken);
    }

    #endregion

    #region 批量操作示例

    /// <summary>
    /// 批量激活用户
    /// </summary>
    /// <param name="userIds">用户ID列表</param>
    /// <param name="activatedBy">激活者</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>激活的用户数量</returns>
    public async Task<int> BatchActivateUsersAsync(IEnumerable<Guid> userIds, string? activatedBy = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteInTransactionAsync(async () =>
        {
            var users = new List<User>();
            foreach (var userId in userIds)
            {
                var user = await GetByIdAsync(userId, cancellationToken);
                if (user != null)
                {
                    user.IsActive = true;
                    user.UpdatedBy = activatedBy;
                    users.Add(user);
                }
            }

            if (users.Any())
            {
                await UpdateBatchAsync(users, cancellationToken);
            }

            return users.Count;
        }, cancellationToken);
    }

    /// <summary>
    /// 获取最近登录的用户
    /// </summary>
    /// <param name="count">数量</param>
    /// <param name="tenantId">租户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户列表</returns>
    public async Task<IEnumerable<User>> GetRecentlyLoggedInAsync(int count = 10, string? tenantId = null, CancellationToken cancellationToken = default)
    {
        var whereClause = "LastLoginAt IS NOT NULL AND IsActive = true";
        object? parameters = null;

        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            whereClause += " AND TenantId = @TenantId";
            parameters = new { TenantId = tenantId };
        }

        var orderBy = "LastLoginAt DESC";
        var (users, _) = await GetPagedAsync(1, count, whereClause, orderBy, parameters, cancellationToken);
        return users;
    }

    /// <summary>
    /// 获取锁定的用户
    /// </summary>
    /// <param name="tenantId">租户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户列表</returns>
    public async Task<IEnumerable<User>> GetLockedUsersAsync(string? tenantId = null, CancellationToken cancellationToken = default)
    {
        var whereClause = "IsLocked = true";
        object? parameters = null;

        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            whereClause += " AND TenantId = @TenantId";
            parameters = new { TenantId = tenantId };
        }

        return await FindAsync(whereClause, parameters, cancellationToken);
    }

    /// <summary>
    /// 分页获取用户（接口要求的方法）
    /// </summary>
    /// <param name="pageNumber">页码</param>
    /// <param name="pageSize">每页大小</param>
    /// <param name="searchTerm">搜索关键词</param>
    /// <param name="tenantId">租户ID</param>
    /// <param name="isActive">是否激活</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<(IEnumerable<User> Users, int TotalCount)> GetPagedAsync(
        int pageNumber = 1,
        int pageSize = 20,
        string? searchTerm = null,
        string? tenantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var conditions = new List<string>();
        var parameters = new Dictionary<string, object>();

        // 搜索条件
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            conditions.Add("(Username ILIKE @SearchTerm OR Email ILIKE @SearchTerm OR DisplayName ILIKE @SearchTerm)");
            parameters.Add("SearchTerm", $"%{searchTerm}%");
        }

        // 租户过滤
        if (!string.IsNullOrWhiteSpace(tenantId))
        {
            conditions.Add("TenantId = @TenantId");
            parameters.Add("TenantId", tenantId);
        }

        // 激活状态过滤
        if (isActive.HasValue)
        {
            conditions.Add("IsActive = @IsActive");
            parameters.Add("IsActive", isActive.Value);
        }

        var whereClause = conditions.Any() ? string.Join(" AND ", conditions) : null;
        var orderBy = "CreatedAt DESC";

        return await GetPagedAsync(pageNumber, pageSize, whereClause, orderBy, parameters, cancellationToken);
    }

    /// <summary>
    /// 搜索用户
    /// </summary>
    /// <param name="keyword">搜索关键词</param>
    /// <param name="page">页码</param>
    /// <param name="size">每页大小</param>
    /// <param name="tenantId">租户ID</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>搜索结果</returns>
    public async Task<(IEnumerable<User> Users, int TotalCount)> SearchAsync(
        string keyword,
        int page = 1,
        int size = 10,
        string? tenantId = null,
        CancellationToken cancellationToken = default)
    {
        return await GetPagedAsync(page, size, keyword, tenantId, null, cancellationToken);
    }

    #endregion
}
