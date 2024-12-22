// src/pages/auth/Register.tsx
import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useDispatch, useSelector } from 'react-redux'
import { AppDispatch, RootState } from '@/store'
import { register } from '@/store/authSlice'
import { Alert } from '@/components/ui/alert'

interface RegisterFormData {
  username: string
  password: string
  confirmPassword: string
  email: string
  name: string
}

interface ValidationErrors {
  username?: string
  password?: string
  confirmPassword?: string
  email?: string
  name?: string
  terms?: string
}

const Register = () => {
  const navigate = useNavigate()
  const dispatch = useDispatch<AppDispatch>()
  const { loading, error } = useSelector((state: RootState) => state.auth)

  const [formData, setFormData] = useState<RegisterFormData>({
    username: '',
    password: '',
    confirmPassword: '',
    email: '',
    name: ''
  })

  const [validationErrors, setValidationErrors] = useState<ValidationErrors>({})
  const [agreeToTerms, setAgreeToTerms] = useState(false)

  // Validate form fields
  const validateForm = (): boolean => {
    const errors: ValidationErrors = {}

    // Username validation (6-50 characters, only alphanumeric and . _ -)
    if (formData.username.length < 6 || formData.username.length > 50) {
      errors.username = 'Tên đăng nhập phải từ 6-50 ký tự'
    } else if (!/^[a-zA-Z0-9._-]+$/.test(formData.username)) {
      errors.username = 'Tên đăng nhập chỉ được chứa chữ cái, số và các ký tự . _ -'
    }

    // Password validation (min 6 chars, at least 1 uppercase and 1 number)
    if (formData.password.length < 6) {
      errors.password = 'Mật khẩu phải có ít nhất 6 ký tự'
    } else if (!/(?=.*[A-Z])(?=.*\d)/.test(formData.password)) {
      errors.password = 'Mật khẩu phải có ít nhất một chữ hoa và một số'
    }

    // Confirm password
    if (formData.password !== formData.confirmPassword) {
      errors.confirmPassword = 'Mật khẩu xác nhận không khớp'
    }

    // Email validation
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
    if (!emailRegex.test(formData.email)) {
      errors.email = 'Email không hợp lệ'
    }

    // Name validation (max 100 chars)
    if (formData.name.length > 100) {
      errors.name = 'Tên không được quá 100 ký tự'
    }

    setValidationErrors(errors)
    return Object.keys(errors).length === 0
  }

  // Handle form submission
  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()

    if (!agreeToTerms) {
      setValidationErrors({
        ...validationErrors,
        terms: 'Bạn phải đồng ý với điều khoản sử dụng'
      })
      return
    }

    if (!validateForm()) {
      return
    }

    try {
      const result = await dispatch(register(formData)).unwrap()
      if (result) {
        // Show success message
        // Note: You might want to show a success message about email verification
        navigate('/login')
      }
    } catch (err) {
      // Error is handled by Redux
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-md w-full space-y-8">
        {/* Header */}
        <div className="text-center">
          <h2 className="text-3xl font-extrabold text-gray-900">
            Tạo tài khoản mới
          </h2>
          <p className="mt-2 text-sm text-gray-600">
            Đăng ký để trải nghiệm mua sắm tốt hơn
          </p>
        </div>

        {/* Error Alert */}
        {error && (
          <Alert variant="destructive">
            <p>{error}</p>
          </Alert>
        )}

        {/* Registration Form */}
        <form onSubmit={handleSubmit} className="mt-8 space-y-6">
          <div className="rounded-md shadow-sm space-y-4">
            {/* Username */}
            <div>
              <label htmlFor="username" className="block text-sm font-medium text-gray-700">
                Tên đăng nhập
              </label>
              <input
                id="username"
                name="username"
                type="text"
                required
                className={`mt-1 input-field ${validationErrors.username ? 'border-red-500' : ''}`}
                value={formData.username}
                onChange={e => setFormData({...formData, username: e.target.value})}
              />
              {validationErrors.username && (
                <p className="mt-1 text-sm text-red-600">{validationErrors.username}</p>
              )}
            </div>

            {/* Password */}
            <div>
              <label htmlFor="password" className="block text-sm font-medium text-gray-700">
                Mật khẩu
              </label>
              <input
                id="password"
                name="password"
                type="password"
                required
                className={`mt-1 input-field ${validationErrors.password ? 'border-red-500' : ''}`}
                value={formData.password}
                onChange={e => setFormData({...formData, password: e.target.value})}
              />
              {validationErrors.password && (
                <p className="mt-1 text-sm text-red-600">{validationErrors.password}</p>
              )}
            </div>

            {/* Confirm Password */}
            <div>
              <label htmlFor="confirmPassword" className="block text-sm font-medium text-gray-700">
                Xác nhận mật khẩu
              </label>
              <input
                id="confirmPassword"
                name="confirmPassword"
                type="password"
                required
                className={`mt-1 input-field ${validationErrors.confirmPassword ? 'border-red-500' : ''}`}
                value={formData.confirmPassword}
                onChange={e => setFormData({...formData, confirmPassword: e.target.value})}
              />
              {validationErrors.confirmPassword && (
                <p className="mt-1 text-sm text-red-600">{validationErrors.confirmPassword}</p>
              )}
            </div>

            {/* Email */}
            <div>
              <label htmlFor="email" className="block text-sm font-medium text-gray-700">
                Email
              </label>
              <input
                id="email"
                name="email"
                type="email"
                required
                className={`mt-1 input-field ${validationErrors.email ? 'border-red-500' : ''}`}
                value={formData.email}
                onChange={e => setFormData({...formData, email: e.target.value})}
              />
              {validationErrors.email && (
                <p className="mt-1 text-sm text-red-600">{validationErrors.email}</p>
              )}
            </div>

            {/* Full Name */}
            <div>
              <label htmlFor="name" className="block text-sm font-medium text-gray-700">
                Họ và tên
              </label>
              <input
                id="name"
                name="name"
                type="text"
                required
                className={`mt-1 input-field ${validationErrors.name ? 'border-red-500' : ''}`}
                value={formData.name}
                onChange={e => setFormData({...formData, name: e.target.value})}
              />
              {validationErrors.name && (
                <p className="mt-1 text-sm text-red-600">{validationErrors.name}</p>
              )}
            </div>
          </div>

          {/* Terms and Conditions */}
          <div>
            <label className="flex items-center">
              <input
                type="checkbox"
                className="h-4 w-4 text-blue-600 rounded border-gray-300"
                checked={agreeToTerms}
                onChange={e => setAgreeToTerms(e.target.checked)}
                required
              />
              <span className="ml-2 text-sm text-gray-600">
                Tôi đồng ý với{' '}
                <Link to="/terms" className="text-blue-600 hover:text-blue-500">
                  Điều khoản sử dụng
                </Link>
              </span>
            </label>
            {validationErrors.terms && (
              <p className="mt-1 text-sm text-red-600">{validationErrors.terms}</p>
            )}
          </div>

          {/* Submit Button */}
          <div>
            <button
              type="submit"
              disabled={loading}
              className="group relative w-full flex justify-center py-2 px-4 border border-transparent text-sm font-medium rounded-md text-white bg-blue-600 hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 disabled:opacity-50"
            >
              {loading ? 'Đang xử lý...' : 'Đăng ký'}
            </button>
          </div>
        </form>

        {/* Login Link */}
        <p className="text-center text-sm text-gray-600">
          Đã có tài khoản?{' '}
          <Link to="/login" className="font-medium text-blue-600 hover:text-blue-500">
            Đăng nhập
          </Link>
        </p>
      </div>
    </div>
  )
}

export default Register