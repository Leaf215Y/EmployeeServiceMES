using AuthService.Domain.Common;
using AuthService.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace AuthService.Domain.Entities;

/// <summary>
/// 用户实体类
/// 包含用户的基本信息、认证信息和业务逻辑
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// 用户名（唯一标识）
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// 邮箱地址（唯一标识）
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 密码哈希值
    /// </summary>
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// 密码盐值
    /// </summary>
    [Required]
    public string PasswordSalt { get; set; } = string.Empty;

    /// <summary>
    /// 用户显示名称
    /// </summary>
    [StringLength(100)]
    public string? DisplayName { get; set; }

    /// <summary>
    /// 用户头像URL
    /// </summary>
    [StringLength(500)]
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// 手机号码
    /// </summary>
    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// 是否已验证邮箱
    /// </summary>
    public bool IsEmailVerified { get; set; } = false;

    /// <summary>
    /// 是否已验证手机号
    /// </summary>
    public bool IsPhoneVerified { get; set; } = false;

    /// <summary>
    /// 账户是否激活
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 账户是否锁定
    /// </summary>
    public bool IsLocked { get; set; } = false;

    /// <summary>
    /// 账户锁定到期时间
    /// </summary>
    public DateTime? LockoutEnd { get; set; }

    /// <summary>
    /// 登录失败次数
    /// </summary>
    public int FailedLoginAttempts { get; set; } = 0;

    /// <summary>
    /// 最后登录时间
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// 最后登录IP地址
    /// </summary>
    [StringLength(45)] // IPv6最大长度
    public string? LastLoginIp { get; set; }

    /// <summary>
    /// 用户角色列表
    /// </summary>
    public List<string> Roles { get; set; } = new();

    /// <summary>
    /// 用户权限列表
    /// </summary>
    public List<string> Permissions { get; set; } = new();

    /// <summary>
    /// 用户元数据（JSON格式存储扩展信息）
    /// </summary>
    public string? Metadata { get; set; }

    /// <summary>
    /// 租户ID（多租户支持）
    /// </summary>
    public string? TenantId { get; set; }

    /// <summary>
    /// 验证密码是否正确
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="passwordHasher">密码哈希服务</param>
    /// <returns>密码是否正确</returns>
    public bool VerifyPassword(string password, IPasswordHasher passwordHasher)
    {
        return passwordHasher.VerifyPassword(password, PasswordHash, PasswordSalt);
    }

    /// <summary>
    /// 设置新密码
    /// </summary>
    /// <param name="password">新密码</param>
    /// <param name="passwordHasher">密码哈希服务</param>
    /// <param name="updatedBy">更新者</param>
    public void SetPassword(string password, IPasswordHasher passwordHasher, string? updatedBy = null)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("密码不能为空", nameof(password));

        var (hash, salt) = passwordHasher.HashPassword(password);
        PasswordHash = hash;
        PasswordSalt = salt;
        MarkAsUpdated(updatedBy);
    }

    /// <summary>
    /// 记录登录成功
    /// </summary>
    /// <param name="ipAddress">登录IP地址</param>
    public void RecordSuccessfulLogin(string? ipAddress = null)
    {
        LastLoginAt = DateTime.UtcNow;
        LastLoginIp = ipAddress;
        FailedLoginAttempts = 0;
        
        // 如果账户被锁定，解除锁定
        if (IsLocked && LockoutEnd <= DateTime.UtcNow)
        {
            IsLocked = false;
            LockoutEnd = null;
        }
        
        MarkAsUpdated();
    }

    /// <summary>
    /// 记录登录失败
    /// </summary>
    /// <param name="maxFailedAttempts">最大失败次数</param>
    /// <param name="lockoutDuration">锁定持续时间</param>
    public void RecordFailedLogin(int maxFailedAttempts = 5, TimeSpan? lockoutDuration = null)
    {
        FailedLoginAttempts++;
        
        // 如果达到最大失败次数，锁定账户
        if (FailedLoginAttempts >= maxFailedAttempts)
        {
            IsLocked = true;
            LockoutEnd = DateTime.UtcNow.Add(lockoutDuration ?? TimeSpan.FromMinutes(30));
        }
        
        MarkAsUpdated();
    }

    /// <summary>
    /// 添加角色
    /// </summary>
    /// <param name="role">角色名称</param>
    /// <param name="updatedBy">更新者</param>
    public void AddRole(string role, string? updatedBy = null)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("角色名称不能为空", nameof(role));

        if (!Roles.Contains(role, StringComparer.OrdinalIgnoreCase))
        {
            Roles.Add(role);
            MarkAsUpdated(updatedBy);
        }
    }

    /// <summary>
    /// 移除角色
    /// </summary>
    /// <param name="role">角色名称</param>
    /// <param name="updatedBy">更新者</param>
    public void RemoveRole(string role, string? updatedBy = null)
    {
        if (Roles.RemoveAll(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase)) > 0)
        {
            MarkAsUpdated(updatedBy);
        }
    }

    /// <summary>
    /// 检查是否拥有指定角色
    /// </summary>
    /// <param name="role">角色名称</param>
    /// <returns>是否拥有角色</returns>
    public bool HasRole(string role)
    {
        return Roles.Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 添加权限
    /// </summary>
    /// <param name="permission">权限名称</param>
    /// <param name="updatedBy">更新者</param>
    public void AddPermission(string permission, string? updatedBy = null)
    {
        if (string.IsNullOrWhiteSpace(permission))
            throw new ArgumentException("权限名称不能为空", nameof(permission));

        if (!Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase))
        {
            Permissions.Add(permission);
            MarkAsUpdated(updatedBy);
        }
    }

    /// <summary>
    /// 移除权限
    /// </summary>
    /// <param name="permission">权限名称</param>
    /// <param name="updatedBy">更新者</param>
    public void RemovePermission(string permission, string? updatedBy = null)
    {
        if (Permissions.RemoveAll(p => string.Equals(p, permission, StringComparison.OrdinalIgnoreCase)) > 0)
        {
            MarkAsUpdated(updatedBy);
        }
    }

    /// <summary>
    /// 检查是否拥有指定权限
    /// </summary>
    /// <param name="permission">权限名称</param>
    /// <returns>是否拥有权限</returns>
    public bool HasPermission(string permission)
    {
        return Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 激活账户
    /// </summary>
    /// <param name="updatedBy">更新者</param>
    public void Activate(string? updatedBy = null)
    {
        IsActive = true;
        MarkAsUpdated(updatedBy);
    }

    /// <summary>
    /// 停用账户
    /// </summary>
    /// <param name="updatedBy">更新者</param>
    public void Deactivate(string? updatedBy = null)
    {
        IsActive = false;
        MarkAsUpdated(updatedBy);
    }

    /// <summary>
    /// 验证邮箱
    /// </summary>
    /// <param name="updatedBy">更新者</param>
    public void VerifyEmail(string? updatedBy = null)
    {
        IsEmailVerified = true;
        MarkAsUpdated(updatedBy);
    }

    /// <summary>
    /// 验证手机号
    /// </summary>
    /// <param name="updatedBy">更新者</param>
    public void VerifyPhone(string? updatedBy = null)
    {
        IsPhoneVerified = true;
        MarkAsUpdated(updatedBy);
    }
}

/// <summary>
/// 密码哈希服务接口
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// 哈希密码
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <returns>哈希值和盐值</returns>
    (string Hash, string Salt) HashPassword(string password);

    /// <summary>
    /// 验证密码
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="hash">存储的哈希值</param>
    /// <param name="salt">存储的盐值</param>
    /// <returns>是否匹配</returns>
    bool VerifyPassword(string password, string hash, string salt);
}
