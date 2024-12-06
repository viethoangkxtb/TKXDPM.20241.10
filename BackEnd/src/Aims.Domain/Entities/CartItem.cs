using Aims.Domain.Common.Exceptions;
using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class CartItem : EntityBase
    {
        public Guid CartId { get; private set; }
        public Guid MediaId { get; private set; }
        public int Quantity { get; private set; }
        public Cart Cart { get; private set; }
        public Media Media { get; private set; }

        private CartItem() { }

        public CartItem(Guid cartId, Guid mediaId, int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            CartId = cartId;
            MediaId = mediaId;
            Quantity = quantity;
        }

        public void UpdateQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            Quantity = quantity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
