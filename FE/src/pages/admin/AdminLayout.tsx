import { useEffect } from 'react'
import { Outlet, useNavigate } from 'react-router-dom'
import { useSelector } from 'react-redux'
import { RootState } from '@/store'
import { Sidebar } from '../../components/admin/Sidebar'


export const AdminLayout = () => {
  const navigate = useNavigate()
  const { user } = useSelector((state: RootState) => state.auth)

  useEffect(() => {
    if (!user || user.role !== 'Admin') {
      navigate('/')
    }
  }, [user, navigate])

  // Don't render anything until we verify admin status
  if (!user || user.role !== 'Admin') {
    return null
  }

  return (
    <div className="flex min-h-screen bg-gray-50">
      <Sidebar />
      <main className="flex-1 p-8">
        <Outlet />
      </main>
    </div>

  )
}
