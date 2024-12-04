// src/components/common/Footer.tsx
const Footer = () => {
    return (
      <footer className="bg-gray-100">
        <div className="container mx-auto px-4 py-8">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-8">
            <div>
              <h3 className="font-bold mb-4">Về 1V4H BOOKS</h3>
              <ul className="space-y-2">
                <li>Giới thiệu</li>
                <li>Liên hệ</li>
              </ul>
            </div>
            <div>
              <h3 className="font-bold mb-4">Chính sách</h3>
              <ul className="space-y-2">
                <li>Chính sách đổi trả</li>
                <li>Chính sách vận chuyển</li>
              </ul>
            </div>
            <div>
              <h3 className="font-bold mb-4">Kết nối với chúng tôi</h3>
              <div className="flex space-x-4">
                <span>Facebook</span>
                <span>Instagram</span>
              </div>
            </div>
            <div>
              <h3 className="font-bold mb-4">Đăng ký nhận tin</h3>
              <input
                type="email"
                placeholder="Email của bạn"
                className="w-full px-4 py-2 rounded border"
              />
            </div>
          </div>
        </div>
      </footer>
    )
  }
  
  export default Footer