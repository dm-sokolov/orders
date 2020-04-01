using System;
using System.ComponentModel;
using Orders.Core.Enums;
using Orders.DTO.Base;

namespace Orders.DTO
{
    public class OrderStatusLogDto : BaseDto
    {
        [DisplayName("Дата изменения")]
        public DateTime ChangedOn { get; set; }

        [DisplayName("Начальный статус")]
        public OrderStatus OldStatus { get; set; }

        [DisplayName("Конечный статус")]
        public OrderStatus NewStatus { get; set; }
    }
}
