using Ecommerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.DTO_s.Baskets
{
    public class BasketDto
    {
        // gwah nfs al Details aly mwgoda fel CustomerBasket .. bs byrg3 Collection of BasketItemDto
        public string Id { get; set; } = default!;
        public ICollection<BasketItemDto> Items { get; set; } = [];
    }
}
