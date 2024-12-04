// src/pages/admin/Dashboard.tsx
const stats = [
    { label: 'Tổng đơn hàng', value: '156' },
    { label: 'Doanh thu', value: '45.6M' },
    { label: 'Sản phẩm', value: '1,203' },
    { label: 'Khách hàng', value: '892' },
  ]
  
  export const Dashboard = () => {
    return (
      <div>
        <h1 className="text-2xl font-bold mb-8">Dashboard</h1>
        
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
          {stats.map((stat, index) => (
            <div key={index} className="bg-white p-6 rounded-xl shadow-sm">
              <div className="text-sm text-gray-600">{stat.label}</div>
              <div className="text-2xl font-bold mt-2">{stat.value}</div>
            </div>
          ))}
        </div>
      </div>
    )
  }