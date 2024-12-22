import { Fragment } from 'react';
import { Dialog, Transition } from '@headlessui/react';
import { paymentService } from '@/services/payment';
import { toast } from 'react-toastify';
import { CreditCard } from 'lucide-react';

interface PaymentMethodModalProps {
  isOpen: boolean;
  onClose: () => void;
  orderId: string;
}

const PaymentMethodCard = ({ 
  title, 
  description, 
  value,
  orderId,
  onClose 
}: {
  title: string;
  description: string;
  value: string;
  orderId: string;
  onClose: () => void;
}) => {
  const handlePayment = async () => {
    try {
      const response = await paymentService.createPaymentUrl(orderId, value);
      const paymentUrl = response.data?.data;
      if (paymentUrl) {
        window.location.href = paymentUrl;
      }
    } catch (error) {
      console.error('Payment error:', error);
      toast.error('Có lỗi xảy ra khi tạo liên kết thanh toán');
    }
    onClose();
  };

  return (
    <button
      onClick={handlePayment}
      className="w-full flex items-center gap-4 p-4 border rounded-lg hover:bg-gray-50 transition-colors text-left"
    >
      <div className="flex-shrink-0 w-12 h-12 rounded-full bg-blue-100 flex items-center justify-center">
        <CreditCard className="w-6 h-6 text-blue-600" />
      </div>
      <div>
        <div className="font-medium">{title}</div>
        <div className="text-sm text-gray-500">{description}</div>
      </div>
    </button>
  );
};

export const PaymentMethodModal = ({ isOpen, onClose, orderId }: PaymentMethodModalProps) => {
  return (
    <Transition show={isOpen} as={Fragment}>
      <Dialog onClose={onClose} className="relative z-50">
        <Transition.Child
          as={Fragment}
          enter="ease-out duration-300"
          enterFrom="opacity-0"
          enterTo="opacity-100"
          leave="ease-in duration-200"
          leaveFrom="opacity-100"
          leaveTo="opacity-0"
        >
          <div className="fixed inset-0 bg-black/30" />
        </Transition.Child>

        <div className="fixed inset-0 flex items-center justify-center p-4">
          <Transition.Child
            as={Fragment}
            enter="ease-out duration-300"
            enterFrom="opacity-0 scale-95"
            enterTo="opacity-100 scale-100"
            leave="ease-in duration-200"
            leaveFrom="opacity-100 scale-100"
            leaveTo="opacity-0 scale-95"
          >
            <Dialog.Panel className="w-full max-w-md transform overflow-hidden rounded-2xl bg-white p-6 text-left align-middle shadow-xl transition-all">
              <Dialog.Title className="text-lg font-bold mb-4">
                Chọn phương thức thanh toán
              </Dialog.Title>

              <div className="space-y-3">
                <PaymentMethodCard
                  title="VNPay"
                  description="Thanh toán qua cổng VNPay"
                  value="vnpay"
                  orderId={orderId}
                  onClose={onClose}
                />

                <PaymentMethodCard
                  title="MoMo"
                  description="Thanh toán qua ví MoMo"
                  value="momo"
                  orderId={orderId}
                  onClose={onClose}
                />

                <PaymentMethodCard
                  title="PayPal"
                  description="Thanh toán qua PayPal"
                  value="paypal"
                  orderId={orderId}
                  onClose={onClose}
                />
              </div>

              <div className="mt-6 flex justify-end">
                <button
                  type="button"
                  className="px-4 py-2 bg-gray-100 text-gray-700 rounded-lg hover:bg-gray-200"
                  onClick={onClose}
                >
                  Hủy
                </button>
              </div>
            </Dialog.Panel>
          </Transition.Child>
        </div>
      </Dialog>
    </Transition>
  );
};