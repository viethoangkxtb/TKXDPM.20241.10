using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class DVD : Media
    {
        public int Capacity { get; private set; }  // Capacity in GB
        public char[] DeviceSupports { get; private set; }  // Array of supported device codes

        private DVD() : base() { } // For EF Core

        public DVD(string name, string author, string publisherName, string imageUrl, decimal price,
                   int capacity, char[] deviceSupports, bool isCanRushShip = true, decimal weight = 0.2m)
               : base(name, author, publisherName, imageUrl, price, isCanRushShip, weight)
        {
            SetCapacity(capacity);
            SetDeviceSupports(deviceSupports);
        }

        public void SetCapacity(int capacity)
        {
            if (capacity <= 0)
                throw new InvalidOperationException("Capacity must be greater than 0");

            Capacity = capacity;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetDeviceSupports(char[] deviceSupports)
        {
            if (deviceSupports == null || deviceSupports.Length == 0)
                throw new InvalidOperationException("Device supports cannot be empty");

            DeviceSupports = deviceSupports;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
