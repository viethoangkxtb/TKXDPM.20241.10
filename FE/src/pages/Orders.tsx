import { useEffect } from "react"
import { useDispatch, useSelector } from "react-redux"
import { AppDispatch, RootState } from "@/store"
import { fetchOrders } from "@/store/orderSlice"
import { Link } from "react-router-dom"
import { paymentService } from "@/services/payment"
import { toast } from "react-toastify"

const Orders = () => {
  const dispatch = useDispatch<AppDispatch>()
  const { orders, loading, error } = useSelector((state: RootState) => state.orders)

  useEffect(() => {
    dispatch(fetchOrders())
  }, [dispatch])

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'created':
        return 'bg-yellow-100 text-yellow-800'
      case 'processing':
        return 'bg-blue-100 text-blue-800'
      case 'completed':
        return 'bg-green-100 text-green-800'
      case 'cancelled':
        return 'bg-red-100 text-red-800'
      default:
        return 'bg-gray-100 text-gray-800'
    }
  }

  const getStatusText = (status: string) => {
    switch (status.toLowerCase()) {
      case 'created':
        return 'Đã đặt hàng'
      case 'processing':
        return 'Đang xử lý'
      case 'completed':
        return 'Hoàn thành'
      case 'cancelled':
        return 'Đã hủy'
      default:
        return status
    }
  }

  if (loading) {
    return (
      <div className="container mx-auto px-4 py-8">
        <div className="flex justify-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
        </div>
      </div>
    )
  }

  if (error) {
    return (
      <div className="container mx-auto px-4 py-8">
        <div className="text-center">
          <div className="text-red-600 mb-4">{error}</div>
          <Link to="/" className="text-blue-600 hover:underline">
            Về trang chủ
          </Link>
        </div>
      </div>
    )
  }

  return (
    <div className="container mx-auto px-4 py-8">
      <h1 className="text-2xl font-bold mb-8">Đơn hàng của tôi</h1>

      {orders.length === 0 ? (
        <div className="text-center py-8">
          <p className="text-gray-500 mb-4">Bạn chưa có đơn hàng nào</p>
          <Link
            to="/"
            className="inline-block bg-blue-600 text-white px-6 py-2 rounded-lg hover:bg-blue-700"
          >
            Tiếp tục mua sắm
          </Link>
        </div>
      ) : (
        <div className="space-y-6">
          {orders.map((order) => (
            <div key={order.id} className="bg-white rounded-xl shadow-sm p-6">
              <div className="flex items-center justify-between mb-4">
                <div>
                  <div className="text-sm text-gray-500">Mã đơn hàng</div>
                  <div className="font-bold">{order.id}</div>
                </div>
                <div>
                  <div className="text-sm text-gray-500">Ngày đặt</div>
                  <div>
                    {new Date(order.createdAt).toLocaleDateString('vi-VN')}
                  </div>
                </div>
                <div>
                  <div className="text-sm text-gray-500">Tổng tiền</div>
                  <div className="font-bold text-red-600">
                    {order.total.toLocaleString()}₫
                  </div>
                </div>
                <div>
                  <span
                    className={`px-3 py-1 rounded-full text-sm ${getStatusColor(
                      order.status
                    )}`}
                  >
                    {getStatusText(order.status)}
                  </span>
                </div>
              </div>

              <div className="border-t pt-4">
                {order.items.map((item) => (
                  <div key={item.mediaId} className="flex justify-between py-2">
                    <div className="flex gap-4">
                      <img
                        src={item.imageUrl || '/api/placeholder/60/90'}
                        alt={item.mediaName}
                        className="w-16 h-24 object-cover rounded"
                      />
                      <div>
                        <div className="font-medium">{item.mediaName}</div>
                        <div className="text-sm text-gray-500">
                          SL: {item.quantity} x {item.price.toLocaleString()}₫
                        </div>
                      </div>
                    </div>
                    <div className="font-medium">
                      {(item.quantity * item.price).toLocaleString()}₫
                    </div>
                  </div>
                ))}
              </div>

              <div className="mt-4 flex justify-end gap-4">
                <Link
                  to={`/orders/${order.id}`}
                  className="btn btn-secondary"
                >
                  Xem chi tiết
                </Link>
                {order.status === 'Created' ? (
                  <button 
                    onClick={async () => {
                      try {
                        const response = await paymentService.createPaymentUrl(order.id);
                        const paymentUrl = response.data?.data;
                        if (paymentUrl) {
                          window.location.href = paymentUrl;
                        }
                      } catch (error) {
                        console.error('Payment error:', error);
                        toast.error('Có lỗi xảy ra khi tạo liên kết thanh toán');
                      }
                    }}
                    className="btn btn-primary"
                  >
                    Thanh toán
                  </button>
                ) : (
                  <span className="inline-flex items-center px-3 py-1 rounded-lg bg-green-100 text-green-800">
                    <svg className="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M5 13l4 4L19 7" />
                    </svg>
                    Đã thanh toán
                  </span>
                )}
                <button className="btn btn-primary">
                  Mua lại
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}

export default Orders