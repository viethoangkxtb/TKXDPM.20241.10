using Aims.Domain.Common.Exceptions;
using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class OrderMedia : EntityBase
    {
        public Guid OrderId { get; private set; }
        public Guid MediaId { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }
        public Order Order { get; private set; }
        public Media Media { get; private set; }

        private OrderMedia() { }

        public OrderMedia(Order order, Media media, int quantity, decimal price)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");
            if (price < 0)
                throw new DomainException("Price cannot be negative");

            OrderId = order.Id;
            Order = order;
            MediaId = media.Id;
            Media = media;
            Quantity = quantity;
            Price = price;
        }

        public void UpdateQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            Quantity = quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdatePrice(decimal price)
        {
            if (price < 0)
                throw new DomainException("Price cannot be negative");

            Price = price;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
