// src/pages/ProductList.tsx
import { useEffect, useState, useCallback } from 'react'
import { useParams, useSearchParams, useNavigate } from 'react-router-dom'
import { useDispatch } from 'react-redux'
import { AppDispatch } from '@/store'
import { searchMedia } from '@/store/mediaSlice'
import { addToCart } from '@/store/cartSlice'
import ProductFilter from '@/components/product/ProductFilter'
import { Alert } from '@/components/ui/alert'
import { Pagination } from '@/components/ui/pagination'
import { ShoppingCart, Eye, Heart, ChevronRight } from 'lucide-react'
import { Media } from '@/types/api'
import { toast } from 'react-toastify'

// Types
interface CategoryOption {
  id: string
  name: string
  mediaType: string
  icon?: string
}

interface SortOption {
  value: string
  label: string
}

// Constants
const CATEGORIES: CategoryOption[] = [
  { id: 'book', name: 'Sách', mediaType: 'Book' },
  { id: 'cd', name: 'CD', mediaType: 'CD' },
  { id: 'dvd', name: 'DVD', mediaType: 'DVD' }
]

const SORT_OPTIONS: SortOption[] = [
  { value: 'newest', label: 'Mới nhất' },
  { value: 'price-asc', label: 'Giá tăng dần' },
  { value: 'price-desc', label: 'Giá giảm dần' }
]

// Loading Skeleton
const ProductSkeleton = () => (
  <div className="animate-pulse">
    <div className="aspect-[2/3] bg-gray-200 rounded-lg mb-4"></div>
    <div className="space-y-2">
      <div className="h-4 bg-gray-200 rounded w-3/4"></div>
      <div className="h-4 bg-gray-200 rounded w-1/2"></div>
      <div className="h-4 bg-gray-200 rounded w-1/4"></div>
    </div>
  </div>
)

// Product Card Component
interface ProductCardProps {
  product: Media
  onAddToCart: (id: string) => Promise<void>
}

const ProductCard = ({ product, onAddToCart }: ProductCardProps) => {
  const navigate = useNavigate()
  const [showDetails, setShowDetails] = useState(false)
  const [isAdding, setIsAdding] = useState(false)

  const handleAddToCart = async (e: React.MouseEvent) => {
    e.preventDefault()
    e.stopPropagation()
    setIsAdding(true)
    try {
      await onAddToCart(product.id)
      // toast.success('Đã thêm vào giỏ hàng!')
      toast.success('Đã thêm vào giỏ hàng! Ấn để xem giỏ hàng', {
        autoClose: 5000,
        closeOnClick: true,
        onClick: () => navigate('/cart')
      })
      
    } catch (error) {
      toast.error('Có lỗi xảy ra khi thêm vào giỏ hàng')
    } finally {
      setIsAdding(false)
    }
  }

  const handleViewDetail = (e: React.MouseEvent) => {
    e.preventDefault()
    navigate(`/product/${product.id}`)
  }

  const handleAddToWishlist = (e: React.MouseEvent) => {
    e.preventDefault()
    e.stopPropagation()
    toast.success('Đã thêm vào danh sách yêu thích!')
    navigate('/wishlist')
  }

  return (
    <div 
      className="group relative bg-white rounded-lg overflow-hidden shadow-sm hover:shadow-md transition-all duration-300"
      onClick={handleViewDetail}
    >
      {/* Product card content from previous code */}
      <div className="aspect-[2/3] relative overflow-hidden bg-gray-100">
        <img
          src={product.imageUrl || '/api/placeholder/300/450'}
          alt={product.name}
          className="w-full h-full object-cover transition-transform duration-300 group-hover:scale-105"
          loading="lazy"
        />
        
        <div 
          className={`absolute inset-0 bg-black/70 flex items-center justify-center transition-opacity duration-300
            ${showDetails ? 'opacity-100' : 'opacity-0'}`}
          onMouseEnter={() => setShowDetails(true)}
          onMouseLeave={() => setShowDetails(false)}
        >
          <div className="text-white p-6 text-center transform transition-transform duration-300 translate-y-4 group-hover:translate-y-0">
            <h4 className="font-bold mb-2 line-clamp-2">{product.name}</h4>
            <p className="text-sm mb-2 text-gray-300">{product.author}</p>
            <p className="text-sm mb-4 text-gray-300">{product.publisherName}</p>
            <div className="flex gap-3 justify-center">
              <button
                className="p-2 rounded-full bg-white/20 hover:bg-white/40 transition transform hover:scale-110"
                onClick={handleViewDetail}
                title="Xem chi tiết"
              >
                <Eye className="w-5 h-5" />
              </button>
              <button
                className={`p-2 rounded-full transition transform hover:scale-110 ${
                  isAdding ? 'bg-green-500' : 'bg-white/20 hover:bg-white/40'
                }`}
                onClick={handleAddToCart}
                disabled={isAdding}
                title="Thêm vào giỏ hàng"
              >
                <ShoppingCart className="w-5 h-5" />
              </button>
              <button
                className="p-2 rounded-full bg-white/20 hover:bg-white/40 transition transform hover:scale-110"
                onClick={handleAddToWishlist}
                title="Thêm vào yêu thích"
              >
                <Heart className="w-5 h-5" />
              </button>
            </div>
          </div>
        </div>
      </div>

      <div className="p-4">
        <h3 className="font-medium text-gray-900 group-hover:text-blue-600 transition line-clamp-2 min-h-[48px]">
          {product.name}
        </h3>
        <p className="text-sm text-gray-500 mt-1">{product.author}</p>
        <div className="mt-2 flex items-baseline gap-2">
          <span className="text-lg font-bold text-red-600">
            {product.price.toLocaleString()}₫
          </span>
        </div>
      </div>
    </div>
  )
}

