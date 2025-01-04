import React, { Suspense } from 'react'
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom'
import MainLayout from './layouts/MainLayout'
import { AdminLayout } from './pages/admin/AdminLayout'
import { ToastContainer } from 'react-toastify'
import 'react-toastify/dist/ReactToastify.css'

// Auth pages
import Login from './pages/auth/Login'
import Register from './pages/auth/Register'

// Main pages
import Home from './pages/Home'
import ProductDetail from './pages/ProductDetail'
import Cart from './pages/Cart'
import Checkout from './pages/Checkout'
import PaymentStatus from './pages/payment/PaymentStatus'
import PaymentError from './pages/payment/PaymentError'
import ProductList from './pages/ProductList'
import NotFound from './pages/NotFound'

// Admin pages
import { Dashboard } from './pages/admin/Dashboard'
import { Products } from './pages/admin/Products'
import { Users } from './pages/admin/Users'

// Lazy loaded pages
const Profile = React.lazy(() => import('./pages/Profile'))
const Orders = React.lazy(() => import('./pages/Orders'))
const Wishlist = React.lazy(() => import('./pages/Wishlist'))

// Loading component
const LoadingFallback = () => (
  <div className="flex items-center justify-center min-h-screen">
    <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
  </div>
)

function App() {
  return (
    <Router>
      {/* Toast Container */}
      <ToastContainer
        position="bottom-right"
        autoClose={3000}
        hideProgressBar={false}
        newestOnTop
        closeOnClick
        rtl={false}
        pauseOnFocusLoss
        draggable
        pauseOnHover
        theme="light"
      />

      <Routes>
        {/* Auth routes */}
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        
        {/* Admin routes */}
        <Route path="/admin" element={<AdminLayout />}>
          <Route index element={<Dashboard />} />
          <Route path="products" element={<Products />} />
          <Route path="users" element={<Users />} />
          <Route path="orders" element={
            <Suspense fallback={<LoadingFallback />}>
              <Orders />
            </Suspense>
          } />
        </Route>

        {/* Payment routes */}
        <Route path="/payment">
          <Route path="status" element={<PaymentStatus />} />
          <Route path="error" element={<PaymentError />} />
        </Route>
        
        {/* Main layout routes */}
        <Route path="/" element={<MainLayout />}>
          <Route index element={<Home />} />
          <Route path="product/:id" element={<ProductDetail />} />
          <Route path="cart" element={<Cart />} />
          <Route path="checkout" element={<Checkout />} />
          
          {/* Protected routes - wrap with Suspense */}
          <Route path="profile" element={
            <Suspense fallback={<LoadingFallback />}>
              <Profile />
            </Suspense>
          } />
          <Route path="orders" element={
            <Suspense fallback={<LoadingFallback />}>
              <Orders />
            </Suspense>
          } />
          <Route path="orders/:orderId" element={
            <Suspense fallback={<LoadingFallback />}>
              <Orders />
            </Suspense>
          } />
          <Route path="wishlist" element={
            <Suspense fallback={<LoadingFallback />}>
              <Wishlist />
            </Suspense>
          } />

          {/* Categories */}
          <Route path="category">
            <Route path=":categoryId" element={<ProductList />} />
          </Route>

          {/* 404 */}
          <Route path="*" element={<NotFound />} />
        </Route>
      </Routes>
    </Router>
  )
}

export default App