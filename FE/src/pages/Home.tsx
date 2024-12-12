// src/pages/Home.tsx
import { Link } from "react-router-dom";

const Home = () => {
  const products = [
    {
      id: 1,
      title: "Thầy cô giáo hạnh phúc sẽ thay đổi thế giới 2",
      author: "Thích Nhất Hạnh",
      price: 67320,
      originalPrice: 99000,
      image: "https://placehold.co/200x300",
      publisher: "THÁI HÀ BOOKS",
      discount: 32,
    },
    // Thêm sản phẩm khác...
  ];

  const promotions = [
    {
      code: "FREE249HCM",
      description: "Miễn phí vận chuyển HCM",
      condition: "Đơn hàng từ 249k",
      icon: "🚚",
    },
    {
      code: "FREE299TQ",
      description: "Miễn phí vận chuyển toàn quốc",
      condition: "Đơn hàng từ 299k",
      icon: "🎁",
    },
  ];

  const categories = [
    "Sách mới",
    "Bestseller",
    "Sách kinh doanh",
    "Sách văn học",
    "Sách thiếu nhi",
  ];

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Hero Section */}
      <div className="bg-gradient-to-r from-blue-600 to-blue-800 text-white">
        <div className="container mx-auto px-4 py-12">
          <h1 className="text-4xl md:text-5xl font-bold mb-4">
            SÁCH HAY THÁNG 11
          </h1>
          <p className="text-xl mb-8 text-blue-100">
            Khám phá hàng ngàn đầu sách chất lượng với giá tốt nhất
          </p>
          <div className="flex gap-4">
            <button className="bg-white text-blue-600 px-8 py-3 rounded-full font-semibold hover:bg-blue-50 transition">
              Khám phá ngay
            </button>
            <button className="border-2 border-white text-white px-8 py-3 rounded-full font-semibold hover:bg-white/10 transition">
              Xem khuyến mãi
            </button>
          </div>
        </div>
      </div>

      {/* Categories */}
      <div className="container mx-auto px-4 py-8">
        <div className="flex overflow-x-auto gap-4 pb-4 scrollbar-hide">
          {categories.map((category, index) => (
            <button
              key={index}
              className="px-6 py-2 bg-white rounded-full shadow-sm hover:shadow-md transition whitespace-nowrap border border-gray-100"
            >
              {category}
            </button>
          ))}
        </div>
      </div>

      {/* Promotions */}
      <div className="container mx-auto px-4 mb-12">
        <h2 className="text-2xl font-bold mb-6">Ưu đãi đặc biệt</h2>
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          {promotions.map((promo, index) => (
            <div
              key={index}
              className="bg-white rounded-xl shadow-sm hover:shadow-md transition p-6 border border-gray-100"
            >
              <div className="flex items-center gap-4">
                <span className="text-4xl">{promo.icon}</span>
                <div>
                  <div className="font-bold text-blue-600 mb-1">
                    {promo.code}
                  </div>
                  <div className="text-lg">{promo.description}</div>
                  <div className="text-sm text-gray-500 mt-1">
                    {promo.condition}
                  </div>
                </div>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* Products Grid */}
      <div className="container mx-auto px-4 pb-16">
        <h2 className="text-2xl font-bold mb-6">Sách nổi bật</h2>
        <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-5 gap-6">
          {products.map((product) => (
            <Link
              to={`/product/${product.id}`}
              key={product.id}
              className="group"
            >
              <div className="bg-white rounded-xl overflow-hidden shadow-sm hover:shadow-md transition">
                {/* Discount badge */}
                {product.discount && (
                  <div className="absolute top-2 right-2 bg-red-500 text-white text-xs font-bold px-2 py-1 rounded">
                    -{product.discount}%
                  </div>
                )}

                <div className="relative">
                  <img
                    src={product.image}
                    alt={product.title}
                    className="w-full aspect-[3/4] object-cover"
                  />
                  <div className="absolute inset-0 bg-black/0 group-hover:bg-black/5 transition-all duration-300" />
                </div>

                <div className="p-4">
                  <div className="text-sm font-medium text-gray-500 mb-1">
                    {product.publisher}
                  </div>
                  <h3 className="font-medium text-gray-800 group-hover:text-blue-600 transition line-clamp-2 min-h-[48px]">
                    {product.title}
                  </h3>
                  <div className="text-sm text-gray-500 mb-2">
                    {product.author}
                  </div>
                  <div className="flex items-baseline gap-2">
                    <span className="font-bold text-red-600 text-lg">
                      {product.price.toLocaleString()}₫
                    </span>
                    <span className="text-sm text-gray-400 line-through">
                      {product.originalPrice.toLocaleString()}₫
                    </span>
                  </div>
                </div>

                {/* Quick add button */}
                <div className="px-4 pb-4">
                  <button className="w-full bg-gray-100 text-gray-800 py-2 rounded-lg hover:bg-blue-600 hover:text-white transition">
                    Thêm vào giỏ
                  </button>
                </div>
              </div>
            </Link>
          ))}
        </div>
      </div>
    </div>
  );
};

export default Home;
