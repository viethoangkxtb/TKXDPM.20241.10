using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public abstract class Media : EntityBase
    {
        public string Name { get; protected set; }
        public string Author { get; protected set; }
        //is can rush ship
        //weight
        public string PublisherName { get; protected set; }
        public string ImageUrl { get; protected set; }
        public int InventoryQuantity { get; protected set; }
        public decimal Price { get; protected set; }
        public bool IsCanRushShip { get; protected set; }
        public decimal Weight { get; protected set; } // in kilograms
        protected Media() { } // For EF Core

        protected Media(string name, string author, string publisherName, string imageUrl, decimal price, bool isCanRushShip, decimal weight)
        {
            Name = name;
            Author = author;
            PublisherName = publisherName;
            ImageUrl = imageUrl;
            Price = price;
            IsCanRushShip = isCanRushShip;
            Weight = weight;
        }
        public virtual void SetPrice(decimal price)
        {
            if (price < 0)
                throw new InvalidOperationException("Price cannot be negative");

            Price = price;
            UpdatedAt = DateTime.UtcNow;
        }
        public virtual void SetInventoryQuantity(int quantity)
        {
            if (quantity < 0)
                throw new InvalidOperationException("Quantity cannot be negative");

            InventoryQuantity = quantity;
            UpdatedAt = DateTime.UtcNow;
        }
        public virtual void SetRushShipStatus(bool canRushShip)
        {
            IsCanRushShip = canRushShip;
            UpdatedAt = DateTime.UtcNow;
        }

        public virtual void SetWeight(decimal weight)
        {
            if (weight < 0)
                throw new InvalidOperationException("Weight cannot be negative");
            Weight = weight;
            UpdatedAt = DateTime.UtcNow;
        }
    }

}
