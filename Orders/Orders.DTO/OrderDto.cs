using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Orders.Core.Enums;
using Orders.DTO.Base;

namespace Orders.DTO
{
    public class OrderDto : BaseDto
    {
        [DisplayName("Дата создания")]
        public DateTime CreatedOn { get; set; }

        [DisplayName("Название")]
        public string Name { get; set; }

        [DisplayName("Статус")]
        public OrderStatus OrderStatus { get; set; }
    }
}
