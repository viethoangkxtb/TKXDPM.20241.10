// src/pages/Cart.tsx
import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useDispatch, useSelector } from "react-redux";
import { AppDispatch, RootState } from "@/store";
import { fetchCart, updateCartItem, removeFromCart } from "@/store/cartSlice";
import { Trash2, ShoppingBag, ChevronLeft } from "lucide-react";
import { toast } from "react-toastify";
import { useSession } from "@/hooks/useSession";
const Cart = () => {
  const navigate = useNavigate();
  const dispatch = useDispatch<AppDispatch>();
  const { items, total, loading, error } = useSelector(
    (state: RootState) => state.cart
  );
  const [updatingId, setUpdatingId] = useState<string | null>(null);

  // Ensure session is initialized
  useSession();

  useEffect(() => {
    dispatch(fetchCart());
  }, [dispatch]);

  const handleUpdateQuantity = async (mediaId: string, newQuantity: number) => {
    if (newQuantity < 1) return;
    try {
      setUpdatingId(mediaId);
      await dispatch(
        updateCartItem({ mediaId, quantity: newQuantity })
      ).unwrap();
    } catch (error) {
      toast.error("Không thể cập nhật số lượng");
    } finally {
      setUpdatingId(null);
    }
  };

  const handleRemoveItem = async (mediaId: string) => {
    if (window.confirm("Bạn có chắc chắn muốn xóa sản phẩm này?")) {
      try {
        setUpdatingId(mediaId);
        await dispatch(removeFromCart(mediaId)).unwrap();
        toast.success("Đã xóa sản phẩm");
      } catch (error) {
        toast.error("Không thể xóa sản phẩm");
      } finally {
        setUpdatingId(null);
      }
    }
  };

  if (loading && items.length === 0) {
    return (
      <div className="container mx-auto px-4 py-8">
        <div className="flex justify-center">
          <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="container mx-auto px-4 py-8">
        <div className="text-center">
          <div className="text-red-600 mb-4">{error}</div>
          <Link to="/" className="text-blue-600 hover:underline">
            <ChevronLeft className="w-4 h-4 inline mr-1" />
            Quay lại trang chủ
          </Link>
        </div>
      </div>
    );
  }

  if (items.length === 0) {
    return (
      <div className="container mx-auto px-4 py-8">
        <div className="max-w-2xl mx-auto text-center bg-white rounded-lg shadow-sm p-8">
          <ShoppingBag className="w-16 h-16 mx-auto text-gray-400 mb-4" />
          <h2 className="text-xl font-semibold mb-2">Giỏ hàng trống</h2>
          <p className="text-gray-500 mb-6">
            Hãy thêm sản phẩm vào giỏ hàng của bạn
          </p>
          <Link
            to="/"
            className="inline-flex items-center bg-blue-600 text-white px-6 py-3 rounded-lg hover:bg-blue-700"
          >
            Tiếp tục mua sắm
          </Link>
        </div>
      </div>
    );
  }

  return (
    <div className="container mx-auto px-4 py-8">
      <div className="max-w-6xl mx-auto">
        <h1 className="text-2xl font-bold mb-8">
          Giỏ hàng ({items.length} sản phẩm)
        </h1>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Cart Items */}
          <div className="lg:col-span-2">
            <div className="bg-white rounded-lg shadow-sm overflow-hidden">
              <div className="overflow-x-auto">
                <table className="w-full">
                  <thead className="bg-gray-50 text-gray-600 text-sm">
                    <tr>
                      <th className="text-left py-4 px-6">Sản phẩm</th>
                      <th className="text-center py-4 px-4">Số lượng</th>
                      <th className="text-right py-4 px-6">Thành tiền</th>
                      <th className="w-16"></th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-100">
                    {items.map((item) => (
                      <tr
                        key={item.mediaId}
                        className={
                          updatingId === item.mediaId ? "opacity-50" : ""
                        }
                      >
                        <td className="py-4 px-6">
                          <Link
                            to={`/product/${item.mediaId}`}
                            className="hover:text-blue-600"
                          >
                            <h3 className="font-medium">{item.mediaName}</h3>
                            <p className="text-sm text-gray-500 mt-1">
                              {item.price.toLocaleString()}₫
                            </p>
                          </Link>
                        </td>
                        <td className="py-4 px-4">
                          <div className="flex justify-center">
                            <div className="flex items-center border rounded">
                              <button
                                className="px-3 py-1 hover:bg-gray-100"
                                onClick={() =>
                                  handleUpdateQuantity(
                                    item.mediaId,
                                    item.quantity - 1
                                  )
                                }
                                disabled={updatingId === item.mediaId}
                              >
                                -
                              </button>
                              <input
                                type="number"
                                min="1"
                                value={item.quantity}
                                onChange={(e) =>
                                  handleUpdateQuantity(
                                    item.mediaId,
                                    Number(e.target.value)
                                  )
                                }
                                className="w-14 text-center py-1"
                                disabled={updatingId === item.mediaId}
                              />
                              <button
                                className="px-3 py-1 hover:bg-gray-100"
                                onClick={() =>
                                  handleUpdateQuantity(
                                    item.mediaId,
                                    item.quantity + 1
                                  )
                                }
                                disabled={updatingId === item.mediaId}
                              >
                                +
                              </button>
                            </div>
                          </div>
                        </td>
                        <td className="py-4 px-6 text-right font-medium">
                          {(item.price * item.quantity).toLocaleString()}₫
                        </td>
                        <td className="py-4 px-4 text-center">
                          <button
                            onClick={() => handleRemoveItem(item.mediaId)}
                            className="text-red-600 hover:text-red-700 p-1"
                            disabled={updatingId === item.mediaId}
                          >
                            <Trash2 className="w-5 h-5" />
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          {/* Summary */}
          <div className="lg:col-span-1">
            <div className="bg-white rounded-lg shadow-sm p-6 sticky top-4">
              <h3 className="text-lg font-bold mb-4">Tổng tiền giỏ hàng</h3>

              <div className="space-y-3 mb-6">
                <div className="flex justify-between text-gray-600">
                  <span>Tạm tính</span>
                  <span>{total.toLocaleString()}₫</span>
                </div>
                <div className="flex justify-between text-gray-600">
                  <span>Phí vận chuyển</span>
                  <span>{total >= 249000 ? "Miễn phí" : "30.000₫"}</span>
                </div>
              </div>

              <div className="border-t pt-4 mb-6">
                <div className="flex justify-between items-end">
                  <div>
                    <span className="text-gray-600">Tổng cộng</span>
                    <p className="text-xs text-gray-500">(Đã bao gồm VAT)</p>
                  </div>
                  <span className="text-2xl font-bold text-red-600">
                    {(total >= 249000 ? total : total + 30000).toLocaleString()}
                    ₫
                  </span>
                </div>
              </div>

              <button
                onClick={() => navigate("/checkout")}
                className="w-full bg-blue-600 text-white py-3 rounded-lg hover:bg-blue-700 mb-4"
              >
                Tiến hành thanh toán
              </button>

              <Link
                to="/"
                className="block text-center text-blue-600 hover:text-blue-700"
              >
                Tiếp tục mua sắm
              </Link>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Cart;
