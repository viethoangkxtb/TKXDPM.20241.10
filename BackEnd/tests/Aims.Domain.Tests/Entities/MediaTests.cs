using Aims.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Aims.Domain.Tests.Entities
{
    public class MediaTests
    {
        [Fact]
        public void CreateBook_WithValidData_Success()
        {
            // Arrange & Act
            var book = new Book(
                "Test Book",
                "Author",
                "Publisher",
                "image.jpg",
                100m,
                200,
                isCanRushShip: true,
                weight: 0.5m
            );

            // Assert
            Assert.NotNull(book);
            Assert.Equal("Test Book", book.Name);
            Assert.Equal(200, book.NumberOfPages);
            Assert.True(book.IsCanRushShip);
            Assert.Equal(0.5m, book.Weight);
        }

        [Fact]
        public void SetInventoryQuantity_Success()
        {
            // Arrange
            var book = new Book(
                "Test Book",
                "Author",
                "Publisher",
                "image.jpg",
                100m,
                200
            );

            // Act
            book.SetInventoryQuantity(10);

            // Assert
            Assert.Equal(10, book.InventoryQuantity);
        }

        [Fact]
        public void SetInventoryQuantity_Negative_ThrowsException()
        {
            // Arrange
            var book = new Book(
                "Test Book",
                "Author",
                "Publisher",
                "image.jpg",
                100m,
                200
            );

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                book.SetInventoryQuantity(-1));
        }
    }
}
