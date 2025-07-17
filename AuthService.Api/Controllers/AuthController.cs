using Microsoft.AspNetCore.Mvc;
using AuthService.Application.Services;
using Microsoft.AspNetCore.Authorization;

namespace AuthService.Api.Controllers;

/// <summary>
/// 认证控制器
/// 提供用户登录、注册、令牌刷新等认证相关功能
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IUserService userService, ILogger<AuthController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// 用户登录
    /// </summary>
    /// <param name="request">登录请求</param>
    /// <returns>登录结果</returns>
    /// <response code="200">登录成功</response>
    /// <response code="400">请求参数错误</response>
    /// <response code="401">用户名或密码错误</response>
    /// <response code="423">账户已被锁定</response>
    /// <response code="500">服务器内部错误</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 401)]
    [ProducesResponseType(typeof(ErrorResponse), 423)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            _logger.LogInformation("收到登录请求: {UsernameOrEmail}", request.UsernameOrEmail);

            // 验证请求参数
            if (string.IsNullOrWhiteSpace(request.UsernameOrEmail))
            {
                return BadRequest(new ErrorResponse
                {
                    ErrorCode = "INVALID_INPUT",
                    ErrorMessage = "用户名或邮箱不能为空"
                });
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new ErrorResponse
                {
                    ErrorCode = "INVALID_INPUT",
                    ErrorMessage = "密码不能为空"
                });
            }

            // 构建登录请求
            var loginRequest = new LoginRequest
            {
                UsernameOrEmail = request.UsernameOrEmail.Trim(),
                Password = request.Password,
                RememberMe = request.RememberMe,
                ClientIp = GetClientIpAddress(),
                UserAgent = Request.Headers.UserAgent.ToString(),
                TenantId = request.TenantId
            };

            // 执行登录
            var loginResult = await _userService.LoginAsync(loginRequest);

            if (!loginResult.Success)
            {
                // 根据错误代码返回相应的HTTP状态码
                return loginResult.ErrorCode switch
                {
                    "USER_NOT_FOUND" or "INVALID_PASSWORD" => Unauthorized(new ErrorResponse
                    {
                        ErrorCode = loginResult.ErrorCode,
                        ErrorMessage = loginResult.ErrorMessage!
                    }),
                    "ACCOUNT_LOCKED" => StatusCode(423, new ErrorResponse
                    {
                        ErrorCode = loginResult.ErrorCode,
                        ErrorMessage = loginResult.ErrorMessage!
                    }),
                    "USER_DISABLED" or "USER_DELETED" => Unauthorized(new ErrorResponse
                    {
                        ErrorCode = loginResult.ErrorCode,
                        ErrorMessage = loginResult.ErrorMessage!
                    }),
                    _ => BadRequest(new ErrorResponse
                    {
                        ErrorCode = loginResult.ErrorCode ?? "LOGIN_FAILED",
                        ErrorMessage = loginResult.ErrorMessage ?? "登录失败"
                    })
                };
            }

            // 登录成功，构建响应
            var response = new LoginResponse
            {
                Success = true,
                Message = "登录成功",
                User = new UserInfo
                {
                    Id = loginResult.User!.Id,
                    Username = loginResult.User.Username,
                    Email = loginResult.User.Email,
                    DisplayName = loginResult.User.DisplayName,
                    IsEmailVerified = loginResult.User.IsEmailVerified,
                    LastLoginAt = loginResult.User.LastLoginAt,
                    TenantId = loginResult.User.TenantId
                },
                Permissions = loginResult.Permissions,
                LoginTime = loginResult.LoginTime,
                SessionId = loginResult.SessionId,
                // 注意：Token相关字段预留给后续JWT实现
                AccessToken = loginResult.AccessToken,
                RefreshToken = loginResult.RefreshToken,
                ExpiresAt = loginResult.ExpiresAt
            };

            _logger.LogInformation("用户登录成功: {Username}", loginResult.User.Username);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "登录处理过程中发生异常");
            return StatusCode(500, new ErrorResponse
            {
                ErrorCode = "INTERNAL_ERROR",
                ErrorMessage = "服务器内部错误，请稍后重试"
            });
        }
    }

    /// <summary>
    /// 用户注册（预留）
    /// </summary>
    /// <param name="request">注册请求</param>
    /// <returns>注册结果</returns>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 409)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        // 预留给注册功能实现
        return Ok(new RegisterResponse
        {
            Success = true,
            Message = "注册功能将在后续版本中实现"
        });
    }

    /// <summary>
    /// 刷新令牌（预留）
    /// </summary>
    /// <param name="request">刷新令牌请求</param>
    /// <returns>新的令牌</returns>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(RefreshTokenResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 401)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        // 预留给双token实现
        return Ok(new RefreshTokenResponse
        {
            Success = true,
            Message = "令牌刷新功能将在后续版本中实现"
        });
    }

    /// <summary>
    /// 用户登出（预留）
    /// </summary>
    /// <returns>登出结果</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(LogoutResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 401)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<IActionResult> Logout()
    {
        // 预留给登出功能实现
        return Ok(new LogoutResponse
        {
            Success = true,
            Message = "登出成功"
        });
    }

    /// <summary>
    /// 获取客户端IP地址
    /// </summary>
    private string? GetClientIpAddress()
    {
        // 尝试从X-Forwarded-For头获取真实IP
        var forwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            return forwardedFor.Split(',')[0].Trim();
        }

        // 尝试从X-Real-IP头获取
        var realIp = Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIp))
        {
            return realIp;
        }

        // 使用连接的远程IP
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }
}

#region DTO Models

/// <summary>
/// 登录请求DTO
/// </summary>
public class LoginRequestDto
{
    /// <summary>
    /// 用户名或邮箱
    /// </summary>
    public string UsernameOrEmail { get; set; } = string.Empty;

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 是否记住登录状态
    /// </summary>
    public bool RememberMe { get; set; } = false;

    /// <summary>
    /// 租户ID
    /// </summary>
    public string? TenantId { get; set; }
}

/// <summary>
/// 登录响应
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 消息
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 用户信息
    /// </summary>
    public UserInfo? User { get; set; }

    /// <summary>
    /// 权限信息
    /// </summary>
    public UserPermissionInfo? Permissions { get; set; }

    /// <summary>
    /// 访问令牌（预留）
    /// </summary>
    public string? AccessToken { get; set; }

    /// <summary>
    /// 刷新令牌（预留）
    /// </summary>
    public string? RefreshToken { get; set; }

    /// <summary>
    /// 令牌过期时间
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// 登录时间
    /// </summary>
    public DateTime LoginTime { get; set; }

    /// <summary>
    /// 会话ID
    /// </summary>
    public string? SessionId { get; set; }
}

/// <summary>
/// 用户信息
/// </summary>
public class UserInfo
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public bool IsEmailVerified { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public string? TenantId { get; set; }
}

/// <summary>
/// 错误响应
/// </summary>
public class ErrorResponse
{
    public string ErrorCode { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
}

/// <summary>
/// 注册请求DTO（预留）
/// </summary>
public class RegisterRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
}

/// <summary>
/// 注册响应（预留）
/// </summary>
public class RegisterResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 刷新令牌请求DTO（预留）
/// </summary>
public class RefreshTokenRequestDto
{
    public string RefreshToken { get; set; } = string.Empty;
}

/// <summary>
/// 刷新令牌响应（预留）
/// </summary>
public class RefreshTokenResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

/// <summary>
/// 登出响应（预留）
/// </summary>
public class LogoutResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}

#endregion
