

const Orders = () => {
  // Data mẫu đơn hàng
  const orders = [
    {
      id: '#123456',
      date: '2024-11-28',
      total: 174760,
      status: 'processing',
      items: [
        {
          title: 'Thầy cô giáo hạnh phúc sẽ thay đổi thế giới 2',
          quantity: 1,
          price: 67320
        },
        {
          title: 'Tay thầy trong tay con',
          quantity: 2,
          price: 53720
        }
      ]
    },
    // Thêm đơn hàng mẫu khác
  ]

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'processing':
        return 'bg-yellow-100 text-yellow-800'
      case 'shipped':
        return 'bg-blue-100 text-blue-800'
      case 'delivered':
        return 'bg-green-100 text-green-800'
      default:
        return 'bg-gray-100 text-gray-800'
    }
  }

  const getStatusText = (status: string) => {
    switch (status) {
      case 'processing':
        return 'Đang xử lý'
      case 'shipped':
        return 'Đang giao'
      case 'delivered':
        return 'Đã giao'
      default:
        return status
    }
  }

  return (
    <div className="container mx-auto px-4 py-8">
      <h1 className="text-2xl font-bold mb-8">Đơn hàng của tôi</h1>

      <div className="space-y-6">
        {orders.map((order) => (
          <div key={order.id} className="bg-white rounded-xl shadow-sm p-6">
            <div className="flex items-center justify-between mb-4">
              <div>
                <div className="text-sm text-gray-500">Mã đơn hàng</div>
                <div className="font-bold">{order.id}</div>
              </div>
              <div>
                <div className="text-sm text-gray-500">Ngày đặt</div>
                <div>{order.date}</div>
              </div>
              <div>
                <div className="text-sm text-gray-500">Tổng tiền</div>
                <div className="font-bold text-red-600">
                  {order.total.toLocaleString()}₫
                </div>
              </div>
              <div>
                <span className={`px-3 py-1 rounded-full text-sm ${getStatusColor(order.status)}`}>
                  {getStatusText(order.status)}
                </span>
              </div>
            </div>

            <div className="border-t pt-4">
              {order.items.map((item, index) => (
                <div key={index} className="flex justify-between py-2">
                  <div className="flex-1">
                    <div className="font-medium">{item.title}</div>
                    <div className="text-sm text-gray-500">
                      SL: {item.quantity} x {item.price.toLocaleString()}₫
                    </div>
                  </div>
                  <div className="font-medium">
                    {(item.quantity * item.price).toLocaleString()}₫
                  </div>
                </div>
              ))}
            </div>

            <div className="mt-4 flex justify-end gap-4">
              <button className="btn btn-secondary">
                Xem chi tiết
              </button>
              <button className="btn btn-primary">
                Mua lại
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  )
}

export default Orders