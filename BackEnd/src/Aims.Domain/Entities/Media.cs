using Aims.Domain.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Domain.Entities
{
    // Lớp Media đại diện cho các sản phẩm media chung, là lớp trừu tượng
    public abstract class Media : EntityBase
    {
        // Tên của sản phẩm media
        public string Name { get; protected set; }

        // Tác giả hoặc người tạo ra sản phẩm
        public string Author { get; protected set; }

        // Tên nhà xuất bản
        public string PublisherName { get; protected set; }

        // URL hình ảnh đại diện cho sản phẩm
        public string ImageUrl { get; protected set; }

        // Số lượng sản phẩm trong kho
        public int InventoryQuantity { get; protected set; }

        // Giá của sản phẩm
        public decimal Price { get; protected set; }

        // Trạng thái có thể giao hàng nhanh hay không
        public bool IsCanRushShip { get; protected set; }
        // Trọng lượng của sản phẩm (tính bằng kg)
        public decimal Weight { get; protected set; }

        // Constructor mặc định, cần thiết cho Entity Framework Core
        protected Media() { }

        // Constructor đầy đủ, yêu cầu các tham số cơ bản cho một sản phẩm media
        protected Media(string name, string author, string publisherName, string imageUrl, decimal price, bool isCanRushShip, decimal weight)
        {
            // Gán các giá trị được cung cấp vào thuộc tính tương ứng
            Name = name;
            Author = author;
            PublisherName = publisherName;
            ImageUrl = imageUrl;
            Price = price;
            IsCanRushShip = isCanRushShip;
            Weight = weight;
        }

        // Phương thức thiết lập giá của sản phẩm
        public virtual void SetPrice(decimal price)
        {
            // Kiểm tra giá không được âm
            if (price < 0)
                throw new InvalidOperationException("Price cannot be negative");

            // Gán giá trị mới cho thuộc tính Price
            Price = price;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức thiết lập số lượng tồn kho
        public virtual void SetInventoryQuantity(int quantity)
        {
            // Kiểm tra số lượng không được âm
            if (quantity < 0)
                throw new InvalidOperationException("Quantity cannot be negative");

            // Gán giá trị mới cho thuộc tính InventoryQuantity
            InventoryQuantity = quantity;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức thiết lập trạng thái giao hàng nhanh
        public virtual void SetRushShipStatus(bool canRushShip)
        {
            // Gán giá trị mới cho thuộc tính IsCanRushShip
            IsCanRushShip = canRushShip;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }

        // Phương thức thiết lập trọng lượng sản phẩm
        public virtual void SetWeight(decimal weight)
        {
            // Kiểm tra trọng lượng không được âm
            if (weight < 0)
                throw new InvalidOperationException("Weight cannot be negative");

            // Gán giá trị mới cho thuộc tính Weight
            Weight = weight;

            // Cập nhật thời gian chỉnh sửa gần nhất
            UpdatedAt = DateTime.UtcNow;
        }
    }}
