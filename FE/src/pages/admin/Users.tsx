import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useDispatch, useSelector } from 'react-redux'
import { AppDispatch, RootState } from '@/store'
import { fetchUsers, toggleUserLock } from '@/store/adminSlice'
import { User } from '@/types/api'
import { toast } from 'react-toastify'
import { Dialog } from '@headlessui/react'
import { Alert } from '@/components/ui/alert'
import { Pagination } from '@/components/ui/pagination'
import { LockIcon, UnlockIcon, KeyIcon, UserIcon, SearchIcon } from 'lucide-react'

export const Users = () => {
  const navigate = useNavigate()
  const dispatch = useDispatch<AppDispatch>()
  const { user: currentUser } = useSelector((state: RootState) => state.auth)
  const { users, loading, error, pagination } = useSelector((state: RootState) => state.admin)
  
  const [selectedUser, setSelectedUser] = useState<User | null>(null)
  const [isPasswordModalOpen, setIsPasswordModalOpen] = useState(false)
  const [newPassword, setNewPassword] = useState('')
  const [processingUserId, setProcessingUserId] = useState<string | null>(null)
  const [pageSize, setPageSize] = useState(10)
  const [searchTerm, setSearchTerm] = useState('')

  useEffect(() => {
    if (currentUser?.role !== 'Admin') {
      navigate('/')
      return
    }

    dispatch(fetchUsers({ page: 1, pageSize }))
  }, [dispatch, navigate, currentUser, pageSize])

  const handleToggleBlock = async (user: User) => {
    if (processingUserId) return // Prevent multiple simultaneous operations
    
    if (user.id === currentUser?.id) {
      toast.error('Không thể khóa tài khoản của chính mình')
      return
    }
    
    if (window.confirm(`Bạn có chắc chắn muốn ${user.isLocked ? 'mở khóa' : 'khóa'} người dùng này?`)) {
      try {
        setProcessingUserId(user.id)
        await dispatch(toggleUserLock({ 
          userId: user.id, 
          isLocked: user.isLocked || false 
        })).unwrap()
        toast.success(`${user.isLocked ? 'Mở khóa' : 'Khóa'} người dùng thành công`)
      } catch (error) {
        toast.error('Có lỗi xảy ra')
      } finally {
        setProcessingUserId(null)
      }
    }
  }

  const handleSearch = (e: React.ChangeEvent<HTMLInputElement>) => {
    setSearchTerm(e.target.value)
  }

  const filteredUsers = users.filter(user => {
    const searchLower = searchTerm.toLowerCase()
    return (
      user.name.toLowerCase().includes(searchLower) ||
      user.username.toLowerCase().includes(searchLower) ||
      user.email.toLowerCase().includes(searchLower)
    )
  })

  const handlePageChange = (page: number) => {
    dispatch(fetchUsers({ page, pageSize }))
  }

  if (loading && users.length === 0) {
    return (
      <div className="flex justify-center items-center min-h-[300px]">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
      </div>
    )
  }

  if (error) {
    return (
      <div className="p-4">
        <Alert variant="destructive">{error}</Alert>
      </div>
    )
  }

  return (
    <div className="space-y-6">
      <div className="sm:flex sm:items-center sm:justify-between">
        <h1 className="text-2xl font-bold text-gray-900">Quản lý người dùng</h1>
        <div className="mt-4 sm:mt-0 sm:flex sm:items-center sm:space-x-4">
          {/* Search */}
          <div className="relative flex-1 min-w-0">
            <div className="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
              <SearchIcon className="h-5 w-5 text-gray-400" />
            </div>
            <input
              type="search"
              placeholder="Tìm kiếm..."
              className="block w-full pl-10 pr-3 py-2 border border-gray-300 rounded-md leading-5 bg-white placeholder-gray-500 focus:outline-none focus:placeholder-gray-400 focus:ring-1 focus:ring-blue-500 focus:border-blue-500 sm:text-sm"
              value={searchTerm}
              onChange={handleSearch}
            />
          </div>

          {/* Items per page */}
          <select
            className="mt-4 sm:mt-0 block w-full sm:w-auto pl-3 pr-10 py-2 text-base border-gray-300 focus:outline-none focus:ring-blue-500 focus:border-blue-500 sm:text-sm rounded-md"
            value={pageSize}
            onChange={(e) => setPageSize(Number(e.target.value))}
          >
            <option value={5}>5 / trang</option>
            <option value={10}>10 / trang</option>
            <option value={20}>20 / trang</option>
            <option value={50}>50 / trang</option>
          </select>
        </div>
      </div>

      {/* Main content */}
      <div className="bg-white shadow rounded-lg">
        {/* Table */}
        <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-gray-200">
            <thead className="bg-gray-50">
              <tr>
                <th scope="col" className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Người dùng
                </th>
                <th scope="col" className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Email
                </th>
                <th scope="col" className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Vai trò
                </th>
                <th scope="col" className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Trạng thái
                </th>
                <th scope="col" className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase tracking-wider">
                  Thao tác
                </th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {filteredUsers.map((user) => (
                <tr key={user.id} className={loading ? 'opacity-50' : ''}>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <div className="flex items-center">
                      <div className="flex-shrink-0 h-10 w-10">
                        {user.avatar ? (
                          <img className="h-10 w-10 rounded-full object-cover" src={user.avatar} alt="" />
                        ) : (
                          <div className="h-10 w-10 rounded-full bg-gray-200 flex items-center justify-center">
                            <UserIcon className="h-6 w-6 text-gray-400" />
                          </div>
                        )}
                      </div>
                      <div className="ml-4">
                        <div className="text-sm font-medium text-gray-900">{user.name}</div>
                        <div className="text-sm text-gray-500">{user.username}</div>
                      </div>
                    </div>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <div className="text-sm text-gray-900">{user.email}</div>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <span className={`px-2 py-1 inline-flex text-xs leading-5 font-semibold rounded-full 
                      ${user.role === 'Admin' ? 'bg-purple-100 text-purple-800' : 'bg-blue-100 text-blue-800'}`}>
                      {user.role}
                    </span>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap">
                    <span className={`px-2 py-1 inline-flex text-xs leading-5 font-semibold rounded-full 
                      ${!user.isLocked ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>
                      {!user.isLocked ? 'Hoạt động' : 'Đã khóa'}
                    </span>
                  </td>
                  <td className="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                    {user.role !== 'Admin' && user.id !== currentUser?.id && (
                      <div className="flex justify-end space-x-2">
                        <button
                          type="button"
                          className={`inline-flex items-center px-3 py-2 border border-transparent text-sm leading-4 
                            font-medium rounded-md shadow-sm ${!user.isLocked
                              ? 'text-white bg-red-600 hover:bg-red-700'
                              : 'text-white bg-green-600 hover:bg-green-700'
                            } disabled:opacity-50 disabled:cursor-not-allowed transition-colors`}
                          onClick={() => handleToggleBlock(user)}
                          disabled={loading || processingUserId === user.id}
                        >
                          {processingUserId === user.id ? (
                            <>
                              <svg className="animate-spin -ml-1 mr-2 h-4 w-4 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                                <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
                                <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                              </svg>
                              Đang xử lý...
                            </>
                          ) : (
                            <>
                              {user.isLocked ? (
                                <><UnlockIcon className="h-4 w-4 mr-1.5" /> Mở khóa</>
                              ) : (
                                <><LockIcon className="h-4 w-4 mr-1.5" /> Khóa</>
                              )}
                            </>
                          )}
                        </button>
                        <button
                          type="button"
                          className="inline-flex items-center px-3 py-2 border border-gray-300 shadow-sm text-sm
                            leading-4 font-medium rounded-md text-gray-700 bg-white hover:bg-gray-50 
                            focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 transition-colors"
                          onClick={() => {
                            setSelectedUser(user)
                            setIsPasswordModalOpen(true)
                          }}
                          disabled={loading}
                        >
                          <KeyIcon className="h-4 w-4 mr-1.5" />
                          Đổi mật khẩu
                        </button>
                      </div>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {/* Pagination */}
        {pagination.totalPages > 1 && (
          <div className="bg-white px-4 py-3 flex items-center justify-between border-t border-gray-200 sm:px-6">
            <div className="flex-1 flex justify-between items-center">
              <div>
                <p className="text-sm text-gray-700">
                  Hiển thị <span className="font-medium">{(pagination.currentPage - 1) * pageSize + 1}</span> đến{' '}
                  <span className="font-medium">
                    {Math.min(pagination.currentPage * pageSize, pagination.totalItems)}
                  </span>{' '}
                  trong tổng số <span className="font-medium">{pagination.totalItems}</span> người dùng
                </p>
              </div>
              <Pagination
                currentPage={pagination.currentPage}
                pageSize={pageSize}
                total={pagination.totalItems}
                onChange={handlePageChange}
              />
            </div>
          </div>
        )}

        {/* Empty state */}
        {filteredUsers.length === 0 && !loading && (
          <div className="text-center py-12">
            <UserIcon className="mx-auto h-12 w-12 text-gray-400" />
            <h3 className="mt-2 text-sm font-medium text-gray-900">
              {searchTerm ? 'Không tìm thấy kết quả' : 'Chưa có người dùng'}
            </h3>
            <p className="mt-1 text-sm text-gray-500">
              {searchTerm
                ? `Không tìm thấy người dùng nào khớp với từ khóa "${searchTerm}"`
                : 'Chưa có người dùng nào được đăng ký trong hệ thống.'}
            </p>
          </div>
        )}
      </div>

      {/* Change Password Modal */}
      <Dialog
        open={isPasswordModalOpen}
        onClose={() => {
          setIsPasswordModalOpen(false)
          setNewPassword('')
          setSelectedUser(null)
        }}
        className="relative z-50"
      >
        <div className="fixed inset-0 bg-black/30" aria-hidden="true" />
        <div className="fixed inset-0 flex items-center justify-center p-4">
          <Dialog.Panel className="w-full max-w-md transform overflow-hidden rounded-2xl bg-white p-6 text-left align-middle shadow-xl transition-all">
            <Dialog.Title className="text-lg font-medium leading-6 text-gray-900 mb-4">
              Đổi mật khẩu người dùng
            </Dialog.Title>

            <div className="mt-2">
              <div className="text-sm text-gray-600 mb-4">
                Đổi mật khẩu cho tài khoản: <strong>{selectedUser?.username}</strong>
              </div>

              <div className="space-y-4">
                <div>
                  <label htmlFor="newPassword" className="block text-sm font-medium text-gray-700">
                    Mật khẩu mới
                  </label>
                  <input
                    type="password"
                    id="newPassword"
                    className="mt-1 input-field"
                    value={newPassword}
                    onChange={(e) => setNewPassword(e.target.value)}
                    placeholder="Nhập mật khẩu mới"
                  />
                  <p className="mt-1 text-sm text-gray-500">
                    Mật khẩu phải có ít nhất 6 ký tự, bao gồm chữ hoa và số
                  </p>
                </div>
              </div>
            </div>

            <div className="mt-6 flex justify-end gap-3">
              <button
                type="button"
                className="inline-flex justify-center rounded-md border border-gray-300 bg-white px-4 py-2 text-sm font-medium text-gray-700 hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
                onClick={() => {
                  setIsPasswordModalOpen(false)
                  setNewPassword('')
                  setSelectedUser(null)
                }}
              >
                Hủy
              </button>
              <button
                type="button"
                className="inline-flex justify-center rounded-md border border-transparent bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2"
                onClick={() => {
                  // TODO: Implement change password functionality
                  if (newPassword.length < 6) {
                    toast.error('Mật khẩu phải có ít nhất 6 ký tự')
                    return
                  }
                  if (!/(?=.*[A-Z])(?=.*\d)/.test(newPassword)) {
                    toast.error('Mật khẩu phải chứa ít nhất một chữ hoa và một số')
                    return
                  }
                  
                  toast.info('Chức năng đang được phát triển')
                  setIsPasswordModalOpen(false)
                  setNewPassword('')
                  setSelectedUser(null)
                }}
              >
                Xác nhận
              </button>
            </div>
          </Dialog.Panel>
        </div>
      </Dialog>
    </div>
  )
}

export default Users