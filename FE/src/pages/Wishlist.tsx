// src/pages/Wishlist.tsx
import { Link } from 'react-router-dom'
import { TrashIcon } from '@heroicons/react/24/outline'

const Wishlist = () => {
  // Data mẫu sản phẩm yêu thích
  const wishlistItems = [
    {
      id: 1,
      title: 'Thầy cô giáo hạnh phúc sẽ thay đổi thế giới 2',
      author: 'Thích Nhất Hạnh',
      price: 67320,
      originalPrice: 99000,
      image: 'https://placehold.co/200x300',
      inStock: true
    },
    // Thêm sản phẩm mẫu khác
  ]

  return (
    <div className="container mx-auto px-4 py-8">
      <h1 className="text-2xl font-bold mb-8">Danh sách yêu thích</h1>

      {wishlistItems.length > 0 ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {wishlistItems.map((item) => (
            <div key={item.id} className="bg-white rounded-xl shadow-sm p-4">
              <div className="flex gap-4">
                <Link to={`/product/${item.id}`} className="shrink-0">
                  <img 
                    src={item.image} 
                    alt={item.title}
                    className="w-32 h-40 object-cover rounded-lg"
                  />
                </Link>
                
                <div className="flex-1">
                  <Link 
                    to={`/product/${item.id}`}
                    className="font-medium hover:text-blue-600"
                  >
                    {item.title}
                  </Link>
                  <div className="text-sm text-gray-500 mt-1">
                    {item.author}
                  </div>
                  
                  <div className="mt-2">
                    <span className="font-bold text-red-600">
                      {item.price.toLocaleString()}₫
                    </span>
                    <span className="ml-2 text-sm text-gray-500 line-through">
                      {item.originalPrice.toLocaleString()}₫
                    </span>
                  </div>

                  <div className="mt-4 space-y-2">
                    {item.inStock ? (
                      <button className="btn btn-primary w-full">
                        Thêm vào giỏ
                      </button>
                    ) : (
                      <button className="btn btn-secondary w-full" disabled>
                        Hết hàng
                      </button>
                    )}
                    
                    <button className="btn btn-secondary w-full flex items-center justify-center gap-2">
                      <TrashIcon className="h-5 w-5" />
                      Xóa
                    </button>
                  </div>
                </div>
              </div>
            </div>
          ))}
        </div>
      ) : (
        <div className="text-center py-12">
          <div className="text-gray-500 mb-4">
            Danh sách yêu thích trống
          </div>
          <Link
            to="/"
            className="btn btn-primary inline-flex"
          >
            Tiếp tục mua sắm
          </Link>
        </div>
      )}
    </div>
  )
}

export default Wishlist