using SqlSugar;
using System.Linq.Expressions;

namespace SqlsugarService.Infrastructure.IRepository
{
    /// <summary>
    /// 基础仓储接口
    /// 提供通用的CRUD操作、分页查询、事务处理等功能
    /// </summary>
    /// <typeparam name="T">实体类型，必须是类且有无参构造函数</typeparam>
    public interface IBaseRepository<T> where T : class, new()
    {
        #region 高级查询
        /// <summary>
        /// 获取可查询对象，用于构建复杂查询
        /// </summary>
        /// <returns>SqlSugar查询对象</returns>
        ISugarQueryable<T> AsQueryable();
        #endregion

        #region 批量操作
        /// <summary>
        /// 批量插入（高性能模式）
        /// </summary>
        /// <param name="entities">实体列表</param>
        /// <returns>是否成功</returns>
        Task<bool> BulkInsertAsync(List<T> entities);
        #endregion

        #region 统计查询
        /// <summary>
        /// 获取记录数量
        /// </summary>
        /// <param name="whereExpression">查询条件表达式，为null时统计全部</param>
        /// <returns>记录数量</returns>
        Task<int> CountAsync(Expression<Func<T, bool>>? whereExpression = null);

        /// <summary>
        /// 检查是否存在满足条件的记录
        /// </summary>
        /// <param name="whereExpression">查询条件表达式</param>
        /// <returns>是否存在</returns>
        Task<bool> ExistsAsync(Expression<Func<T, bool>> whereExpression);
        #endregion

        #region SQL执行
        /// <summary>
        /// 执行SQL命令（增删改操作）
        /// </summary>
        /// <param name="sql">SQL语句</param>
        /// <param name="parameters">参数对象</param>
        /// <returns>影响的行数</returns>
        Task<int> ExecuteSqlAsync(string sql, object? parameters = null);

        /// <summary>
        /// 执行存储过程并返回结果
        /// </summary>
        /// <param name="procedureName">存储过程名称</param>
        /// <param name="parameters">参数对象</param>
        /// <returns>查询结果列表</returns>
        Task<List<T>> ExecuteStoredProcedureAsync(string procedureName, object? parameters = null);

        /// <summary>
        /// 执行SQL查询并返回实体列表
        /// </summary>
        /// <param name="sql">SQL查询语句</param>
        /// <param name="parameters">参数对象</param>
        /// <returns>实体列表</returns>
        Task<List<T>> SqlQueryAsync(string sql, object? parameters = null);
        #endregion

        #region 事务操作
        /// <summary>
        /// 执行事务操作
        /// </summary>
        /// <param name="action">事务内执行的操作</param>
        /// <returns>是否成功</returns>
        Task<bool> ExecuteTransactionAsync(Func<Task> action);

        /// <summary>
        /// 执行事务操作并返回结果
        /// </summary>
        /// <typeparam name="TResult">返回结果类型</typeparam>
        /// <param name="func">事务内执行的函数</param>
        /// <returns>操作结果</returns>
        Task<TResult> ExecuteTransactionAsync<TResult>(Func<Task<TResult>> func);
        #endregion

        #region 查询操作
        /// <summary>
        /// 获取所有记录
        /// </summary>
        /// <returns>实体列表</returns>
        Task<List<T>> GetAllAsync();

        /// <summary>
        /// 根据ID获取单个实体
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns>实体对象，不存在时返回null</returns>
        Task<T?> GetByIdAsync(object id);

        /// <summary>
        /// 根据条件获取第一个匹配的实体
        /// </summary>
        /// <param name="whereExpression">查询条件表达式</param>
        /// <returns>实体对象，不存在时返回null</returns>
        Task<T?> GetFirstAsync(Expression<Func<T, bool>> whereExpression);

        /// <summary>
        /// 根据条件获取实体列表
        /// </summary>
        /// <param name="whereExpression">查询条件表达式</param>
        /// <returns>实体列表</returns>
        Task<List<T>> GetListAsync(Expression<Func<T, bool>> whereExpression);

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="pageIndex">页码（从1开始）</param>
        /// <param name="pageSize">每页大小</param>
        /// <param name="whereExpression">查询条件表达式，为null时查询全部</param>
        /// <param name="orderBy">排序字段，默认按ID降序</param>
        /// <returns>分页数据和总记录数</returns>
        Task<(List<T> Data, int TotalCount)> GetPagedAsync(int pageIndex, int pageSize, Expression<Func<T, bool>>? whereExpression = null, string orderBy = "Id desc");
        #endregion

        #region 新增操作
        /// <summary>
        /// 插入单个实体
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <returns>是否成功</returns>
        Task<bool> InsertAsync(T entity);

        /// <summary>
        /// 批量插入实体
        /// </summary>
        /// <param name="entities">实体列表</param>
        /// <returns>是否成功</returns>
        Task<bool> InsertRangeAsync(List<T> entities);

        /// <summary>
        /// 插入实体并返回自增ID
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <returns>新插入记录的ID</returns>
        Task<int> InsertReturnIdAsync(T entity);
        #endregion

        #region 删除操作
        /// <summary>
        /// 软删除（标记删除，需要实体有IsDeleted字段）
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <returns>是否成功</returns>
        Task<bool> SoftDeleteAsync(object id);

        /// <summary>
        /// 批量软删除
        /// </summary>
        /// <param name="ids">主键ID数组</param>
        /// <returns>是否成功</returns>
        Task<bool> SoftDeleteRangeAsync(object[] ids);
        #endregion

        #region 更新操作
        /// <summary>
        /// 根据条件更新指定列
        /// </summary>
        /// <param name="columns">要更新的列表达式</param>
        /// <param name="whereExpression">更新条件表达式</param>
        /// <returns>是否成功</returns>
        Task<bool> UpdateAsync(Expression<Func<T, T>> columns, Expression<Func<T, bool>> whereExpression);

        /// <summary>
        /// 更新整个实体
        /// </summary>
        /// <param name="entity">实体对象</param>
        /// <returns>是否成功</returns>
        Task<bool> UpdateAsync(T entity);

        /// <summary>
        /// 根据ID更新指定列
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="columns">要更新的列表达式</param>
        /// <returns>是否成功</returns>
        Task<bool> UpdateColumnsAsync(object id, Expression<Func<T, T>> columns);

        /// <summary>
        /// 批量更新实体
        /// </summary>
        /// <param name="entities">实体列表</param>
        /// <returns>是否成功</returns>
        Task<bool> UpdateRangeAsync(List<T> entities);
        #endregion
    }
}

