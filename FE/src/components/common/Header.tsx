// src/components/common/Header.tsx
import { useState } from "react";
import { Link } from "react-router-dom";
import {
  ShoppingBagIcon,
  UserIcon,
  HeartIcon,
  MagnifyingGlassIcon,
} from "@heroicons/react/24/outline";
import { Menu, Transition } from "@headlessui/react";

const Header = () => {
  const [isLoggedIn, setIsLoggedIn] = useState(false); // Tạm thời dùng state, sau này sẽ dùng Redux
  const cartItemsCount = 0; // Tạm thời hardcode, sau này lấy từ Redux

  return (
    <header className="bg-white shadow-sm sticky top-0 z-50">
      {/* Top bar */}
      <div className="bg-blue-600 text-white py-2">
        <div className="container mx-auto px-4">
          <p className="text-sm text-center">
            Miễn phí vận chuyển cho đơn hàng từ 249K 🚚
          </p>
        </div>
      </div>

      <div className="container mx-auto px-4">
        <div className="flex items-center justify-between h-16">
          {/* Logo */}
          <Link to="/" className="font-bold text-xl">
            1V4h Books
          </Link>

          {/* Search */}
          <div className="hidden md:flex flex-1 max-w-xl mx-8">
            <div className="relative w-full">
              <input
                type="text"
                placeholder="Tìm kiếm sách..."
                className="w-full pl-10 pr-4 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              />
              <MagnifyingGlassIcon className="h-5 w-5 text-gray-400 absolute left-3 top-1/2 transform -translate-y-1/2" />
            </div>
          </div>

          {/* Navigation */}
          <div className="flex items-center gap-4">
            {/* Wishlist */}
            <Link
              to="/wishlist"
              className="hover:text-blue-600 hidden md:flex items-center gap-1"
            >
              <HeartIcon className="h-6 w-6" />
              <span className="text-sm">Yêu thích</span>
            </Link>

            {/* Cart */}
            <Link
              to="/cart"
              className="hover:text-blue-600 flex items-center gap-1"
            >
              <div className="relative">
                <ShoppingBagIcon className="h-6 w-6" />
                {cartItemsCount > 0 && (
                  <span className="absolute -top-2 -right-2 bg-red-500 text-white text-xs rounded-full h-5 w-5 flex items-center justify-center">
                    {cartItemsCount}
                  </span>
                )}
              </div>
              <span className="text-sm hidden md:block">Giỏ hàng</span>
            </Link>

            {/* User Menu */}
            {isLoggedIn ? (
              <Menu as="div" className="relative">
                <Menu.Button className="flex items-center gap-2 hover:text-blue-600">
                  <UserIcon className="h-6 w-6" />
                  <span className="text-sm hidden md:block">Tài khoản</span>
                </Menu.Button>

                <Transition
                  enter="transition duration-100 ease-out"
                  enterFrom="transform scale-95 opacity-0"
                  enterTo="transform scale-100 opacity-100"
                  leave="transition duration-75 ease-out"
                  leaveFrom="transform scale-100 opacity-100"
                  leaveTo="transform scale-95 opacity-0"
                >
                  <Menu.Items className="absolute right-0 mt-2 w-48 origin-top-right bg-white rounded-lg shadow-lg p-2">
                    <Menu.Item>
                      {({ active }) => (
                        <Link
                          to="/profile"
                          className={`${
                            active ? "bg-blue-50" : ""
                          } block px-4 py-2 text-sm rounded-lg`}
                        >
                          Thông tin tài khoản
                        </Link>
                      )}
                    </Menu.Item>
                    <Menu.Item>
                      {({ active }) => (
                        <Link
                          to="/orders"
                          className={`${
                            active ? "bg-blue-50" : ""
                          } block px-4 py-2 text-sm rounded-lg`}
                        >
                          Đơn hàng của tôi
                        </Link>
                      )}
                    </Menu.Item>
                    <Menu.Item>
                      {({ active }) => (
                        <button
                          onClick={() => setIsLoggedIn(false)}
                          className={`${
                            active ? "bg-blue-50" : ""
                          } block w-full text-left px-4 py-2 text-sm rounded-lg text-red-600`}
                        >
                          Đăng xuất
                        </button>
                      )}
                    </Menu.Item>
                  </Menu.Items>
                </Transition>
              </Menu>
            ) : (
              <div className="flex items-center gap-2">
                <Link to="/login" className="text-sm hover:text-blue-600">
                  Đăng nhập
                </Link>
                <span className="text-gray-300">|</span>
                <Link to="/register" className="text-sm hover:text-blue-600">
                  Đăng ký
                </Link>
              </div>
            )}
          </div>
        </div>

        {/* Categories - Desktop */}
        <nav className="hidden md:flex items-center space-x-8 py-4">
          <Link to="/category/business" className="text-sm hover:text-blue-600">
            Kinh doanh
          </Link>
          <Link
            to="/category/literature"
            className="text-sm hover:text-blue-600"
          >
            Văn học
          </Link>
          <Link to="/category/children" className="text-sm hover:text-blue-600">
            Sách thiếu nhi
          </Link>
          <Link
            to="/category/education"
            className="text-sm hover:text-blue-600"
          >
            Giáo dục
          </Link>
          <Link
            to="/category/life-skills"
            className="text-sm hover:text-blue-600"
          >
            Kỹ năng sống
          </Link>
        </nav>
      </div>

      {/* Mobile search */}
      <div className="md:hidden border-t">
        <div className="container mx-auto px-4 py-3">
          <div className="relative">
            <input
              type="text"
              placeholder="Tìm kiếm sách..."
              className="w-full pl-10 pr-4 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
            <MagnifyingGlassIcon className="h-5 w-5 text-gray-400 absolute left-3 top-1/2 transform -translate-y-1/2" />
          </div>
        </div>
      </div>
    </header>
  );
};

export default Header;
