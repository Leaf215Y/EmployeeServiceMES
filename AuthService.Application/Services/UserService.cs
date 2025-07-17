using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace AuthService.Application.Services;

/// <summary>
/// 用户服务实现
/// 包含用户管理的核心业务逻辑
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    /// <summary>
    /// 获取分页用户列表
    /// </summary>
    public async Task<(IEnumerable<User> Users, int TotalCount)> GetUsersAsync(
        int page = 1,
        int size = 10,
        string? tenantId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("获取用户列表，页码: {Page}, 大小: {Size}, 租户: {TenantId}", page, size, tenantId);

            // 验证分页参数
            if (page < 1) page = 1;
            if (size < 1 || size > 100) size = 10;

            var result = await _userRepository.GetPagedAsync(page, size, null, tenantId, null, cancellationToken);

            _logger.LogInformation("成功获取用户列表，返回 {Count} 条记录，总计 {Total} 条",
                result.Users.Count(), result.TotalCount);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取用户列表失败，页码: {Page}, 大小: {Size}", page, size);
            throw;
        }
    }

    /// <summary>
    /// 根据ID获取用户
    /// </summary>
    public async Task<User?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("根据ID获取用户: {UserId}", id);
            return await _userRepository.GetByIdAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "根据ID获取用户失败: {UserId}", id);
            throw;
        }
    }

    /// <summary>
    /// 根据用户名获取用户
    /// </summary>
    public async Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("根据用户名获取用户: {Username}", username);
            return await _userRepository.GetByUsernameAsync(username, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "根据用户名获取用户失败: {Username}", username);
            throw;
        }
    }

    /// <summary>
    /// 根据邮箱获取用户
    /// </summary>
    public async Task<User?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("根据邮箱获取用户: {Email}", email);
            return await _userRepository.GetByEmailAsync(email, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "根据邮箱获取用户失败: {Email}", email);
            throw;
        }
    }

    /// <summary>
    /// 创建新用户
    /// </summary>
    public async Task<User> CreateUserAsync(
        string username,
        string email,
        string password,
        string? displayName = null,
        string? tenantId = null,
        IEnumerable<string>? roles = null,
        string? createdBy = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("创建新用户: {Username}, {Email}", username, email);

            // 验证输入参数
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("用户名不能为空", nameof(username));
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("邮箱不能为空", nameof(email));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("密码不能为空", nameof(password));

            // 检查用户名是否已存在
            var existingUser = await _userRepository.GetByUsernameAsync(username, cancellationToken);
            if (existingUser != null)
            {
                throw new InvalidOperationException($"用户名 '{username}' 已存在");
            }

            // 检查邮箱是否已存在
            existingUser = await _userRepository.GetByEmailAsync(email, cancellationToken);
            if (existingUser != null)
            {
                throw new InvalidOperationException($"邮箱 '{email}' 已存在");
            }

            // 生成密码哈希和盐值
            var (passwordHash, passwordSalt) = HashPassword(password);

            // 创建用户实体
            var user = new User
            {
                Username = username,
                Email = email,
                DisplayName = displayName ?? username,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                IsActive = true,
                IsEmailVerified = false,
                IsPhoneVerified = false,
                IsLocked = false,
                FailedLoginAttempts = 0,
                Roles = roles?.ToList() ?? new List<string> { "User" },
                Permissions = new List<string>(),
                TenantId = tenantId,
                CreatedBy = createdBy ?? "system",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user, cancellationToken);

            _logger.LogInformation("成功创建用户: {UserId}, {Username}", createdUser.Id, createdUser.Username);
            return createdUser;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建用户失败: {Username}, {Email}", username, email);
            throw;
        }
    }

    /// <summary>
    /// 更新用户信息
    /// </summary>
    public async Task<User?> UpdateUserAsync(
        Guid id,
        string? displayName = null,
        string? email = null,
        bool? isActive = null,
        IEnumerable<string>? roles = null,
        string? updatedBy = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("更新用户信息: {UserId}", id);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("用户不存在: {UserId}", id);
                return null;
            }

            // 如果要更新邮箱，检查邮箱是否已被其他用户使用
            if (!string.IsNullOrWhiteSpace(email) && email != user.Email)
            {
                var existingUser = await _userRepository.GetByEmailAsync(email, cancellationToken);
                if (existingUser != null && existingUser.Id != id)
                {
                    throw new InvalidOperationException($"邮箱 '{email}' 已被其他用户使用");
                }
                user.Email = email;
                user.IsEmailVerified = false; // 邮箱变更后需要重新验证
            }

            // 更新其他字段
            if (!string.IsNullOrWhiteSpace(displayName))
                user.DisplayName = displayName;

            if (isActive.HasValue)
                user.IsActive = isActive.Value;

            if (roles != null)
                user.Roles = roles.ToList();

            user.UpdatedBy = updatedBy ?? "system";
            user.UpdatedAt = DateTime.UtcNow;

            var updatedUser = await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("成功更新用户: {UserId}", id);
            return updatedUser;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新用户失败: {UserId}", id);
            throw;
        }
    }

    /// <summary>
    /// 删除用户（软删除）
    /// </summary>
    public async Task<bool> DeleteUserAsync(Guid id, string? deletedBy = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("删除用户: {UserId}", id);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("用户不存在: {UserId}", id);
                return false;
            }

            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;
            user.DeletedBy = deletedBy ?? "system";
            user.IsActive = false; // 删除时同时设为非活跃状态

            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("成功删除用户: {UserId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除用户失败: {UserId}", id);
            throw;
        }
    }

    /// <summary>
    /// 验证用户密码
    /// </summary>
    public async Task<(bool IsValid, User? User)> ValidateUserAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("验证用户密码: {Username}", username);

            var user = await _userRepository.GetByUsernameAsync(username, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("用户不存在: {Username}", username);
                return (false, null);
            }

            if (!user.IsActive)
            {
                _logger.LogWarning("用户已被禁用: {Username}", username);
                return (false, null);
            }

            if (user.IsLocked && user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
            {
                _logger.LogWarning("用户已被锁定: {Username}, 锁定到: {LockoutEnd}", username, user.LockoutEnd);
                return (false, null);
            }

            // 验证密码
            var isPasswordValid = VerifyPassword(password, user.PasswordHash, user.PasswordSalt);

            if (isPasswordValid)
            {
                // 密码正确，重置失败次数，更新最后登录时间
                user.FailedLoginAttempts = 0;
                user.LastLoginAt = DateTime.UtcNow;
                user.IsLocked = false;
                user.LockoutEnd = null;

                await _userRepository.UpdateAsync(user, cancellationToken);

                _logger.LogInformation("用户密码验证成功: {Username}", username);
                return (true, user);
            }
            else
            {
                // 密码错误，增加失败次数
                user.FailedLoginAttempts++;

                // 如果失败次数超过限制，锁定账户
                if (user.FailedLoginAttempts >= 5)
                {
                    user.IsLocked = true;
                    user.LockoutEnd = DateTime.UtcNow.AddMinutes(30); // 锁定30分钟
                    _logger.LogWarning("用户因多次密码错误被锁定: {Username}", username);
                }

                await _userRepository.UpdateAsync(user, cancellationToken);

                _logger.LogWarning("用户密码验证失败: {Username}, 失败次数: {FailedAttempts}",
                    username, user.FailedLoginAttempts);
                return (false, null);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证用户密码失败: {Username}", username);
            throw;
        }
    }

    /// <summary>
    /// 生成密码哈希和盐值
    /// </summary>
    private (string Hash, string Salt) HashPassword(string password)
    {
        // 生成随机盐值
        var saltBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(saltBytes);
        }
        var salt = Convert.ToBase64String(saltBytes);

        // 使用PBKDF2生成密码哈希
        using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256);
        var hashBytes = pbkdf2.GetBytes(32);
        var hash = Convert.ToBase64String(hashBytes);

        return (hash, salt);
    }

    /// <summary>
    /// 验证密码
    /// </summary>
    private bool VerifyPassword(string password, string hash, string salt)
    {
        try
        {
            var saltBytes = Convert.FromBase64String(salt);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256);
            var hashBytes = pbkdf2.GetBytes(32);
            var computedHash = Convert.ToBase64String(hashBytes);

            return computedHash == hash;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 更改用户密码
    /// </summary>
    public async Task<bool> ChangePasswordAsync(Guid id, string oldPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("更改用户密码: {UserId}", id);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("用户不存在: {UserId}", id);
                return false;
            }

            // 验证旧密码
            if (!VerifyPassword(oldPassword, user.PasswordHash, user.PasswordSalt))
            {
                _logger.LogWarning("旧密码验证失败: {UserId}", id);
                return false;
            }

            // 生成新密码哈希
            var (newHash, newSalt) = HashPassword(newPassword);
            user.PasswordHash = newHash;
            user.PasswordSalt = newSalt;
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("成功更改用户密码: {UserId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更改用户密码失败: {UserId}", id);
            throw;
        }
    }

    /// <summary>
    /// 重置用户密码
    /// </summary>
    public async Task<bool> ResetPasswordAsync(Guid id, string newPassword, string? resetBy = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("重置用户密码: {UserId}", id);

            var user = await _userRepository.GetByIdAsync(id, cancellationToken);
            if (user == null)
            {
                _logger.LogWarning("用户不存在: {UserId}", id);
                return false;
            }

            // 生成新密码哈希
            var (newHash, newSalt) = HashPassword(newPassword);
            user.PasswordHash = newHash;
            user.PasswordSalt = newSalt;
            user.FailedLoginAttempts = 0; // 重置失败次数
            user.IsLocked = false; // 解除锁定
            user.LockoutEnd = null;
            user.UpdatedBy = resetBy ?? "system";
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user, cancellationToken);

            _logger.LogInformation("成功重置用户密码: {UserId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "重置用户密码失败: {UserId}", id);
            throw;
        }
    }

    /// <summary>
    /// 获取用户统计信息
    /// </summary>
    public async Task<UserStatistics> GetUserStatisticsAsync(string? tenantId = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogDebug("获取用户统计信息，租户: {TenantId}", tenantId);
            return await _userRepository.GetStatisticsAsync(tenantId, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取用户统计信息失败");
            throw;
        }
    }

    /// <summary>
    /// 搜索用户
    /// </summary>
    public async Task<(IEnumerable<User> Users, int TotalCount)> SearchUsersAsync(
        string keyword,
        int page = 1,
        int size = 10,
        string? tenantId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("搜索用户: {Keyword}, 页码: {Page}, 大小: {Size}", keyword, page, size);

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await GetUsersAsync(page, size, tenantId, cancellationToken);
            }

            // 验证分页参数
            if (page < 1) page = 1;
            if (size < 1 || size > 100) size = 10;

            var result = await _userRepository.SearchAsync(keyword, page, size, tenantId, cancellationToken);

            _logger.LogInformation("搜索用户完成，关键词: {Keyword}, 返回 {Count} 条记录",
                keyword, result.Users.Count());

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "搜索用户失败: {Keyword}", keyword);
            throw;
        }
    }

    /// <summary>
    /// 用户登录
    /// </summary>
    public async Task<LoginResult> LoginAsync(LoginRequest loginRequest, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("用户登录尝试: {UsernameOrEmail}, IP: {ClientIp}",
                loginRequest.UsernameOrEmail, loginRequest.ClientIp);

            // 验证输入参数
            if (string.IsNullOrWhiteSpace(loginRequest.UsernameOrEmail))
            {
                return new LoginResult
                {
                    Success = false,
                    ErrorCode = "INVALID_INPUT",
                    ErrorMessage = "用户名或邮箱不能为空"
                };
            }

            if (string.IsNullOrWhiteSpace(loginRequest.Password))
            {
                return new LoginResult
                {
                    Success = false,
                    ErrorCode = "INVALID_INPUT",
                    ErrorMessage = "密码不能为空"
                };
            }

            // 根据输入判断是用户名还是邮箱登录
            User? user = null;
            if (IsEmailFormat(loginRequest.UsernameOrEmail))
            {
                user = await _userRepository.GetByEmailAsync(loginRequest.UsernameOrEmail, cancellationToken);
            }
            else
            {
                user = await _userRepository.GetByUsernameAsync(loginRequest.UsernameOrEmail, cancellationToken);
            }

            if (user == null)
            {
                _logger.LogWarning("登录失败：用户不存在 - {UsernameOrEmail}", loginRequest.UsernameOrEmail);
                return new LoginResult
                {
                    Success = false,
                    ErrorCode = "USER_NOT_FOUND",
                    ErrorMessage = "用户名或密码错误"
                };
            }

            // 检查用户状态
            if (!user.IsActive)
            {
                _logger.LogWarning("登录失败：用户已被禁用 - {Username}", user.Username);
                return new LoginResult
                {
                    Success = false,
                    ErrorCode = "USER_DISABLED",
                    ErrorMessage = "账户已被禁用，请联系管理员"
                };
            }

            if (user.IsDeleted)
            {
                _logger.LogWarning("登录失败：用户已被删除 - {Username}", user.Username);
                return new LoginResult
                {
                    Success = false,
                    ErrorCode = "USER_DELETED",
                    ErrorMessage = "账户不存在"
                };
            }

            // 检查账户锁定状态
            if (user.IsLocked && user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
            {
                var remainingTime = user.LockoutEnd.Value - DateTime.UtcNow;
                _logger.LogWarning("登录失败：账户已被锁定 - {Username}, 剩余时间: {RemainingMinutes}分钟",
                    user.Username, remainingTime.TotalMinutes);

                return new LoginResult
                {
                    Success = false,
                    ErrorCode = "ACCOUNT_LOCKED",
                    ErrorMessage = $"账户已被锁定，请在{remainingTime.TotalMinutes:F0}分钟后重试"
                };
            }

            // 验证密码
            var isPasswordValid = VerifyPassword(loginRequest.Password, user.PasswordHash, user.PasswordSalt);

            if (!isPasswordValid)
            {
                // 密码错误，增加失败次数
                user.FailedLoginAttempts++;

                // 检查是否需要锁定账户
                if (user.FailedLoginAttempts >= 5)
                {
                    user.IsLocked = true;
                    user.LockoutEnd = DateTime.UtcNow.AddMinutes(30); // 锁定30分钟

                    _logger.LogWarning("账户因多次密码错误被锁定: {Username}, 失败次数: {FailedAttempts}",
                        user.Username, user.FailedLoginAttempts);
                }

                await _userRepository.UpdateAsync(user, cancellationToken);

                _logger.LogWarning("登录失败：密码错误 - {Username}, 失败次数: {FailedAttempts}",
                    user.Username, user.FailedLoginAttempts);

                return new LoginResult
                {
                    Success = false,
                    ErrorCode = "INVALID_PASSWORD",
                    ErrorMessage = user.IsLocked ? "密码错误次数过多，账户已被锁定30分钟" : "用户名或密码错误"
                };
            }

            // 登录成功，更新用户信息
            user.FailedLoginAttempts = 0; // 重置失败次数
            user.IsLocked = false; // 解除锁定
            user.LockoutEnd = null;
            user.LastLoginAt = DateTime.UtcNow;
            user.LastLoginIp = loginRequest.ClientIp;

            await _userRepository.UpdateAsync(user, cancellationToken);

            // 构建权限信息
            var permissions = new UserPermissionInfo
            {
                Roles = user.Roles,
                Permissions = user.Permissions,
                TenantId = user.TenantId,
                IsSuperAdmin = user.Roles.Contains("SuperAdmin", StringComparer.OrdinalIgnoreCase)
            };

            _logger.LogInformation("用户登录成功: {Username}, IP: {ClientIp}",
                user.Username, loginRequest.ClientIp);

            return new LoginResult
            {
                Success = true,
                User = user,
                Permissions = permissions,
                LoginTime = DateTime.UtcNow,
                // 注意：AccessToken 和 RefreshToken 将在后续实现JWT时填充
                AccessToken = null, // 预留给JWT实现
                RefreshToken = null, // 预留给双token实现
                ExpiresAt = null, // 预留给token过期时间
                SessionId = Guid.NewGuid().ToString() // 临时会话ID
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "登录过程中发生异常: {UsernameOrEmail}", loginRequest.UsernameOrEmail);
            return new LoginResult
            {
                Success = false,
                ErrorCode = "INTERNAL_ERROR",
                ErrorMessage = "登录过程中发生错误，请稍后重试"
            };
        }
    }

    /// <summary>
    /// 判断输入是否为邮箱格式
    /// </summary>
    private bool IsEmailFormat(string input)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(input);
            return addr.Address == input;
        }
        catch
        {
            return false;
        }
    }
}
