
using SqlSugar;
using SqlsugarService.Infrastructure.IRepository;
using System.Threading.Tasks;

namespace SqlsugarService.Infrastructure.Repository
{
    public class BaseRepository<T> : SimpleClient<T>, IBaseRepository<T> where T : class, new()
    {


        public BaseRepository(ISqlSugarClient db)
        {
            base.Context = db;
        }

        public async Task<int> AddAsync(T entity)
        {
            return await Context.Insertable(entity).ExecuteCommandAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await Context.Deleteable<T>(id).ExecuteCommandAsync();
        }

        public ISugarQueryable<T> GetAll()
        {
            return base.AsQueryable();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await base.GetByIdAsync(id);
        }

        public Task<bool> SoftDeleteAsync(T entity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        //public async Task<bool> UpdateAsync(T entity)
        //{
        //    return await Context.Updateable(entity).ExecuteCommandAsync() > 0;
        //}
    }
}
