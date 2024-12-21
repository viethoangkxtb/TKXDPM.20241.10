using Aims.Domain.Common;
using Aims.Domain.Common.Exceptions;


namespace Aims.Domain.Entities
{
    public class Cart : EntityBase
    {
        private readonly List<CartItem> _items;

        public Guid? UserId { get; private set; }
        public string? SessionId { get; private set; }
        public User? User { get; private set; }
        public ICollection<CartItem> Items => _items.AsReadOnly();

        private Cart() 
        {
            _items = new List<CartItem>();
        }

        public Cart(Guid? userId = null, string? sessionId = null) : this()
        {
            if (userId.HasValue)
            {
                UserId = userId.Value;
            }
            else if (!string.IsNullOrEmpty(sessionId))
            {
                SessionId = sessionId;
            }
            else
            {
                throw new DomainException("Either UserId or SessionId must be provided");
            }
        }

        public void AddItem(Guid mediaId, int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than 0");

            var existingItem = _items.FirstOrDefault(i => i.MediaId == mediaId);
            if (existingItem != null)
            {
                existingItem.UpdateQuantity(existingItem.Quantity + quantity);
            }
            else
            {
                var cartItem = new CartItem(this.Id, mediaId, quantity);
                _items.Add(cartItem);
            }
            UpdatedAt = DateTime.UtcNow;
        }

        public void RemoveItem(Guid mediaId)
        {
            var item = _items.FirstOrDefault(i => i.MediaId == mediaId);
            if (item != null)
            {
                _items.Remove(item);
                UpdatedAt = DateTime.UtcNow;
            }
        }

        public void Clear()
        {
            _items.Clear();
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
