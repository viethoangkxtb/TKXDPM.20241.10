// src/pages/PaymentResult.tsx
import { Link, useSearchParams } from 'react-router-dom'

const PaymentResult = () => {
  const [searchParams] = useSearchParams()
  const status = searchParams.get('status')
  const isSuccess = status === 'success'

  return (
    
    <div className="container mx-auto px-4 py-16">
      <div className="max-w-lg mx-auto text-center">
        <div className={`text-6xl mb-4 ${isSuccess ? 'text-green-500' : 'text-red-500'}`}>
          {isSuccess ? '✓' : '✗'}
        </div>
        <h1 className="text-2xl font-bold mb-4">
          {isSuccess ? 'Đặt hàng thành công!' : 'Đặt hàng thất bại'}
        </h1>
        <p className="text-gray-600 mb-8">
          {isSuccess 
            ? 'Cảm ơn bạn đã đặt hàng. Chúng tôi sẽ sớm liên hệ với bạn.' 
            : 'Có lỗi xảy ra trong quá trình đặt hàng. Vui lòng thử lại.'}
        </p>
        {isSuccess ? (
          <div className="space-y-4">
            <div className="bg-gray-50 p-4 rounded">
              <div className="font-medium">Mã đơn hàng</div>
              <div className="text-2xl font-bold text-blue-600">#123456</div>
            </div>
            <Link
              to="/"
              className="inline-block bg-blue-600 text-white px-8 py-3 rounded-lg hover:bg-blue-700"
            >
              Tiếp tục mua sắm
            </Link>
          </div>
        ) : (
          <Link
            to="/checkout"
            className="inline-block bg-blue-600 text-white px-8 py-3 rounded-lg hover:bg-blue-700"
          >
            Thử lại
          </Link>
        )}
      </div>
    </div>
  )
}

export default PaymentResult