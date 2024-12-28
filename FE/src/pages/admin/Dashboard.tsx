import { useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { useDispatch, useSelector } from 'react-redux'
import { AppDispatch, RootState } from '@/store'
import { fetchDashboardStats } from '@/store/adminSlice'

export const Dashboard = () => {

  const navigate = useNavigate()
  const dispatch = useDispatch<AppDispatch>()
  
  const { user } = useSelector((state: RootState) => state.auth)
  const { dashboardStats, loading, error } = useSelector((state: RootState) => state.admin)

  useEffect(() => {
    if (user?.role !== 'Admin') {
      navigate('/')
      return
    }
    
    dispatch(fetchDashboardStats())
  }, [dispatch, navigate, user])

  if (loading) {
    return (
      <div className="flex justify-center items-center h-full">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>
    )
  }

  if (error) {
    return (
      <div className="text-red-600 text-center p-4">
        {error}
      </div>
    )
  }

  const stats = [
    { label: 'Tổng đơn hàng', value: dashboardStats?.totalOrders || 0 },
    { label: 'Doanh thu', value: dashboardStats ? `${(dashboardStats.totalRevenue / 1000000).toFixed(1)}M` : '0' },
    { label: 'Sản phẩm', value: dashboardStats?.totalProducts || 0 },
    { label: 'Khách hàng', value: dashboardStats?.totalCustomers || 0 },
  ]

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

