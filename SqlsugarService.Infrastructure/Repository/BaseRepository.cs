
using SqlSugar;
using SqlsugarService.Infrastructure.IRepository;
using System.Linq.Expressions;

namespace SqlsugarService.Infrastructure.Repository
{
    /// <summary>
    /// 基础仓储实现
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    public class BaseRepository<T> : SimpleClient<T>, IBaseRepository<T> where T : class, new()
    {
        public BaseRepository(ISqlSugarClient db)
        {
            base.Context = db;
        }

        #region 查询操作

        /// <summary>
        /// 根据ID获取实体
        /// </summary>
        public virtual async Task<T?> GetByIdAsync(object id)
        {
            return await Context.Queryable<T>().InSingleAsync(id);
        }

        /// <summary>
        /// 根据条件获取单个实体
        /// </summary>
        public virtual async Task<T?> GetFirstAsync(Expression<Func<T, bool>> whereExpression)
        {
            return await Context.Queryable<T>().FirstAsync(whereExpression);
        }

        /// <summary>
        /// 获取所有数据
        /// </summary>
        public virtual async Task<List<T>> GetAllAsync()
        {
            return await Context.Queryable<T>().ToListAsync();
        }

        /// <summary>
        /// 根据条件获取列表
        /// </summary>
        public virtual async Task<List<T>> GetListAsync(Expression<Func<T, bool>> whereExpression)
        {
            return await Context.Queryable<T>().Where(whereExpression).ToListAsync();
        }

        /// <summary>
        /// 检查是否存在
        /// </summary>
        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> whereExpression)
        {
            return await Context.Queryable<T>().AnyAsync(whereExpression);
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? whereExpression = null)
        {
            var query = Context.Queryable<T>();
            if (whereExpression != null)
            {
                query = query.Where(whereExpression);
            }
            return await query.CountAsync();
        }

        #endregion

        #region 分页查询
        /// <summary>
        /// 分页查询（字符串排序）
        /// </summary>
        public virtual async Task<(List<T> Data, int TotalCount)> GetPagedAsync(
            int pageIndex,
            int pageSize,
            Expression<Func<T, bool>>? whereExpression = null,
            string orderBy = "Id desc")
        {
            var query = Context.Queryable<T>();

            if (whereExpression != null)
            {
                query = query.Where(whereExpression);
            }

            // 获取总数
            var totalCount = await query.CountAsync();

            // 分页
            var data = await query
                .OrderBy(orderBy)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (data, totalCount);
        }

        #endregion

        #region 新增操作

        /// <summary>
        /// 新增单个实体
        /// </summary>
        public virtual async Task<bool> InsertAsync(T entity)
        {
            return await Context.Insertable(entity).ExecuteCommandAsync() > 0;
        }

        /// <summary>
        /// 新增单个实体并返回ID
        /// </summary>
        public virtual async Task<int> InsertReturnIdAsync(T entity)
        {
            return await Context.Insertable(entity).ExecuteReturnIdentityAsync();
        }

        /// <summary>
        /// 批量新增
        /// </summary>
        public virtual async Task<bool> InsertRangeAsync(List<T> entities)
        {
            return await Context.Insertable(entities).ExecuteCommandAsync() > 0;
        }

        /// <summary>
        /// 批量新增（快速模式）
        /// </summary>
        public virtual async Task<bool> BulkInsertAsync(List<T> entities)
        {
            return await Context.Fastest<T>().BulkCopyAsync(entities) > 0;
        }

        #endregion

        #region 更新操作

        /// <summary>
        /// 更新实体
        /// </summary>
        public virtual async Task<bool> UpdateAsync(T entity)
        {
            return await Context.Updateable(entity).ExecuteCommandAsync() > 0;
        }

        /// <summary>
        /// 根据条件更新
        /// </summary>
        public virtual async Task<bool> UpdateAsync(Expression<Func<T, T>> columns, Expression<Func<T, bool>> whereExpression)
        {
            return await Context.Updateable<T>().SetColumns(columns).Where(whereExpression).ExecuteCommandAsync() > 0;
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        public virtual async Task<bool> UpdateRangeAsync(List<T> entities)
        {
            return await Context.Updateable(entities).ExecuteCommandAsync() > 0;
        }

        /// <summary>
        /// 根据ID更新指定列
        /// </summary>
        public virtual async Task<bool> UpdateColumnsAsync(object id, Expression<Func<T, T>> columns)
        {
            return await Context.Updateable<T>().SetColumns(columns).Where($"Id = @id", new { id }).ExecuteCommandAsync() > 0;
        }

        #endregion


        #region 软删除操作（如果实体支持）

        /// <summary>
        /// 软删除（需要实体有IsDeleted字段）
        /// </summary>
        public virtual async Task<bool> SoftDeleteAsync(object id)
        {
            return await Context.Updateable<T>()
                .SetColumns("IsDeleted = @isDeleted", new { isDeleted = true })
                .Where("Id = @id", new { id })
                .ExecuteCommandAsync() > 0;
        }

        /// <summary>
        /// 批量软删除
        /// </summary>
        public virtual async Task<bool> SoftDeleteRangeAsync(object[] ids)
        {
            return await Context.Updateable<T>()
                .SetColumns("IsDeleted = @isDeleted", new { isDeleted = true })
                .Where($"Id in ({string.Join(",", ids)})")
                .ExecuteCommandAsync() > 0;
        }

        #endregion

        #region 事务操作

        /// <summary>
        /// 执行事务
        /// </summary>
        public virtual async Task<bool> ExecuteTransactionAsync(Func<Task> action)
        {
            try
            {
                await Context.Ado.BeginTranAsync();
                await action();
                await Context.Ado.CommitTranAsync();
                return true;
            }
            catch
            {
                await Context.Ado.RollbackTranAsync();
                throw;
            }
        }

        /// <summary>
        /// 执行事务并返回结果
        /// </summary>
        public virtual async Task<TResult> ExecuteTransactionAsync<TResult>(Func<Task<TResult>> func)
        {
            try
            {
                await Context.Ado.BeginTranAsync();
                var result = await func();
                await Context.Ado.CommitTranAsync();
                return result;
            }
            catch
            {
                await Context.Ado.RollbackTranAsync();
                throw;
            }
        }

        #endregion

        #region SQL执行

        /// <summary>
        /// 执行SQL查询
        /// </summary>
        public virtual async Task<List<T>> SqlQueryAsync(string sql, object? parameters = null)
        {
            return await Context.Ado.SqlQueryAsync<T>(sql, parameters);
        }

        /// <summary>
        /// 执行SQL命令
        /// </summary>
        public virtual async Task<int> ExecuteSqlAsync(string sql, object? parameters = null)
        {
            return await Context.Ado.ExecuteCommandAsync(sql, parameters);
        }

        /// <summary>
        /// 执行存储过程
        /// </summary>
        public virtual async Task<List<T>> ExecuteStoredProcedureAsync(string procedureName, object? parameters = null)
        {
            return await Context.Ado.UseStoredProcedure().SqlQueryAsync<T>(procedureName, parameters);
        }

        #endregion

        #region 高级查询

        /// <summary>
        /// 获取查询对象（用于复杂查询）
        /// </summary>
        public virtual ISugarQueryable<T> AsQueryable()
        {
            return Context.Queryable<T>();
        }


        #endregion
    }
}
