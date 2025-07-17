using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;

namespace AuthService.Application.Examples;

/// <summary>
/// BaseRepository使用示例
/// 展示如何使用通用仓储进行各种数据操作
/// </summary>
public class BaseRepositoryUsageExamples
{
    private readonly IBaseRepository<User, Guid> _userRepository;
    private readonly IBaseRepository<DynamicApiEndpoint, Guid> _endpointRepository;

    public BaseRepositoryUsageExamples(
        IBaseRepository<User, Guid> userRepository,
        IBaseRepository<DynamicApiEndpoint, Guid> endpointRepository)
    {
        _userRepository = userRepository;
        _endpointRepository = endpointRepository;
    }

    #region 基础CRUD操作示例

    /// <summary>
    /// 创建用户示例
    /// </summary>
    public async Task<User> CreateUserExample()
    {
        var user = new User
        {
            Username = "john.doe",
            Email = "john.doe@example.com",
            DisplayName = "John Doe",
            Roles = new List<string> { "User" },
            IsActive = true,
            CreatedBy = "system"
        };

        // 一行代码完成创建，自动处理ID生成、审计字段等
        return await _userRepository.CreateAsync(user);
    }

    /// <summary>
    /// 获取用户示例
    /// </summary>
    public async Task<User?> GetUserExample(Guid userId)
    {
        // 一行代码获取用户，自动过滤软删除的记录
        return await _userRepository.GetByIdAsync(userId);
    }

