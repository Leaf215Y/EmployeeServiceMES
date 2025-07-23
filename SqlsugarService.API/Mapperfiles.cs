using AutoMapper;
using SqlsugarService.Application.Dto.SalesDto;
using SqlsugarService.Domain.InventoryChange;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlsugarService.API
{
    /// <summary>
    /// AutoMapper配置文件
    /// </summary>
    public class Mapperfiles:Profile
    {
        public Mapperfiles()
        {
            CreateMap<insertupdatesalesoutboundDto, SalesOutboundEntity>().ReverseMap();
        }
    }
}
