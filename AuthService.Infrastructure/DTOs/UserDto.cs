using AuthService.Domain.Entities;
using System.Text.Json;

namespace AuthService.Infrastructure.DTOs;

/// <summary>
/// 用户数据传输对象
/// 用于数据库映射和序列化
/// </summary>
public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsEmailVerified { get; set; }
    public bool IsPhoneVerified { get; set; }
    public bool IsActive { get; set; }
    public bool IsLocked { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public int FailedLoginAttempts { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public string? LastLoginIp { get; set; }
    public string Roles { get; set; } = "[]";
    public string Permissions { get; set; } = "[]";
    public string? Metadata { get; set; }
    public string? TenantId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 从实体转换为DTO
    /// </summary>
    /// <param name="user">用户实体</param>
    /// <returns>用户DTO</returns>
    public static UserDto FromEntity(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            PasswordHash = user.PasswordHash,
            PasswordSalt = user.PasswordSalt,
            DisplayName = user.DisplayName,
            AvatarUrl = user.AvatarUrl,
            PhoneNumber = user.PhoneNumber,
            IsEmailVerified = user.IsEmailVerified,
            IsPhoneVerified = user.IsPhoneVerified,
            IsActive = user.IsActive,
            IsLocked = user.IsLocked,
            LockoutEnd = user.LockoutEnd,
            FailedLoginAttempts = user.FailedLoginAttempts,
            LastLoginAt = user.LastLoginAt,
            LastLoginIp = user.LastLoginIp,
            Roles = JsonSerializer.Serialize(user.Roles),
            Permissions = JsonSerializer.Serialize(user.Permissions),
            Metadata = user.Metadata,
            TenantId = user.TenantId,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            CreatedBy = user.CreatedBy,
            UpdatedBy = user.UpdatedBy,
            IsDeleted = user.IsDeleted,
            DeletedAt = user.DeletedAt,
            DeletedBy = user.DeletedBy
        };
    }

    /// <summary>
    /// 转换为实体
    /// </summary>
    /// <returns>用户实体</returns>
    public User ToEntity()
    {
        var user = new User
        {
            Id = Id,
            Username = Username,
            Email = Email,
            PasswordHash = PasswordHash,
            PasswordSalt = PasswordSalt,
            DisplayName = DisplayName,
            AvatarUrl = AvatarUrl,
            PhoneNumber = PhoneNumber,
            IsEmailVerified = IsEmailVerified,
            IsPhoneVerified = IsPhoneVerified,
            IsActive = IsActive,
            IsLocked = IsLocked,
            LockoutEnd = LockoutEnd,
            FailedLoginAttempts = FailedLoginAttempts,
            LastLoginAt = LastLoginAt,
            LastLoginIp = LastLoginIp,
            Metadata = Metadata,
            TenantId = TenantId,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
            CreatedBy = CreatedBy,
            UpdatedBy = UpdatedBy,
            IsDeleted = IsDeleted,
            DeletedAt = DeletedAt,
            DeletedBy = DeletedBy
        };

        // 反序列化角色和权限
        try
        {
            user.Roles = JsonSerializer.Deserialize<List<string>>(Roles) ?? new List<string>();
        }
        catch
        {
            user.Roles = new List<string>();
        }

        try
        {
            user.Permissions = JsonSerializer.Deserialize<List<string>>(Permissions) ?? new List<string>();
        }
        catch
        {
            user.Permissions = new List<string>();
        }

        return user;
    }
}
