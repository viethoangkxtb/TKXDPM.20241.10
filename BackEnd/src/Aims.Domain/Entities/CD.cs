using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class CD : Media
    {
        public int Capacity { get; private set; }  

        private CD() : base() { }


        public CD(string name, string author, string publisherName, string imageUrl, decimal price,
            int capacity, bool isCanRushShip = true, decimal weight = 0.2m)
        : base(name, author, publisherName, imageUrl, price, isCanRushShip, weight)
        {
            SetCapacity(capacity);
        }

        public void SetCapacity(int capacity)
        {
            if (capacity <= 0)
                throw new InvalidOperationException("Capacity must be greater than 0");

            Capacity = capacity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