// Helper function to get mediaType from categoryId
const getCategoryMediaType = (categoryId: string | undefined) => {
  const category = CATEGORIES.find(cat => cat.id === categoryId)
  return category?.mediaType || 'Book' // Default to Book if not found
}

// Main Component
const ProductList = () => {
  const navigate = useNavigate()
  const { categoryId } = useParams()
  const [searchParams, setSearchParams] = useSearchParams()
  const dispatch: AppDispatch = useDispatch()

  // States
  // States
  const [currentPage, setCurrentPage] = useState(1)
  const [filteredProducts, setFilteredProducts] = useState<Media[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [sortBy, setSortBy] = useState(searchParams.get('sort') || 'newest')

  // Filter and sort function
  // Filter and sort function
  const filterAndSortProducts = useCallback((products: Media[], searchParams: URLSearchParams, sortBy: string) => {
    let result = [...products]

    // Apply price filters
    const priceRanges = searchParams.getAll('price')
    if (priceRanges.length > 0) {
      result = result.filter(product => {
        return priceRanges.some(range => {
          const [min, max] = range.split('-').map(Number)
          return product.price >= min && product.price <= max
        })
      })
    }

    // Apply publisher filter
    const publishers = searchParams.getAll('publisher')
    if (publishers.length > 0) {
      result = result.filter(product => 
        publishers.some(pub => 
          product.publisherName.toLowerCase().includes(pub.toLowerCase())
        )
      )
    }

    // Apply sorting
    result.sort((a, b) => {
      switch (sortBy) {
        case 'price-asc':
          return a.price - b.price
        case 'price-desc':
          return b.price - a.price
        case 'newest':
        default:
          return 0 // Preserve original order for newest
      }
    })

    return result
  }, [])

  // Handlers
  const handleSortChange = (e: React.ChangeEvent<HTMLSelectElement>) => {
    const newSort = e.target.value
    setSortBy(newSort)
    setSearchParams(prev => {
      prev.set('sort', newSort)
      return prev
    })
  }

  const handlePageChange = (page: number) => {
    setCurrentPage(page)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  const handleCategoryChange = (category: string) => {
    navigate(`/category/${category}`)
    setCurrentPage(1)
  }

  // API integration
  // API integration
  useEffect(() => {
    const fetchProducts = async () => {
      setLoading(true)
      setError(null)
      try {
        const result = await dispatch(searchMedia({
          mediaType: getCategoryMediaType(categoryId),
          page: currentPage,
          pageSize: 20,
          searchTerm: searchParams.get('q') || undefined,
          author: searchParams.get('author') || undefined,
          publisher: searchParams.get('publisher') || undefined,
        })).unwrap()

        if (result?.items) {
          // Apply filters and sorting directly to API results
          const filtered = filterAndSortProducts(result.items, searchParams, sortBy)
          setFilteredProducts(filtered)
        }
      } catch (error) {
        setError('Có lỗi xảy ra khi tải dữ liệu. Vui lòng thử lại sau.')
      } finally {
        setLoading(false)
      }
    }

    fetchProducts()
  }, [dispatch, categoryId, currentPage, filterAndSortProducts, searchParams, sortBy])

  const handleAddToCart = async (mediaId: string) => {
    try {
      await dispatch(addToCart({
        mediaId,
        quantity: 1
      })).unwrap()
    } catch (error) {
      throw error
    }
  }

  // Get current category
  const currentCategory = CATEGORIES.find(cat => cat.id === categoryId) 
    || { id: 'all', name: 'Tất cả sản phẩm', mediaType: 'Book' }

  // Calculate pagination
  const totalPages = Math.ceil(filteredProducts.length / 12)
  const currentProducts = filteredProducts.slice((currentPage - 1) * 12, currentPage * 12)

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Breadcrumb */}
      <div className="bg-white border-b">
        <div className="container mx-auto px-4 py-4">
          <div className="flex items-center gap-2 text-sm text-gray-500">
            <a href="/" className="hover:text-blue-600">Trang chủ</a>
            <ChevronRight className="w-4 h-4" />
            <span className="text-gray-900">
              {currentCategory.name}
            </span>
          </div>
        </div>
      </div>

      <div className="container mx-auto px-4 py-8">
        {/* Category quick links */}
        <div className="flex gap-4 mb-8 overflow-x-auto pb-4 scrollbar-hide">
          {CATEGORIES.map((category) => (
            <button
              key={category.id}
              onClick={() => handleCategoryChange(category.id)}
              className={`px-6 py-2 rounded-full whitespace-nowrap transition-all
                ${categoryId === category.id 
                  ? 'bg-blue-600 text-white' 
                  : 'bg-white text-gray-700 hover:bg-gray-50'}`}
            >
              {category.name}
            </button>
          ))}
        </div>

        <div className="grid grid-cols-4 gap-8">
          {/* Sidebar */}
          <div className="col-span-1">
            <ProductFilter />
          </div>

          {/* Main content */}
          <div className="col-span-3">
            {/* Header */}
            <div className="flex justify-between items-center mb-6">
              <h1 className="text-2xl font-bold">
                {currentCategory.name}
              </h1>
              <div className="flex items-center gap-4">
                <select 
                  className="input-field max-w-[200px]"
                  value={sortBy}
                  onChange={handleSortChange}
                >
                  {SORT_OPTIONS.map(option => (
                    <option key={option.value} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
              </div>
            </div>

            {/* Error message */}
            {error && (
              <Alert variant="destructive" className="mb-6">
                {error}
              </Alert>
            )}

            {/* Products grid */}
            {loading ? (
              <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 2xl:grid-cols-5 gap-6">
                {Array.from({ length: 6 }).map((_, i) => (
                  <ProductSkeleton key={i} />
                ))}
              </div>
            ) : currentProducts.length > 0 ? (
              <>
                <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 2xl:grid-cols-5 gap-6">
                  {currentProducts.map((product) => (
                    <ProductCard
                      key={product.id}
                      product={product}
                      onAddToCart={handleAddToCart}
                    />
                  ))}
                </div>
                
                {/* Pagination */}
                {totalPages > 1 && (
                  <div className="mt-8">
                    <Pagination
                      currentPage={currentPage}
                      pageSize={12}
                      total={filteredProducts.length}
                      onChange={handlePageChange}
                    />
                  </div>
                )}
              </>
            ) : (
              <div className="text-center py-12">
                <p className="text-gray-500 mb-4">Không tìm thấy sản phẩm phù hợp</p>
                <button
                  onClick={() => {
                    setSearchParams(new URLSearchParams())
                    setCurrentPage(1)
                  }}
                  className="text-blue-600 hover:text-blue-700"
                >
                  Xóa bộ lọc
                </button>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  )
}

export default ProductList