// src/pages/Cart.tsx
import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";

const Cart = () => {
  const navigate = useNavigate();

  // Data mẫu cho giỏ hàng
  const [cartItems, setCartItems] = useState([
    {
      id: 1,
      title: "Thầy cô giáo hạnh phúc sẽ thay đổi thế giới 2",
      price: 67320,
      quantity: 1,
      image: "https://placehold.co/100x150",
    },
    {
      id: 2,
      title: "Tay thầy trong tay con",
      price: 53720,
      quantity: 2,
      image: "https://placehold.co/100x150",
    },
  ]);

  const updateQuantity = (id: number, newQuantity: number) => {
    setCartItems((items) =>
      items.map((item) =>
        item.id === id ? { ...item, quantity: newQuantity } : item
      )
    );
  };

  const removeItem = (id: number) => {
    setCartItems((items) => items.filter((item) => item.id !== id));
  };

  const total = cartItems.reduce(
    (sum, item) => sum + item.price * item.quantity,
    0
  );

  return (
    <div className="container mx-auto px-4">
      <h1 className="text-2xl font-bold mb-8">Giỏ hàng</h1>

      {cartItems.length > 0 ? (
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Danh sách sản phẩm */}
          <div className="lg:col-span-2">
            {cartItems.map((item) => (
              <div key={item.id} className="flex gap-4 border-b py-4">
                <img
                  src={item.image}
                  alt={item.title}
                  className="w-24 h-32 object-cover"
                />
                <div className="flex-grow">
                  <h3 className="font-medium">{item.title}</h3>
                  <div className="text-red-600 font-bold mt-2">
                    {item.price.toLocaleString()}₫
                  </div>
                  <div className="flex items-center gap-4 mt-2">
                    <div className="flex items-center border rounded">
                      <button
                        className="px-3 py-1"
                        onClick={() =>
                          updateQuantity(
                            item.id,
                            Math.max(1, item.quantity - 1)
                          )
                        }
                      >
                        -
                      </button>
                      <input
                        type="number"
                        min="1"
                        value={item.quantity}
                        onChange={(e) =>
                          updateQuantity(item.id, Number(e.target.value))
                        }
                        className="w-12 text-center"
                      />
                      <button
                        className="px-3 py-1"
                        onClick={() =>
                          updateQuantity(item.id, item.quantity + 1)
                        }
                      >
                        +
                      </button>
                    </div>
                    <button
                      onClick={() => removeItem(item.id)}
                      className="text-red-600 hover:text-red-700"
                    >
                      Xóa
                    </button>
                  </div>
                </div>
              </div>
            ))}
          </div>

          {/* Tổng tiền và thanh toán */}
          <div className="lg:col-span-1">
            <div className="bg-gray-50 p-6 rounded-lg">
              <h3 className="text-lg font-bold mb-4">Tổng tiền</h3>
              <div className="flex justify-between mb-2">
                <span>Tạm tính</span>
                <span>{total.toLocaleString()}₫</span>
              </div>
              <div className="flex justify-between mb-4">
                <span>Phí vận chuyển</span>
                <span>Miễn phí</span>
              </div>
              <div className="border-t pt-4">
                <div className="flex justify-between font-bold">
                  <span>Tổng cộng</span>
                  <span className="text-red-600">
                    {total.toLocaleString()}₫
                  </span>
                </div>
              </div>
              <button
                onClick={() => navigate("/checkout")}
                className="w-full bg-blue-600 text-white py-3 rounded-lg mt-6 hover:bg-blue-700"
              >
                Tiến hành thanh toán
              </button>
              <Link
                to="/"
                className="block text-center mt-4 text-blue-600 hover:text-blue-700"
              >
                Tiếp tục mua sắm
              </Link>
            </div>
          </div>
        </div>
      ) : (
        <div className="text-center py-12">
          <div className="text-gray-500 mb-4">Giỏ hàng trống</div>
          <Link
            to="/"
            className="inline-block bg-blue-600 text-white px-8 py-3 rounded-lg hover:bg-blue-700"
          >
            Tiếp tục mua sắm
          </Link>
        </div>
      )}
    </div>
  );
};

export default Cart;