    /// <summary>
    /// 更新用户示例
    /// </summary>
    public async Task<User> UpdateUserExample(Guid userId, string newEmail)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) throw new InvalidOperationException("用户不存在");

        user.Email = newEmail;
        user.UpdatedBy = "admin";

        // 一行代码完成更新，自动处理UpdatedAt字段
        return await _userRepository.UpdateAsync(user);
    }

    /// <summary>
    /// 删除用户示例（软删除）
    /// </summary>
    public async Task<bool> DeleteUserExample(Guid userId)
    {
        // 一行代码完成软删除，自动设置IsDeleted、DeletedAt等字段
        return await _userRepository.DeleteAsync(userId, "admin");
    }

    #endregion

    #region 查询操作示例

    /// <summary>
    /// 条件查询示例
    /// </summary>
    public async Task<IEnumerable<User>> QueryUsersExample()
    {
        // 查询活跃用户
        var activeUsers = await _userRepository.FindAsync(
            "IsActive = @IsActive",
            new { IsActive = true });

        // 查询特定角色的用户
        var adminUsers = await _userRepository.FindAsync(
            "Roles @> @Role AND CreatedAt >= @StartDate",
            new { Role = "[\"Admin\"]", StartDate = DateTime.UtcNow.AddDays(-30) });

        return activeUsers;
    }

    /// <summary>
    /// 分页查询示例
    /// </summary>
    public async Task<(IEnumerable<User> Users, int TotalCount)> PagedQueryExample()
    {
        // 分页查询用户，支持条件过滤和排序
        return await _userRepository.GetPagedAsync(
            pageNumber: 1,
            pageSize: 20,
            whereClause: "Roles && @Roles AND IsActive = @IsActive",
            orderBy: "CreatedAt DESC, Username ASC",
            parameters: new
            {
                Roles = new[] { "Admin", "Manager" },
                IsActive = true
            });
    }

    /// <summary>
    /// 存在性检查示例
    /// </summary>
    public async Task<bool> ExistenceCheckExample(string username, string email)
    {
        // 检查用户名是否存在
        var usernameExists = await _userRepository.ExistsAsync(
            "Username = @Username",
            new { Username = username });

        // 检查邮箱是否存在
        var emailExists = await _userRepository.ExistsAsync(
            "Email = @Email",
            new { Email = email });

        return usernameExists || emailExists;
    }

    /// <summary>
    /// 统计查询示例
    /// </summary>
    public async Task<Dictionary<string, int>> StatisticsExample()
    {
        var stats = new Dictionary<string, int>();

        // 总用户数
        stats["TotalUsers"] = await _userRepository.CountAsync();

        // 活跃用户数
        stats["ActiveUsers"] = await _userRepository.CountAsync(
            "IsActive = @IsActive",
            new { IsActive = true });

        // 今日注册用户数
        stats["TodayRegistrations"] = await _userRepository.CountAsync(
            "DATE(CreatedAt) = CURRENT_DATE");

        // 管理员数量
        stats["AdminCount"] = await _userRepository.CountAsync(
            "Roles @> @Role",
            new { Role = "[\"Admin\"]" });

        return stats;
    }

    #endregion

    #region 批量操作示例

    /// <summary>
    /// 批量创建示例
    /// </summary>
    public async Task<IEnumerable<User>> BatchCreateExample()
    {
        var users = new List<User>
        {
            new() { Username = "user1", Email = "user1@example.com", DisplayName = "User 1" },
            new() { Username = "user2", Email = "user2@example.com", DisplayName = "User 2" },
            new() { Username = "user3", Email = "user3@example.com", DisplayName = "User 3" }
        };

        // 一行代码批量创建，自动处理所有审计字段
        return await _userRepository.CreateBatchAsync(users);
    }

    /// <summary>
    /// 批量更新示例
    /// </summary>
    public async Task<IEnumerable<User>> BatchUpdateExample(IEnumerable<Guid> userIds)
    {
        var users = new List<User>();

        foreach (var userId in userIds)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user != null)
            {
                user.IsActive = true;
                user.UpdatedBy = "batch-operation";
                users.Add(user);
            }
        }

        // 一行代码批量更新
        return await _userRepository.UpdateBatchAsync(users);
    }

    /// <summary>
    /// 批量删除示例
    /// </summary>
    public async Task<int> BatchDeleteExample(IEnumerable<Guid> userIds)
    {
        // 一行代码批量软删除
        return await _userRepository.DeleteBatchAsync(userIds, "admin");
    }

    #endregion

    #region 事务操作示例

    /// <summary>
    /// 事务操作示例
    /// </summary>
    public async Task<bool> TransactionExample(User user, DynamicApiEndpoint endpoint)
    {
        // 在事务中执行多个操作，确保数据一致性
        return await _userRepository.ExecuteInTransactionAsync(async () =>
        {
            // 创建用户
            var createdUser = await _userRepository.CreateAsync(user);

            // 为用户创建专属API端点
            endpoint.CreatedBy = createdUser.Username;
            endpoint.TenantId = createdUser.TenantId;
            var createdEndpoint = await _endpointRepository.CreateAsync(endpoint);

            // 如果任何操作失败，整个事务会回滚
            return createdUser.Id != Guid.Empty && createdEndpoint.Id != Guid.Empty;
        });
    }

    #endregion

    #region 复杂查询示例

    /// <summary>
    /// 复杂查询示例 - 用户活跃度分析
    /// </summary>
    public async Task<object> UserActivityAnalysisExample()
    {
        // 使用原生SQL进行复杂查询
        var recentActiveUsers = await _userRepository.FindAsync(@"
            LastLoginAt >= @StartDate
            AND IsActive = @IsActive
            AND Roles && @Roles",
            new
            {
                StartDate = DateTime.UtcNow.AddDays(-7),
                IsActive = true,
                Roles = new[] { "User", "Manager" }
            });

        return new
        {
            Count = recentActiveUsers.Count(),
            Users = recentActiveUsers.Select(u => new
            {
                u.Username,
                u.Email,
                u.LastLoginAt,
                DaysSinceLastLogin = (DateTime.UtcNow - (u.LastLoginAt ?? DateTime.UtcNow)).Days
            })
        };
    }

    /// <summary>
    /// 多条件搜索示例
    /// </summary>
    public async Task<(IEnumerable<User> Results, int TotalCount)> AdvancedSearchExample(
        string? searchTerm = null,
        string? role = null,
        DateTime? createdAfter = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 20)
    {
        var conditions = new List<string>();
        var parameters = new Dictionary<string, object>();

        // 动态构建查询条件
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            conditions.Add("(Username ILIKE @SearchTerm OR Email ILIKE @SearchTerm OR DisplayName ILIKE @SearchTerm)");
            parameters.Add("SearchTerm", $"%{searchTerm}%");
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            conditions.Add("Roles @> @Role");
            parameters.Add("Role", $"[\"{role}\"]");
        }

        if (createdAfter.HasValue)
        {
            conditions.Add("CreatedAt >= @CreatedAfter");
            parameters.Add("CreatedAfter", createdAfter.Value);
        }

        if (isActive.HasValue)
        {
            conditions.Add("IsActive = @IsActive");
            parameters.Add("IsActive", isActive.Value);
        }

        var whereClause = conditions.Any() ? string.Join(" AND ", conditions) : null;

        return await _userRepository.GetPagedAsync(
            pageNumber: pageNumber,
            pageSize: pageSize,
            whereClause: whereClause,
            orderBy: "CreatedAt DESC",
            parameters: parameters);
    }

    #endregion
}
