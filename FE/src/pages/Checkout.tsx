// src/pages/Checkout.tsx
import { useState, useEffect } from "react"
import { useNavigate } from "react-router-dom"
import { useDispatch, useSelector } from "react-redux"
import { AppDispatch, RootState } from "@/store"
import { createOrder } from "@/store/cartSlice"
import { Alert } from "@/components/ui/alert"
import { toast } from "react-toastify"
import { useSession } from '@/hooks/useSession'

interface CheckoutForm {
  fullName: string
  email: string
  phone: string
  address: string
  district: string
  city: string
  note: string
  paymentMethod: "cod" | "banking"
}

const Checkout = () => {
  const navigate = useNavigate()
  const dispatch = useDispatch<AppDispatch>()
  
  const { items, total, loading: cartLoading } = useSelector((state: RootState) => state.cart)
  const { user } = useSelector((state: RootState) => state.auth)
  
  // Ensure session is initialized
  useSession()

  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  const [formData, setFormData] = useState<CheckoutForm>({
    fullName: user?.name || "",
    email: user?.email || "", // Now editable if not logged in
    phone: "",
    address: "",
    district: "",
    city: "",
    note: "",
    paymentMethod: "cod"
  })

  useEffect(() => {
    // Nếu không có items trong cart, redirect về cart
    if (!cartLoading && items.length === 0) {
      navigate("/cart")
    }
  }, [items, cartLoading, navigate])

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setError(null)
  
    try {
      setLoading(true)
      
      // Validate form
      if (!formData.phone || !formData.address || !formData.district || !formData.city) {
        throw new Error("Vui lòng điền đầy đủ thông tin giao hàng")
      }
  
      // Format data for API
      const orderData = {
        deliveryInfo: {
          phoneNumber: formData.phone,
          username: formData.fullName,
          village: formData.address,
          district: formData.district,
          province: formData.city,
        },
        selectedMediaIds: items.map(item => item.mediaId)
      }
  
      // Create order
      await dispatch(createOrder(orderData)).unwrap()
      
      // Thanh toán COD - chuyển đến trang kết quả trực tiếp
      if (formData.paymentMethod === 'cod') {
        navigate('/payment-result?status=success')
      } 
      // Thanh toán banking - tạm thời cũng chuyển đến success 
      // (Sau này sẽ tích hợp cổng thanh toán)
      else {
        navigate('/payment-result?status=success') 
      }
  
    } catch (err: any) {
      setError(err.message || "Có lỗi xảy ra khi đặt hàng")
      toast.error(err.message || "Có lỗi xảy ra khi đặt hàng")
    } finally {
      setLoading(false)
    }
  }
  return (
    <div className="container mx-auto px-4 py-8">
      <div className="max-w-6xl mx-auto">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Form thông tin */}
          <div className="lg:col-span-2">
            <div className="bg-white rounded-lg shadow-sm p-6">
              <h2 className="text-2xl font-bold mb-6">Thông tin đặt hàng</h2>

              {error && (
                <Alert variant="destructive" className="mb-6">
                  {error}
                </Alert>
              )}

              <form onSubmit={handleSubmit} className="space-y-6">
                <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Họ và tên *
                    </label>
                    <input
                      type="text"
                      required
                      className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                      value={formData.fullName}
                      onChange={(e) =>
                        setFormData({ ...formData, fullName: e.target.value })
                      }
                    />
                  </div>

                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Email *
                    </label>
                    <input
                      type="email"
                      required
                      className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                      value={formData.email}
                      onChange={(e) => setFormData({ ...formData, email: e.target.value })}
                    />
                  </div>

                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Số điện thoại *
                    </label>
                    <input
                      type="tel"
                      required
                      className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                      value={formData.phone}
                      onChange={(e) =>
                        setFormData({ ...formData, phone: e.target.value })
                      }
                    />
                  </div>

                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Địa chỉ *
                    </label>
                    <input
                      type="text"
                      required
                      className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                      value={formData.address}
                      onChange={(e) =>
                        setFormData({ ...formData, address: e.target.value })
                      }
                    />
                  </div>

                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Quận/Huyện *
                    </label>
                    <input
                      type="text"
                      required
                      className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                      value={formData.district}
                      onChange={(e) =>
                        setFormData({ ...formData, district: e.target.value })
                      }
                    />
                  </div>

                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Tỉnh/Thành phố *
                    </label>
                    <input
                      type="text"
                      required
                      className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                      value={formData.city}
                      onChange={(e) =>
                        setFormData({ ...formData, city: e.target.value })
                      }
                    />
                  </div>
                </div>

                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Ghi chú
                  </label>
                  <textarea
                    className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                    rows={3}
                    value={formData.note}
                    onChange={(e) =>
                      setFormData({ ...formData, note: e.target.value })
                    }
                  />
                </div>

                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Phương thức thanh toán *
                  </label>
                  <div className="space-y-3">
                    <label className="flex items-center gap-3 p-4 border rounded-lg cursor-pointer hover:bg-gray-50">
                      <input
                        type="radio"
                        name="paymentMethod"
                        value="cod"
                        checked={formData.paymentMethod === "cod"}
                        onChange={(e) =>
                          setFormData({
                            ...formData,
                            paymentMethod: e.target.value as "cod" | "banking",
                          })
                        }
                        className="w-4 h-4 text-blue-600"
                      />
                      <div>
                        <div className="font-medium">Thanh toán khi nhận hàng (COD)</div>
                        <div className="text-sm text-gray-500">Thanh toán bằng tiền mặt khi nhận hàng</div>
                      </div>
                    </label>

                    <label className="flex items-center gap-3 p-4 border rounded-lg cursor-pointer hover:bg-gray-50">
                      <input
                        type="radio"
                        name="paymentMethod"
                        value="banking"
                        checked={formData.paymentMethod === "banking"}
                        onChange={(e) =>
                          setFormData({
                            ...formData,
                            paymentMethod: e.target.value as "cod" | "banking",
                          })
                        }
                        className="w-4 h-4 text-blue-600"
                      />
                      <div>
                        <div className="font-medium">Chuyển khoản ngân hàng</div>
                        <div className="text-sm text-gray-500">Thanh toán qua internet banking</div>
                      </div>
                    </label>
                  </div>
                </div>

                <button
                  type="submit"
                  disabled={loading}
                  className="w-full bg-blue-600 text-white p-3 rounded-lg hover:bg-blue-700 disabled:opacity-50"
                >
                  {loading ? "Đang xử lý..." : "Đặt hàng"}
                </button>
              </form>
            </div>
          </div>

          {/* Thông tin đơn hàng */}
          <div className="lg:col-span-1">
            <div className="bg-white rounded-lg shadow-sm p-6 sticky top-4">
              <h3 className="text-lg font-bold mb-4">Đơn hàng của bạn</h3>
              
              <div className="space-y-4 mb-6">
                {items.map((item) => (
                  <div key={item.mediaId} className="flex justify-between">
                    <div className="flex-1 pr-4">
                      <div className="font-medium line-clamp-1">
                        {item.mediaName}
                      </div>
                      <div className="text-sm text-gray-500">
                        SL: {item.quantity}
                      </div>
                    </div>
                    <div className="font-medium whitespace-nowrap">
                      {(item.price * item.quantity).toLocaleString()}₫
                    </div>
                  </div>
                ))}
              </div>

              <div className="border-t pt-4">
                <div className="flex justify-between mb-2">
                  <span className="text-gray-600">Tạm tính</span>
                  <span>{total.toLocaleString()}₫</span>
                </div>
                <div className="flex justify-between mb-4">
                  <span className="text-gray-600">Phí vận chuyển</span>
                  <span>{total >= 249000 ? 'Miễn phí' : '30.000₫'}</span>
                </div>
                <div className="flex justify-between font-bold text-lg">
                  <span>Tổng cộng</span>
                  <span className="text-red-600">
                    {(total >= 249000 ? total : total + 30000).toLocaleString()}₫
                  </span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}

export default Checkout