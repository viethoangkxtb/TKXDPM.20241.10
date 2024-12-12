// src/pages/Checkout.tsx
import { useState } from "react";
import { useNavigate } from "react-router-dom";

const Checkout = () => {
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    fullName: "",
    email: "",
    phone: "",
    address: "",
    district: "",
    city: "",
    note: "",
    paymentMethod: "cod",
  });

  // Data mẫu cho trang checkout
  const orderSummary = {
    items: [
      {
        title: "Thầy cô giáo hạnh phúc sẽ thay đổi thế giới 2",
        price: 67320,
        quantity: 1,
      },
      {
        title: "Tay thầy trong tay con",
        price: 53720,
        quantity: 2,
      },
    ],
    shipping: 0,
    total: 174760,
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    // Xử lý đặt hàng và chuyển đến trang kết quả
    navigate("/payment-result?status=success");
  };

  return (
    <div className="container mx-auto px-4 py-8">
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
        {/* Form thông tin */}
        <div className="lg:col-span-2">
          <h2 className="text-2xl font-bold mb-6">Thông tin đặt hàng</h2>
          <form onSubmit={handleSubmit}>
            <div className="space-y-4">
              <div>
                <label className="block mb-1">Họ và tên *</label>
                <input
                  type="text"
                  required
                  className="w-full p-2 border rounded"
                  value={formData.fullName}
                  onChange={(e) =>
                    setFormData({ ...formData, fullName: e.target.value })
                  }
                />
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="block mb-1">Email *</label>
                  <input
                    type="email"
                    required
                    className="w-full p-2 border rounded"
                    value={formData.email}
                    onChange={(e) =>
                      setFormData({ ...formData, email: e.target.value })
                    }
                  />
                </div>
                <div>
                  <label className="block mb-1">Số điện thoại *</label>
                  <input
                    type="tel"
                    required
                    className="w-full p-2 border rounded"
                    value={formData.phone}
                    onChange={(e) =>
                      setFormData({ ...formData, phone: e.target.value })
                    }
                  />
                </div>
              </div>

              <div>
                <label className="block mb-1">Địa chỉ *</label>
                <input
                  type="text"
                  required
                  className="w-full p-2 border rounded"
                  value={formData.address}
                  onChange={(e) =>
                    setFormData({ ...formData, address: e.target.value })
                  }
                />
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                  <label className="block mb-1">Quận/Huyện *</label>
                  <input
                    type="text"
                    required
                    className="w-full p-2 border rounded"
                    value={formData.district}
                    onChange={(e) =>
                      setFormData({ ...formData, district: e.target.value })
                    }
                  />
                </div>
                <div>
                  <label className="block mb-1">Tỉnh/Thành phố *</label>
                  <input
                    type="text"
                    required
                    className="w-full p-2 border rounded"
                    value={formData.city}
                    onChange={(e) =>
                      setFormData({ ...formData, city: e.target.value })
                    }
                  />
                </div>
              </div>

              <div>
                <label className="block mb-1">Ghi chú</label>
                <textarea
                  className="w-full p-2 border rounded"
                  rows={3}
                  value={formData.note}
                  onChange={(e) =>
                    setFormData({ ...formData, note: e.target.value })
                  }
                />
              </div>

              <div>
                <label className="block mb-1">Phương thức thanh toán *</label>
                <div className="space-y-2">
                  <label className="flex items-center gap-2">
                    <input
                      type="radio"
                      name="paymentMethod"
                      value="cod"
                      checked={formData.paymentMethod === "cod"}
                      onChange={(e) =>
                        setFormData({
                          ...formData,
                          paymentMethod: e.target.value,
                        })
                      }
                    />
                    Thanh toán khi nhận hàng (COD)
                  </label>
                  <label className="flex items-center gap-2">
                    <input
                      type="radio"
                      name="paymentMethod"
                      value="banking"
                      checked={formData.paymentMethod === "banking"}
                      onChange={(e) =>
                        setFormData({
                          ...formData,
                          paymentMethod: e.target.value,
                        })
                      }
                    />
                    Chuyển khoản ngân hàng
                  </label>
                </div>
              </div>
            </div>

            <button
              type="submit"
              className="w-full bg-blue-600 text-white py-3 rounded-lg mt-6 hover:bg-blue-700"
            >
              Đặt hàng
            </button>
          </form>
        </div>

        {/* Thông tin đơn hàng */}
        <div className="lg:col-span-1">
          <div className="bg-gray-50 p-6 rounded-lg">
            <h3 className="text-lg font-bold mb-4">Đơn hàng của bạn</h3>
            <div className="space-y-4">
              {orderSummary.items.map((item, index) => (
                <div key={index} className="flex justify-between">
                  <div>
                    <div className="font-medium">{item.title}</div>
                    <div className="text-sm text-gray-500">
                      SL: {item.quantity}
                    </div>
                  </div>
                  <div className="font-medium">
                    {(item.price * item.quantity).toLocaleString()}₫
                  </div>
                </div>
              ))}
            </div>
            <div className="border-t mt-4 pt-4">
              <div className="flex justify-between mb-2">
                <span>Tạm tính</span>
                <span>{orderSummary.total.toLocaleString()}₫</span>
              </div>
              <div className="flex justify-between mb-2">
                <span>Phí vận chuyển</span>
                <span>
                  {orderSummary.shipping === 0
                    ? "Miễn phí"
                    : orderSummary.shipping.toLocaleString() + "₫"}
                </span>
              </div>
              <div className="flex justify-between font-bold text-lg mt-4">
                <span>Tổng cộng</span>
                <span className="text-red-600">
                  {(
                    orderSummary.total + orderSummary.shipping
                  ).toLocaleString()}
                  ₫
                </span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Checkout;
