using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using SqlsugarService.Application.Service;
using SqlsugarService.Domain;

namespace SqlsugarService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var users = _userService.GetUsers();
            return Ok(users);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Users user)
        {
            if (user == null)
                return BadRequest("用户数据不能为空");

            var success = _userService.AddUser(user);
            if (success)
                return Ok(new { message = "添加成功" });
            else
                return Conflict(new { message = "用户名或邮箱已存在" });
        }
    }
}
