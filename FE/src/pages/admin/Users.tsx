// src/pages/admin/Users.tsx
import { useState } from 'react'
import { Dialog } from '@headlessui/react'
import { DeleteConfirmModal } from '../../components/admin/DeleteConfirmModal'

export const Users = () => {
  const [isBlockModalOpen, setIsBlockModalOpen] = useState(false)
  const [selectedUser, setSelectedUser] = useState<any>(null)
  const [isPasswordModalOpen, setIsPasswordModalOpen] = useState(false)
  const [newPassword, setNewPassword] = useState('')

  // Data mẫu
  const users = [
    {
      id: 1,
      name: 'Nguyễn Văn A',
      email: 'nguyenvana@example.com',
      status: 'active',
      role: 'user',
      joinDate: '2024-01-15'
    },
    {
      id: 2,
      name: 'Trần Thị B',
      email: 'tranthib@example.com',
      status: 'blocked',
      role: 'user',
      joinDate: '2024-02-20'
    },
    // Thêm người dùng mẫu khác
  ]

  const handleToggleBlock = (user: any) => {
    setSelectedUser(user)
    setIsBlockModalOpen(true)
  }

  const handleResetPassword = (user: any) => {
    setSelectedUser(user)
    setIsPasswordModalOpen(true)
  }

  return (
    <div>
      <h1 className="text-2xl font-bold mb-8">Quản lý người dùng</h1>

      <div className="bg-white rounded-xl shadow-sm overflow-hidden">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Tên người dùng
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Email
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Trạng thái
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Ngày tham gia
              </th>
              <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase">
                Thao tác
              </th>
            </tr>
          </thead>
          <tbody className="divide-y divide-gray-200">
            {users.map((user) => (
              <tr key={user.id}>
                <td className="px-6 py-4">{user.name}</td>
                <td className="px-6 py-4">{user.email}</td>
                <td className="px-6 py-4">
                  <span
                    className={`px-2 py-1 rounded-full text-xs font-medium ${
                      user.status === 'active'
                        ? 'bg-green-100 text-green-800'
                        : 'bg-red-100 text-red-800'
                    }`}
                  >
                    {user.status === 'active' ? 'Hoạt động' : 'Đã khóa'}
                  </span>
                </td>
                <td className="px-6 py-4">{user.joinDate}</td>
                <td className="px-6 py-4 text-right space-x-2">
                  <button
                    className={`btn ${
                      user.status === 'active'
                        ? 'bg-red-600 text-white hover:bg-red-700'
                        : 'bg-green-600 text-white hover:bg-green-700'
                    }`}
                    onClick={() => handleToggleBlock(user)}
                  >
                    {user.status === 'active' ? 'Khóa' : 'Mở khóa'}
                  </button>
                  <button
                    className="btn btn-secondary"
                    onClick={() => handleResetPassword(user)}
                  >
                    Đổi mật khẩu
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Modal xác nhận khóa/mở khóa tài khoản */}
      <DeleteConfirmModal
        isOpen={isBlockModalOpen}
        onClose={() => setIsBlockModalOpen(false)}
        onConfirm={() => {
          // Xử lý khóa/mở khóa tài khoản
          console.log('Toggling user status:', selectedUser)
        }}
        title={`${
          selectedUser?.status === 'active' ? 'Khóa' : 'Mở khóa'
        } tài khoản`}
        message={`Bạn có chắc chắn muốn ${
          selectedUser?.status === 'active' ? 'khóa' : 'mở khóa'
        } tài khoản này?`}
      />

      {/* Modal đổi mật khẩu */}
      <Dialog
        open={isPasswordModalOpen}
        onClose={() => setIsPasswordModalOpen(false)}
        className="relative z-50"
      >
        <div className="fixed inset-0 bg-black/30" aria-hidden="true" />
        <div className="fixed inset-0 flex items-center justify-center p-4">
          <Dialog.Panel className="mx-auto max-w-sm rounded-2xl bg-white p-6">
            <Dialog.Title className="text-lg font-medium mb-4">
              Đổi mật khẩu người dùng
            </Dialog.Title>
            <div className="mb-4">
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Mật khẩu mới
              </label>
              <input
                type="password"
                className="input-field"
                value={newPassword}
                onChange={(e) => setNewPassword(e.target.value)}
              />
            </div>
            <div className="flex justify-end gap-3">
              <button
                className="btn btn-secondary"
                onClick={() => setIsPasswordModalOpen(false)}
              >
                Hủy
              </button>
              <button
                className="btn btn-primary"
                onClick={() => {
                  // Xử lý đổi mật khẩu
                  console.log('Changing password for:', selectedUser)
                  setIsPasswordModalOpen(false)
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