using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using SqlsugarService.Application.Service;
using SqlsugarService.Application.Until;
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
        /// <summary>
        /// 获取所有用户
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ApiResult<List<Users>>> GetUsers()
        {
           
            return await _userService.GetUsers();
        }
        /// <summary>
        /// 添加用户
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiResult> AddUser([FromBody] Users user)
        {
            return await _userService.AddUser(user);
        }
    }
}
