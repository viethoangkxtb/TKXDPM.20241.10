// src/pages/ProductList.tsx
import { useParams } from 'react-router-dom'
import ProductFilter from '../components/product/ProductFilter'

const ProductList = () => {
  const { categoryId } = useParams()
  
  // Data mẫu cho sản phẩm
  const products = [
    {
      id: 1,
      title: "Thầy cô giáo hạnh phúc sẽ thay đổi thế giới 2",
      author: "Thích Nhất Hạnh",
      price: 67320,
      originalPrice: 99000,
      image: "https://placehold.co/200x300",
      publisher: "THÁI HÀ BOOKS"
    },
    // Thêm sản phẩm khác...
  ]

  return (
    <div className="container mx-auto px-4 py-8">
      <div className="grid grid-cols-4 gap-6">
        {/* Sidebar filters */}
        <div className="col-span-1 hidden lg:block">
          <ProductFilter />
        </div>

        {/* Product grid */}
        <div className="col-span-4 lg:col-span-3">
          <div className="flex justify-between items-center mb-6">
            <h1 className="text-2xl font-bold">
              {categoryId === 'business' && 'Sách Kinh Doanh'}
              {categoryId === 'literature' && 'Sách Văn Học'}
              {categoryId === 'children' && 'Sách Thiếu Nhi'}
              {categoryId === 'education' && 'Sách Giáo Dục'}
            </h1>
            
            <select className="input-field max-w-[200px]">
              <option value="newest">Mới nhất</option>
              <option value="price-asc">Giá tăng dần</option>
              <option value="price-desc">Giá giảm dần</option>
              <option value="bestseller">Bán chạy nhất</option>
            </select>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {/* Product cards */}
            {products.map(product => (
              <div key={product.id} className="bg-white rounded-lg shadow-sm hover:shadow-md transition">
                <img 
                  src={product.image} 
                  alt={product.title}
                  className="w-full aspect-[3/4] object-cover rounded-t-lg"
                />
                <div className="p-4">
                  <div className="text-sm text-gray-500">{product.publisher}</div>
                  <h3 className="font-medium mt-1">{product.title}</h3>
                  <div className="text-sm text-gray-500 mt-1">{product.author}</div>
                  <div className="mt-2 flex items-baseline gap-2">
                    <span className="text-lg font-bold text-red-600">
                      {product.price.toLocaleString()}₫
                    </span>
                    <span className="text-sm text-gray-400 line-through">
                      {product.originalPrice.toLocaleString()}₫
                    </span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  )
}

export default ProductList