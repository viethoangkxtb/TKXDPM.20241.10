// src/pages/admin/Products.tsx
import { useState } from 'react'
import { ProductModal } from '../../components/admin/ProductModal'
import { DeleteConfirmModal } from '../../components/admin/DeleteConfirmModal'

export const Products = () => {
  const [isCreateModalOpen, setIsCreateModalOpen] = useState(false)
  const [isEditModalOpen, setIsEditModalOpen] = useState(false)
  const [isDeleteModalOpen, setIsDeleteModalOpen] = useState(false)
  const [selectedProduct, setSelectedProduct] = useState(null)

  // Data mẫu
  const products = [
    {
      id: 1,
      title: "Thầy cô giáo hạnh phúc sẽ thay đổi thế giới 2",
      price: 67320,
      originalPrice: 99000,
      publisher: "THÁI HÀ BOOKS",
    },
    // Thêm sản phẩm mẫu khác
  ]

  const handleEdit = (product: any) => {
    setSelectedProduct(product)
    setIsEditModalOpen(true)
  }

  const handleDelete = (product: any) => {
    setSelectedProduct(product)
    setIsDeleteModalOpen(true)
  }

  return (
    <div>
      <div className="flex justify-between items-center mb-8">
        <h1 className="text-2xl font-bold">Quản lý sản phẩm</h1>
        <button
          className="btn btn-primary"
          onClick={() => setIsCreateModalOpen(true)}
        >
          Thêm sản phẩm
        </button>
      </div>

      <div className="bg-white rounded-xl shadow-sm overflow-hidden">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Tên sản phẩm
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Giá bán
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Giá gốc
              </th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase">
                Nhà xuất bản
              </th>
              <th className="px-6 py-3 text-right text-xs font-medium text-gray-500 uppercase">
                Thao tác
              </th>
            </tr>
          </thead>
          <tbody className="divide-y divide-gray-200">
            {products.map((product) => (
              <tr key={product.id}>
                <td className="px-6 py-4">{product.title}</td>
                <td className="px-6 py-4">
                  {product.price.toLocaleString()}₫
                </td>
                <td className="px-6 py-4">
                  {product.originalPrice.toLocaleString()}₫
                </td>
                <td className="px-6 py-4">{product.publisher}</td>
                <td className="px-6 py-4 text-right space-x-2">
                  <button
                    className="btn btn-secondary"
                    onClick={() => handleEdit(product)}
                  >
                    Sửa
                  </button>
                  <button
                    className="btn bg-red-600 text-white hover:bg-red-700"
                    onClick={() => handleDelete(product)}
                  >
                    Xóa
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <ProductModal
        isOpen={isCreateModalOpen}
        onClose={() => setIsCreateModalOpen(false)}
        mode="create"
      />

    <ProductModal
        isOpen={isEditModalOpen}
        onClose={() => setIsEditModalOpen(false)}
        product={selectedProduct}
        mode="edit"
      />

      <DeleteConfirmModal
        isOpen={isDeleteModalOpen}
        onClose={() => setIsDeleteModalOpen(false)}
        onConfirm={() => {
          // Xử lý xóa sản phẩm
          console.log('Deleting product:', selectedProduct)
        }}
        title="Xóa sản phẩm"
        message="Bạn có chắc chắn muốn xóa sản phẩm này? Hành động này không thể hoàn tác."
      />
    </div>
  )
}