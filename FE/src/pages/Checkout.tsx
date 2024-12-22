// src/pages/Checkout.tsx
import { useState, useEffect, useCallback } from "react";
import { useNavigate } from "react-router-dom";
import { useDispatch, useSelector } from "react-redux";
import { AppDispatch, RootState } from "@/store";
import { placeOrder } from "@/store/cartSlice";
import { Alert } from "@/components/ui/alert";
import { toast } from "react-toastify";
import { useSession } from "@/hooks/useSession";
import { cartService } from "@/services/cart";
import { paymentService } from "@/services/payment";

interface CheckoutForm {
  fullName: string;
  email: string;
  phone: string;
  address: string;
  district: string;
  city: string;
  note: string;
  paymentMethod: "cod" | "banking";
}

interface ValidationErrors {
  PhoneNumber?: string[];
  Username?: string[];
  Village?: string[];
  Province?: string[];
  District?: string[];
}

const Checkout = () => {
  const navigate = useNavigate();
  const dispatch = useDispatch<AppDispatch>();

  const {
    items,
    total,
    loading: cartLoading,
  } = useSelector((state: RootState) => state.cart);
  const { user } = useSelector((state: RootState) => state.auth);

  // State management
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [shippingFee, setShippingFee] = useState(0);
  const [validationErrors, setValidationErrors] = useState<ValidationErrors>(
    {}
  );
  const [calculating, setCalculating] = useState(false);
  const [isRushShipping, setIsRushShipping] = useState(false);
  const [createdOrderId, setCreatedOrderId] = useState<string | null>(null);
  const [showPaymentButton, setShowPaymentButton] = useState(false);
  const [isCanRushShipping, setIsCanRushShipping] = useState(false);
  const [formData, setFormData] = useState<CheckoutForm>({
    fullName: user?.name || "",
    email: user?.email || "",
    phone: "",
    address: "",
    district: "",
    city: "",
    note: "",
    paymentMethod: "cod",
  });

  // Initialize session
  useSession();

  // Redirect if cart is empty
  useEffect(() => {
    if (!cartLoading && items.length === 0) {
      navigate("/cart");
    }
  }, [items, cartLoading, navigate]);

  // Calculate shipping fee
  const calculateShippingFee = useCallback(async () => {
    if (
      !formData.fullName ||
      !formData.phone ||
      !formData.address ||
      !formData.district ||
      !formData.city
    ) {
      return;
    }

    setCalculating(true);
    try {
      const request = {
        village: formData.address,
        province: formData.city,
        district: formData.district,
        name: formData.fullName,
        phoneNumber: formData.phone,
        isRushShipping,
        items: items.map((item) => ({
          mediaId: item.mediaId,
          quantity: item.quantity,
        })),
      };

      const response = await cartService.calculateShippingFee(request);

      if (response?.data?.succeeded && response?.data?.data) {
        const shippingData = response.data.data;
        setShippingFee(shippingData.shippingFee);
        setIsCanRushShipping(shippingData.canRushShip);
        setValidationErrors({});
      } else {
        toast.error("Không thể tính phí vận chuyển");
      }
    } catch (error: any) {
      if (error.response?.data?.errors) {
        setValidationErrors(error.response.data.errors);
      } else {
        toast.error("Không thể tính phí vận chuyển. Vui lòng thử lại sau.");
      }
    } finally {
      setCalculating(false);
    }
  }, [formData, items, isRushShipping]);

  // Effect to trigger shipping calculation with debounce
  useEffect(() => {
    const timer = setTimeout(() => {
      calculateShippingFee();
    }, 500);

    return () => clearTimeout(timer);
  }, [calculateShippingFee]);

  // Handle input changes
  const handleInputChange = (
    e: React.ChangeEvent<
      HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement
    >
  ) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  // Handle rush shipping toggle
  const handleRushShippingChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    if (
      !formData.address ||
      !formData.district ||
      !formData.city ||
      !formData.phone ||
      !formData.fullName ||
      formData.fullName === "" ||
      formData.city === "" ||
      formData.district === "" ||
      formData.address === "" ||
      formData.phone === ""
    ) {
      toast.error(
        "Vui lòng điền thông tin giao hàng trước khi chọn giao hàng nhanh"
      );
      return;
    }
    if (!isCanRushShipping) {
      setIsRushShipping(false);
      toast.error("Giao hàng nhanh không khả dụng cho đơn hàng này");
      return;
    }
    setIsRushShipping(e.target.checked);
  };

  // Handle payment after order creation
  // Handle payment after order creation
  const handlePayment = async () => {
    if (!createdOrderId) return;

    try {
      const response = await paymentService.createPaymentUrl(createdOrderId);
      const paymentUrl = response.data?.data;

      if (paymentUrl) {
        window.location.href = paymentUrl;
      } else {
        throw new Error("Invalid payment URL");
      }
    } catch (error) {
      console.error("Payment error:", error);
      toast.error("Có lỗi xảy ra khi tạo liên kết thanh toán");
    }
  };
  // Handle form submission
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);

    // Validate required fields
    if (
      !formData.phone ||
      !formData.address ||
      !formData.district ||
      !formData.city ||
      formData.fullName === "" ||
      formData.city === "" ||
      formData.district === "" ||
      formData.address === "" ||
      formData.phone === ""
    ) {
      setError("Vui lòng điền đầy đủ thông tin giao hàng");
      return;
    }

    // Check validation errors
    if (Object.keys(validationErrors).length > 0) {
      setError("Vui lòng kiểm tra lại thông tin giao hàng");
      return;
    }

    try {
      setLoading(true);

      // Prepare order data according to API structure
      const orderData = {
        deliveryInfo: {
          village: formData.address,
          district: formData.district,
          province: formData.city,
          phoneNumber: formData.phone,
          username: formData.fullName,
          note: formData.note,
          paymentMethod: formData.paymentMethod,
        },
        items: items.map((item) => ({
          mediaId: item.mediaId,
          quantity: item.quantity,
        })),
      };

      // Place order using Redux action
      const resultAction = await dispatch(
        placeOrder({
          orderData,
          isRushDelivery: isRushShipping,
        })
      ).unwrap();

      // Handle different payment methods
      if (formData.paymentMethod === "cod") {
        navigate("/orders");
      } else if (resultAction?.id) {
        // For online payment, proceed directly to payment
        try {
          const response = await paymentService.createPaymentUrl(
            resultAction.id
          );
          const paymentUrl = response.data?.data;
          if (paymentUrl) {
            window.location.href = paymentUrl;
          } else {
            throw new Error("Invalid payment URL");
          }
        } catch (error) {
          console.error("Payment error:", error);
          toast.error("Có lỗi xảy ra khi tạo liên kết thanh toán");
          setCreatedOrderId(resultAction.id);
          setShowPaymentButton(true);
        }
      }
    } catch (err: any) {
      // Check specific error message for rush shipping
      if (
        err.message === "Rush shipping is not available for the selected items"
      ) {
        setError("Xin lỗi, đơn hàng của bạn không hỗ trợ giao hàng nhanh");
        toast.error("Đơn hàng không hỗ trợ giao hàng nhanh");
        // Reset rush shipping option
        setIsRushShipping(false);
      } else {
        const errorMessage = err.message || "Có lỗi xảy ra khi đặt hàng";
        setError(errorMessage);
        toast.error(errorMessage);
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container mx-auto px-4 py-8">
      <div className="max-w-6xl mx-auto">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Form Section */}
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
                  {/* Full Name */}
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Họ và tên *
                    </label>
                    <input
                      type="text"
                      name="fullName"
                      required
                      className={`w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500 
                        ${validationErrors.Username ? "border-red-500" : ""}`}
                      value={formData.fullName}
                      onChange={handleInputChange}
                    />
                    {validationErrors.Username?.map((error, index) => (
                      <p key={index} className="mt-1 text-sm text-red-600">
                        {error}
                      </p>
                    ))}
                  </div>

                  {/* Email */}
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Email *
                    </label>
                    <input
                      type="email"
                      name="email"
                      required
                      className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                      value={formData.email}
                      onChange={handleInputChange}
                    />
                  </div>

                  {/* Phone */}
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Số điện thoại *
                    </label>
                    <input
                      type="tel"
                      name="phone"
                      required
                      className={`w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500
                        ${
                          validationErrors.PhoneNumber ? "border-red-500" : ""
                        }`}
                      value={formData.phone}
                      onChange={handleInputChange}
                    />
                    {validationErrors.PhoneNumber?.map((error, index) => (
                      <p key={index} className="mt-1 text-sm text-red-600">
                        {error}
                      </p>
                    ))}
                  </div>

                  {/* Address */}
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Địa chỉ *
                    </label>
                    <input
                      type="text"
                      name="address"
                      required
                      className={`w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500
                        ${validationErrors.Village ? "border-red-500" : ""}`}
                      value={formData.address}
                      onChange={handleInputChange}
                    />
                    {validationErrors.Village?.map((error, index) => (
                      <p key={index} className="mt-1 text-sm text-red-600">
                        {error}
                      </p>
                    ))}
                  </div>

                  {/* District */}
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Quận/Huyện *
                    </label>
                    <input
                      type="text"
                      name="district"
                      required
                      className={`w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500
                        ${validationErrors.District ? "border-red-500" : ""}`}
                      value={formData.district}
                      onChange={handleInputChange}
                    />
                    {validationErrors.District?.map((error, index) => (
                      <p key={index} className="mt-1 text-sm text-red-600">
                        {error}
                      </p>
                    ))}
                  </div>

                  {/* City */}
                  <div>
                    <label className="block text-sm font-medium text-gray-700 mb-2">
                      Tỉnh/Thành phố *
                    </label>
                    <input
                      type="text"
                      name="city"
                      required
                      className={`w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500
                        ${validationErrors.Province ? "border-red-500" : ""}`}
                      value={formData.city}
                      onChange={handleInputChange}
                    />
                    {validationErrors.Province?.map((error, index) => (
                      <p key={index} className="mt-1 text-sm text-red-600">
                        {error}
                      </p>
                    ))}
                  </div>
                </div>

                {/* Shipping Options */}
                <div>
                  <label className="flex items-center space-x-3">
                    <input
                      type="checkbox"
                      checked={isRushShipping}
                      onChange={handleRushShippingChange}
                      className="w-4 h-4 text-blue-600 border-gray-300 rounded focus:ring-blue-500"
                    />
                    <span className="text-gray-700">Giao hàng nhanh</span>
                  </label>
                </div>

                {/* Note */}
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Ghi chú
                  </label>
                  <textarea
                    name="note"
                    rows={3}
                    className="w-full p-3 border rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                    value={formData.note}
                    onChange={handleInputChange}
                  />
                </div>

                {/* Payment Method */}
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
                        onChange={handleInputChange}
                        className="w-4 h-4 text-blue-600"
                      />
                      <div>
                        <div className="font-medium">
                          Thanh toán khi nhận hàng (COD)
                        </div>
                        <div className="text-sm text-gray-500">
                          Thanh toán bằng tiền mặt khi nhận hàng
                        </div>
                      </div>
                    </label>

                    <label className="flex items-center gap-3 p-4 border rounded-lg cursor-pointer hover:bg-gray-50">
                      <input
                        type="radio"
                        name="paymentMethod"
                        value="banking"
                        checked={formData.paymentMethod === "banking"}
                        onChange={handleInputChange}
                        className="w-4 h-4 text-blue-600"
                      />
                      <div>
                        <div className="font-medium">
                          Chuyển khoản ngân hàng
                        </div>
                        <div className="text-sm text-gray-500">
                          Thanh toán qua internet banking
                        </div>
                      </div>
                    </label>
                  </div>
                </div>

                {/* Submit Button */}
                {!showPaymentButton && (
                  <button
                    type="submit"
                    disabled={
                      loading ||
                      calculating ||
                      Object.keys(validationErrors).length > 0
                    }
                    className="w-full bg-blue-600 text-white p-3 rounded-lg hover:bg-blue-700 disabled:opacity-50"
                  >
                    {loading ? "Đang xử lý..." : "Đặt hàng"}
                  </button>
                )}

                {/* Payment Button */}
                {showPaymentButton && (
                  <button
                    type="button"
                    onClick={handlePayment}
                    className="w-full bg-blue-600 text-white p-3 rounded-lg hover:bg-blue-700"
                  >
                    Thanh toán ngay
                  </button>
                )}
              </form>
            </div>
          </div>

          {/* Order Summary */}
          <div className="lg:col-span-1">
            <div className="bg-white rounded-lg shadow-sm p-6 sticky top-4">
              <h3 className="text-lg font-bold mb-4">Đơn hàng của bạn</h3>

              {/* Order Items */}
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

              {/* Price Summary */}
              <div className="border-t pt-4">
                <div className="flex justify-between mb-2">
                  <span className="text-gray-600">Tạm tính</span>
                  <span>{total.toLocaleString()}₫</span>
                </div>
                <div className="flex justify-between mb-4">
                  <span className="text-gray-600">Phí vận chuyển</span>
                  {calculating ? (
                    <span className="text-sm text-gray-500">Đang tính...</span>
                  ) : (
                    <span>{shippingFee.toLocaleString()}₫</span>
                  )}
                </div>
                <div className="flex justify-between font-bold text-lg">
                  <span>Tổng cộng</span>
                  <span className="text-red-600">
                    {(total + shippingFee).toLocaleString()}₫
                  </span>
                </div>
                <p className="text-xs text-gray-500 mt-2 text-right">
                  (Đã bao gồm VAT)
                </p>
              </div>

              {/* Free Shipping Notice */}
              {total < 249000 && (
                <div className="mt-4 p-3 bg-blue-50 rounded-lg">
                  <p className="text-sm text-blue-600">
                    Mua thêm {(249000 - total).toLocaleString()}₫ để được miễn
                    phí vận chuyển
                  </p>
                </div>
              )}

              {/* Validation Status */}
              {Object.keys(validationErrors).length > 0 && (
                <div className="mt-4 p-3 bg-red-50 rounded-lg">
                  <p className="text-sm text-red-600">
                    Vui lòng điền đầy đủ và chính xác thông tin giao hàng
                  </p>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Checkout;
