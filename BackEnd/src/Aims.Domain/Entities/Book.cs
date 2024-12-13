using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    public class Book : Media
    {
        public int NumberOfPages { get; private set; }

        private Book() : base() { }

        public Book(string name, string author, string publisherName, string imageUrl, decimal price, int numberOfPages)
        : base(name, author, publisherName, imageUrl, price)
        {
            SetNumberOfPages(numberOfPages);
        }

        public void SetNumberOfPages(int numberOfPages)
        {
            if (numberOfPages <= 0)
                throw new InvalidOperationException("Number of pages must be greater than 0");

            NumberOfPages = numberOfPages;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
