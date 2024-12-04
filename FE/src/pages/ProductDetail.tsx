// src/pages/ProductDetail.tsx
import { useState } from 'react'
import { useNavigate } from 'react-router-dom'

const ProductDetail = () => {
  const [quantity, setQuantity] = useState(1)
  const navigate = useNavigate()

  // Data mẫu cho trang chi tiết
  const product = {
    id: 1,
    title: "Thầy cô giáo hạnh phúc sẽ thay đổi thế giới 2",
    author: "Thích Nhất Hạnh",
    price: 67320,
    originalPrice: 99000,
    image: "https://placehold.co/400x600",
    publisher: "THÁI HÀ BOOKS",
    description: "Cuốn sách chia sẻ những triết lý sâu sắc về giáo dục...",
    specs: {
      pages: 200,
      size: "14x20 cm",
      publisher: "NXB Thái Hà",
      year: 2024
    }
  }

  const handleAddToCart = () => {
    // Thêm vào giỏ hàng (sẽ thêm logic Redux sau)
    navigate('/cart')
  }

  return (
    <div className="container mx-auto px-4">
      <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
        {/* Ảnh sản phẩm */}
        <div>
          <img 
            src={product.image} 
            alt={product.title}
            className="w-full rounded-lg"
          />
        </div>

        {/* Thông tin sản phẩm */}
        <div>
          <div className="text-sm text-gray-600 mb-2">
            {product.publisher}
          </div>
          <h1 className="text-2xl font-bold mb-2">
            {product.title}
          </h1>
          <div className="text-gray-600 mb-4">
            Tác giả: {product.author}
          </div>

          {/* Giá */}
          <div className="mb-6">
            <div className="text-2xl font-bold text-red-600">
              {product.price.toLocaleString()}₫
            </div>
            <div className="text-gray-500 line-through">
              {product.originalPrice.toLocaleString()}₫
            </div>
          </div>

          {/* Số lượng và nút thêm vào giỏ */}
          <div className="flex items-center gap-4 mb-6">
            <div className="flex items-center border rounded">
              <button 
                className="px-4 py-2 hover:bg-gray-100"
                onClick={() => setQuantity(Math.max(1, quantity - 1))}
              >
                -
              </button>
              <input
                type="number"
                min="1"
                value={quantity}
                onChange={(e) => setQuantity(Number(e.target.value))}
                className="w-16 text-center"
              />
              <button 
                className="px-4 py-2 hover:bg-gray-100"
                onClick={() => setQuantity(quantity + 1)}
              >
                +
              </button>
            </div>
            <button
              onClick={handleAddToCart}
              className="bg-blue-600 text-white px-8 py-2 rounded-lg hover:bg-blue-700"
            >
              Thêm vào giỏ
            </button>
          </div>

          {/* Mô tả và thông số */}
          <div className="prose max-w-none">
            <h3 className="text-lg font-bold mb-2">Mô tả sản phẩm</h3>
            <p>{product.description}</p>

            <h3 className="text-lg font-bold mt-4 mb-2">Thông tin chi tiết</h3>
            <ul className="space-y-2">
              <li>Số trang: {product.specs.pages}</li>
              <li>Kích thước: {product.specs.size}</li>
              <li>Nhà xuất bản: {product.specs.publisher}</li>
              <li>Năm xuất bản: {product.specs.year}</li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  )
}

export default ProductDetail