using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;
using SqlsugarService.Domain;
using YourNamespace.Infrastructure.DbContext;

namespace SqlsugarService.Application.Service
{
    public class UserService
    {
        private readonly SqlSugarDbContext _dbContext;

        public UserService(SqlSugarDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Users> GetUsers()
        {
            return _dbContext.Db.Queryable<Users>().ToList();
        }

        public bool AddUser(Users user)
        {
            // 你可以在这里做一些校验，比如用户名/邮箱唯一性等
            var count = _dbContext.Db.Queryable<Users>().Count(u => u.Username == user.Username || u.Email == user.Email);
            user.Id=Guid.NewGuid();
            user.CreatedBy="admin";
            if (count > 0)
            {
                // 已存在同名或同邮箱用户
                return false;
            }
            // 插入用户
            var result = _dbContext.Db.Insertable(user).ExecuteCommand();
            return result > 0;
        }
    }
}
