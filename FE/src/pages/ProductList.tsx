// src/pages/ProductList.tsx
import { useEffect } from 'react'
import { useParams, useSearchParams } from 'react-router-dom'
import { useDispatch, useSelector } from 'react-redux'
import { RootState, AppDispatch } from '../store'
import { searchProducts, setFilters, setPage } from '../store/productSlice'
import ProductFilter from '../components/product/ProductFilter'
import { Alert } from '@/components/ui/alert'
import { Pagination } from '@/components/ui/pagination'

const ProductList = () => {
  const { categoryId } = useParams()
  const [searchParams] = useSearchParams()
  const dispatch: AppDispatch = useDispatch()

  const { items, loading, error, pagination, filters } = useSelector(
    (state: RootState) => state.products
  )

  useEffect(() => {
    const newFilters = {
      mediaType: categoryId,
      searchTerm: searchParams.get('q') || undefined,
      author: searchParams.get('author') || undefined,
      publisher: searchParams.get('publisher') || undefined
    }
    dispatch(setFilters(newFilters))
  }, [categoryId, searchParams, dispatch])

  useEffect(() => {
    dispatch(searchProducts({
      ...filters,
      page: pagination.page,
      pageSize: pagination.pageSize
    }))
  }, [filters, pagination.page, pagination.pageSize, dispatch])

  const handlePageChange = (page: number) => {
    dispatch(setPage(page))
  }

  if (loading) {
    return (
      <div className="flex justify-center items-center min-h-[400px]">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>
    )
  }

  if (error) {
    return (
      <div className="container mx-auto px-4 py-8">
        <Alert variant="destructive">
          <p>{error}</p>
        </Alert>
      </div>
    )
  }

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
            
            <div className="flex items-center space-x-4">
              <span className="text-gray-500">
                {pagination.total} sản phẩm
              </span>
              
              <select className="input-field max-w-[200px]">
                <option value="newest">Mới nhất</option>
                <option value="price-asc">Giá tăng dần</option>
                <option value="price-desc">Giá giảm dần</option>
                <option value="bestseller">Bán chạy nhất</option>
              </select>
            </div>
          </div>

          {items.length > 0 ? (
            <>
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                {items.map(product => (
                  <div key={product.id} className="group">
                    <div className="relative bg-white rounded-xl overflow-hidden shadow-sm hover:shadow-md transition">
                      <div className="aspect-w-3 aspect-h-4">
                        <img 
                          src={product.imageUrl || 'https://placehold.co/300x400'} 
                          alt={product.title}
                          className="object-cover w-full h-full group-hover:scale-105 transition-transform duration-300"
                        />
                      </div>
                      
                      {product.discount > 0 && (
                        <div className="absolute top-2 right-2 bg-red-500 text-white text-xs font-bold px-2 py-1 rounded">
                          -{product.discount}%
                        </div>
                      )}

                      <div className="p-4">
                        <div className="text-sm text-gray-500 mb-1">
                          {product.publisher}
                        </div>
                        <h3 className="font-medium line-clamp-2 group-hover:text-blue-600 transition">
                          {product.title}
                        </h3>
                        <div className="text-sm text-gray-500 mt-1">
                          {product.author}
                        </div>

                        <div className="mt-2 flex items-baseline gap-2">
                          <span className="text-lg font-bold text-red-600">
                            {product.price.toLocaleString()}₫
                          </span>
                          {product.originalPrice > product.price && (
                            <span className="text-sm text-gray-400 line-through">
                              {product.originalPrice.toLocaleString()}₫
                            </span>
                          )}
                        </div>

                        <button className="mt-4 w-full bg-gray-100 text-gray-800 py-2 rounded-lg hover:bg-blue-600 hover:text-white transition duration-300">
                          Thêm vào giỏ
                        </button>
                      </div>
                    </div>
                  </div>
                ))}
              </div>

              <div className="mt-8 flex justify-center">
                <Pagination 
                  currentPage={pagination.page}
                  pageSize={pagination.pageSize}
                  total={pagination.total}
                  onChange={handlePageChange}
                />
              </div>
            </>
          ) : (
            <div className="text-center py-12">
              <p className="text-gray-500">Không tìm thấy sản phẩm phù hợp</p>
            </div>
          )}
        </div>
      </div>
    </div>
  )
}

export default ProductList