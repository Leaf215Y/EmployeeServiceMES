using SqlsugarService.Application.Dto.SalesDto;
using SqlsugarService.Application.Until;
using SqlsugarService.Domain.InventoryChange;

namespace SqlsugarService.Application.IService.Sales
{
    public interface ISalesService
    {
        Task<ApiResult> AddSalesOutbound(insertupdatesalesoutboundDto salesoutbounddto);
        Task<ApiResult<PageResult<List<SalesOutboundEntity>>>> GetSalesOutboundList(Seach seach);
    }
}