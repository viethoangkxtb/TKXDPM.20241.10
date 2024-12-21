// src/pages/ProductDetail.tsx
import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { useDispatch } from 'react-redux'
import { AppDispatch } from '@/store'
import { getMediaById } from '@/store/mediaSlice'
import { addToCart } from '@/store/cartSlice'
import { Media } from '@/types/api'
import { ShoppingCart, Heart, Truck, Shield, ArrowLeft } from 'lucide-react'
import { toast } from 'react-toastify'

const ProductDetail = () => {
  const { id } = useParams()
  const navigate = useNavigate()
  const dispatch = useDispatch<AppDispatch>()
  
  const [product, setProduct] = useState<Media | null>(null)
  const [quantity, setQuantity] = useState(1)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [addingToCart, setAddingToCart] = useState(false)

  useEffect(() => {
    const fetchProduct = async () => {
      if (!id) return
      
      try {
        setLoading(true)
        const result = await dispatch(getMediaById(id)).unwrap()
        if (result) {
          setProduct(result)
        }
      } catch (error) {
        setError('Không thể tải thông tin sản phẩm')
        console.error('Error fetching product:', error)
      } finally {
        setLoading(false)
      }
    }

    fetchProduct()
  }, [id, dispatch])

  const handleQuantityChange = (value: number) => {
    if (value < 1) return
    if (product && value > product.inventoryQuantity) {
      toast.warning('Số lượng vượt quá hàng có sẵn')
      return
    }
    setQuantity(value)
  }

  const handleAddToCart = async () => {
    if (!product) return

    try {
      setAddingToCart(true)
      await dispatch(addToCart({
        mediaId: product.id,
        quantity
      })).unwrap()
      
      // toast.success('Đã thêm vào giỏ hàng!')
      toast.success('Thêm vào giỏ hàng thành công! Ấn để xem giỏ hàng', {
        autoClose: 5000,
        closeOnClick: true,
        onClick: () => navigate('/cart')
      })

      // if (viewCart) {
      //   navigate('/cart')
      // }
    } catch (error) {
      toast.error('Có lỗi xảy ra khi thêm vào giỏ hàng')
    } finally {
      setAddingToCart(false)
    }
  }

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>
    )
  }

  if (error || !product) {
    return (
      <div className="min-h-screen flex flex-col items-center justify-center">
        <p className="text-red-600 mb-4">{error || 'Không tìm thấy sản phẩm'}</p>
        <button
          onClick={() => navigate(-1)}
          className="flex items-center text-blue-600 hover:underline"
        >
          <ArrowLeft className="w-4 h-4 mr-2" />
          Quay lại
        </button>
      </div>
    )
  }

  return (
    <div className="container mx-auto px-4 py-8">
      {/* Breadcrumb */}
      <div className="mb-8">
        <button
          onClick={() => navigate(-1)}
          className="flex items-center text-gray-600 hover:text-blue-600"
        >
          <ArrowLeft className="w-4 h-4 mr-2" />
          Quay lại
        </button>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
        {/* Product Image */}
        <div className="space-y-4 ">
          <div className="aspect-[3/4] rounded-lg overflow-hidden bg-gray-100 xl:max-h-[80%]">
            <img
              src={product.imageUrl || '/api/placeholder/600/800'}
              alt={product.name}
              className="w-full h-full object-cover"
            />
          </div>
        </div>

        {/* Product Info */}
        <div className="space-y-6">
          {/* Basic Info */}
          <div>
            <h1 className="text-2xl lg:text-3xl font-bold mb-2">
              {product.name}
            </h1>
            <div className="space-y-2">
              <p className="text-gray-600">
                Tác giả: <span className="text-blue-600">{product.author}</span>
              </p>
              <p className="text-gray-600">
                Nhà xuất bản: {product.publisherName}
              </p>
            </div>
          </div>

          {/* Price */}
          <div className="p-4 bg-gray-50 rounded-lg">
            <div className="text-3xl font-bold text-red-600">
              {product.price.toLocaleString()}₫
            </div>
          </div>

          {/* Quantity and Add to Cart */}
          <div className="space-y-4">
            <div className="flex items-center space-x-4">
              <label className="text-gray-600">Số lượng:</label>
              <div className="flex items-center border rounded">
                <button
                  className="px-4 py-2 hover:bg-gray-100"
                  onClick={() => handleQuantityChange(quantity - 1)}
                >
                  -
                </button>
                <input
                  type="number"
                  min="1"
                  max={product.inventoryQuantity}
                  value={quantity}
                  onChange={(e) => handleQuantityChange(Number(e.target.value))}
                  className="w-16 text-center border-x py-2"
                />
                <button
                  className="px-4 py-2 hover:bg-gray-100"
                  onClick={() => handleQuantityChange(quantity + 1)}
                >
                  +
                </button>
              </div>
              <span className="text-sm text-gray-500">
                {product.inventoryQuantity} sản phẩm có sẵn
              </span>
            </div>

            <div className="flex flex-col sm:flex-row gap-4">
              <button
                onClick={handleAddToCart}
                disabled={addingToCart || product.inventoryQuantity === 0}
                className="flex-1 bg-blue-600 text-white px-8 py-3 rounded-lg hover:bg-blue-700 disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-2"
              >
                <ShoppingCart className="w-5 h-5" />
                {addingToCart ? 'Đang thêm...' : 'Thêm vào giỏ'}
              </button>
              <button className="flex-1 border border-gray-300 px-8 py-3 rounded-lg hover:bg-gray-50 flex items-center justify-center gap-2">
                <Heart className="w-5 h-5" />
                Yêu thích
              </button>
            </div>
          </div>

          {/* Benefits */}
          <div className="border-t pt-6 space-y-4">
            <div className="flex items-center gap-4">
              <Truck className="w-6 h-6 text-blue-600" />
              <div>
                <h4 className="font-medium">Miễn phí giao hàng</h4>
                <p className="text-sm text-gray-600">Cho đơn hàng từ 249.000đ</p>
              </div>
            </div>
            <div className="flex items-center gap-4">
              <Shield className="w-6 h-6 text-blue-600" />
              <div>
                <h4 className="font-medium">Đảm bảo chất lượng</h4>
                <p className="text-sm text-gray-600">7 ngày đổi trả dễ dàng</p>
              </div>
            </div>
          </div>

          {/* Description */}
          <div className="border-t pt-6">
            <h3 className="text-lg font-bold mb-4">Mô tả sản phẩm</h3>
            <div className="prose max-w-none">
              {/* Add your description here */}
              <p className="text-gray-600">
                Thông tin đang được cập nhật...
              </p>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}

export default ProductDetail