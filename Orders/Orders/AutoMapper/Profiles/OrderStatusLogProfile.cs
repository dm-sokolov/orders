using AutoMapper;
using Orders.Core;
using Orders.Core.Models;
using Orders.DTO;

namespace Orders.AutoMapper.Profiles
{
    public class OrderStatusLogProfile : Profile
    {
        public OrderStatusLogProfile()
        {
            CreateMap<OrderStatusLog, OrderStatusLog>();
            CreateMap<OrderStatusLogDto, OrderStatusLog>();
        }
    }
}
