// src/pages/NotFound.tsx
import { Link } from 'react-router-dom'

export const NotFound = () => {
  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-50">
      <div className="text-center">
        <h1 className="text-9xl font-bold text-blue-600">404</h1>
        <p className="mt-4 text-xl text-gray-600">Không tìm thấy trang</p>
        <p className="mt-2 text-gray-500">
          Trang bạn đang tìm kiếm không tồn tại hoặc đã bị di chuyển.
        </p>
        <Link
          to="/"
          className="mt-6 inline-block bg-blue-600 text-white px-8 py-3 rounded-lg hover:bg-blue-700"
        >
          Về trang chủ
        </Link>
      </div>
    </div>
  )
}

export default NotFound