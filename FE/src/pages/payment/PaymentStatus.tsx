import { useEffect } from 'react'
import { useSearchParams, Link, useNavigate } from 'react-router-dom'
import { CheckCircle } from 'lucide-react'

const PaymentStatus = () => {
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  
  const orderId = searchParams.get('orderId')
  const status = searchParams.get('status')

  useEffect(() => {
    if (!orderId || !status) {
      navigate('/')
    }
  }, [orderId, status, navigate])

  if (!orderId || !status) return null

  return (
    <div className="min-h-screen bg-gray-50 flex flex-col justify-center py-12 sm:px-6 lg:px-8">
      <div className="mt-8 sm:mx-auto sm:w-full sm:max-w-md">
        <div className="bg-white py-8 px-4 shadow sm:rounded-lg sm:px-10 text-center">
          <div className="mb-4 flex justify-center">
            <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-green-100">
              <CheckCircle className="h-8 w-8 text-green-600" />
            </div>
          </div>
          
          <h2 className="mt-2 text-2xl font-bold text-gray-900">
            Thanh toán thành công!
          </h2>
          
          <div className="mt-4">
            <p className="text-gray-600">
              Cảm ơn bạn đã thanh toán. Đơn hàng của bạn đã được xác nhận.
            </p>
            <p className="mt-1 text-sm text-gray-500">
              Mã đơn hàng: {orderId}
            </p>
          </div>

          <div className="mt-8 flex flex-col space-y-3">
            <Link
              to="/orders"
              className="inline-flex justify-center rounded-md border border-transparent bg-blue-600 px-4 py-2 text-sm font-medium text-white shadow-sm hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
            >
              Kiểm tra đơn hàng
            </Link>
            
            <Link
              to="/"
              className="inline-flex justify-center rounded-md border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-700 shadow-sm hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
            >
              Tiếp tục mua sắm
            </Link>
          </div>
        </div>
      </div>
    </div>
  )
}

export default PaymentStatus