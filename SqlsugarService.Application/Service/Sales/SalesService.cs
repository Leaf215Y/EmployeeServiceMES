using AutoMapper;
using SqlsugarService.Application.Dto.SalesDto;
using SqlsugarService.Application.IService.Sales;
using SqlsugarService.Application.Until;
using SqlsugarService.Domain.InventoryChange;
using SqlsugarService.Infrastructure.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlsugarService.Application.Service.Sales
{
    /// <summary>
    /// 销售服务
    /// </summary>
    public class SalesService : ISalesService
    {
        private readonly IBaseRepository<SalesOutboundEntity> _salesoutbase;
        private readonly IMapper mapper;

        public SalesService(IBaseRepository<SalesOutboundEntity> salesoutbase,IMapper mapper)
        {
            _salesoutbase = salesoutbase;
            this.mapper = mapper;
        }
        /// <summary>
        /// 获取销售出库列表
        /// </summary>
        /// <param name="seach"></param>
        /// <returns></returns>
        public async Task<ApiResult<PageResult<List<SalesOutboundEntity>>>> GetSalesOutboundList(Seach seach)
        {

            var res = await _salesoutbase.GetAllAsync();
            var totalCount = res.Count;
            var totalPage = (int)Math.Ceiling(totalCount * 1.0 / seach.PageSize);
            res = res.OrderBy(x => x.Id).Skip((seach.PageIndex - 1) * seach.PageSize).Take(seach.PageSize).ToList();
            return ApiResult<PageResult<List<SalesOutboundEntity>>>.Success(new PageResult<List<SalesOutboundEntity>>() { TotalCount = totalCount, TotalPage = totalPage, Data = res }, ResultCode.Success);
        }

        /// <summary>
        /// 新增销售出库单
        /// </summary>
        public async Task<ApiResult> AddSalesOutbound(insertupdatesalesoutboundDto salesoutbounddto)
        {
            salesoutbounddto.Id=Guid.NewGuid();
            var salesoutbound = mapper.Map<insertupdatesalesoutboundDto,SalesOutboundEntity>(salesoutbounddto);
            var res = await _salesoutbase.InsertAsync(salesoutbound);
            return res ? ApiResult.Success(ResultCode.Success) : ApiResult.Fail("新增失败", ResultCode.Error);
        }
    }
}
