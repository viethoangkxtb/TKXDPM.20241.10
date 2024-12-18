// src/components/Header.tsx
import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useDispatch, useSelector } from 'react-redux'
import { AppDispatch, RootState } from '@/store'
import { logout } from '@/store/authSlice'
import { searchMedia } from '@/store/mediaSlice'
import { Media } from '@/types/api'
import { 
 ShoppingBagIcon, 
 UserIcon,
 HeartIcon,
 MagnifyingGlassIcon,
 Bars3Icon as MenuIcon,
 XMarkIcon as XIcon
} from '@heroicons/react/24/outline'
import { Menu, Transition } from '@headlessui/react'

// Custom hook for debounce
function useDebounce<T>(value: T, delay: number): T {
 const [debouncedValue, setDebouncedValue] = useState<T>(value)

 useEffect(() => {
   const timer = setTimeout(() => {
     setDebouncedValue(value)
   }, delay)

   return () => {
     clearTimeout(timer)
   }
 }, [value, delay])

 return debouncedValue
}

const Header = () => {
 const [searchOpen, setSearchOpen] = useState(false)
 const [mobileMenuOpen, setMobileMenuOpen] = useState(false)
 const [searchTerm, setSearchTerm] = useState('')
 const [searchResults, setSearchResults] = useState<Media[]>([])
 const [isSearching, setIsSearching] = useState(false)

 const navigate = useNavigate()
 const dispatch = useDispatch<AppDispatch>()
 
 const { user } = useSelector((state: RootState) => state.auth)
 const cartItemsCount = useSelector((state: RootState) => state.cart.items.length)
 
 const debouncedSearchTerm = useDebounce(searchTerm, 300)

 const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
   const value = e.target.value
   setSearchTerm(value)
 }

 const handleSearch = (e: React.FormEvent) => {
   e.preventDefault()
   if (searchTerm.trim()) {
     navigate(`/category/all?q=${encodeURIComponent(searchTerm.trim())}`)
     setSearchOpen(false)
     setSearchTerm('')
   }
 }

 const handleLogout = () => {
   dispatch(logout())
   navigate('/login')
 }

 useEffect(() => {
   const fetchSearchResults = async () => {
     if (debouncedSearchTerm && debouncedSearchTerm.length >= 2) {
       setIsSearching(true)
       try {
         const result = await dispatch(searchMedia({
           mediaType: 'Book',
           searchTerm: debouncedSearchTerm,
           pageSize: 5
         })).unwrap()
         
         if (result?.items) {
           setSearchResults(result.items)
         }
       } catch (error) {
         console.error('Search error:', error)
       } finally {
         setIsSearching(false)
       }
     } else {
       setSearchResults([])
     }
   }

   fetchSearchResults()
 }, [debouncedSearchTerm, dispatch])

 return (
   <header className="bg-white shadow-sm sticky top-0 z-50">
     {/* Top announcement bar */}
     <div className="bg-gradient-to-r from-blue-600 to-indigo-600 text-white">
       <div className="container mx-auto px-4">
         <div className="flex items-center justify-center h-10 text-sm">
           <span className="animate-pulse">🚚</span>
           <span className="ml-2">Miễn phí vận chuyển cho đơn hàng từ 249K</span>
         </div>
       </div>
     </div>

     <div className="container mx-auto px-4">
       <div className="flex items-center justify-between h-16">
         {/* Mobile menu button */}
         <button 
           className="lg:hidden p-2 rounded-md hover:bg-gray-100"
           onClick={() => setMobileMenuOpen(!mobileMenuOpen)}
         >
           {mobileMenuOpen ? (
             <XIcon className="h-6 w-6" />
           ) : (
             <MenuIcon className="h-6 w-6" />
           )}
         </button>

         {/* Logo */}
         <Link to="/" className="flex items-center space-x-2">
           <span className="text-2xl font-bold bg-gradient-to-r from-blue-600 to-indigo-600 text-transparent bg-clip-text">
             1V4H
           </span>
           <span className="font-medium">Books</span>
         </Link>

         {/* Desktop Navigation */}
         <nav className="hidden lg:flex items-center space-x-8">
           <Link to="/category/business" className="nav-link">
             Kinh doanh
           </Link>
           <Link to="/category/literature" className="nav-link">
             Văn học
           </Link>
           <Link to="/category/children" className="nav-link">
             Sách thiếu nhi
           </Link>
           <Link to="/category/education" className="nav-link">
             Giáo dục
           </Link>
         </nav>

         {/* Actions */}
         <div className="flex items-center space-x-4">
           {/* Search */}
           <button 
             className="p-2 rounded-full hover:bg-gray-100"
             onClick={() => setSearchOpen(!searchOpen)}
           >
             <MagnifyingGlassIcon className="h-6 w-6" />
           </button>

           {/* Wishlist */}
           <Link 
             to="/wishlist"
             className="p-2 rounded-full hover:bg-gray-100 hidden lg:block"
           >
             <HeartIcon className="h-6 w-6" />
           </Link>

           {/* Cart */}
           <Link 
             to="/cart"
             className="p-2 rounded-full hover:bg-gray-100 relative"
           >
             <ShoppingBagIcon className="h-6 w-6" />
             {cartItemsCount > 0 && (
               <span className="absolute -top-1 -right-1 bg-red-500 text-white text-xs rounded-full h-5 w-5 flex items-center justify-center">
                 {cartItemsCount}
               </span>
             )}
           </Link>

           {/* User Menu */}
           {user ? (
             <Menu as="div" className="relative">
               <Menu.Button className="flex items-center space-x-2 p-2 rounded-full hover:bg-gray-100">
                 <UserIcon className="h-6 w-6" />
                 <span className="hidden lg:block text-sm">{user.name}</span>
               </Menu.Button>
               <Transition
                 enter="transition duration-100 ease-out"
                 enterFrom="transform scale-95 opacity-0"
                 enterTo="transform scale-100 opacity-100"
                 leave="transition duration-75 ease-out"
                 leaveFrom="transform scale-100 opacity-100"
                 leaveTo="transform scale-95 opacity-0"
               >
                 <Menu.Items className="absolute right-0 mt-2 w-48 origin-top-right bg-white rounded-xl shadow-lg p-2 ring-1 ring-black ring-opacity-5 focus:outline-none">
                   <Menu.Item>
                     {({ active }) => (
                       <Link
                         to="/profile"
                         className={`${
                           active ? 'bg-gray-50' : ''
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
                           active ? 'bg-gray-50' : ''
                         } block px-4 py-2 text-sm rounded-lg`}
                       >
                         Đơn hàng của tôi
                       </Link>
                     )}
                   </Menu.Item>
                   {user.role === 'Admin' && (
                     <Menu.Item>
                       {({ active }) => (
                         <Link
                           to="/admin"
                           className={`${
                             active ? 'bg-gray-50' : ''
                           } block px-4 py-2 text-sm rounded-lg`}
                         >
                           Quản lý
                         </Link>
                       )}
                     </Menu.Item>
                   )}
                   <Menu.Item>
                     {({ active }) => (
                       <button
                         onClick={handleLogout}
                         className={`${
                           active ? 'bg-gray-50' : ''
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
             <Link 
               to="/login"
               className="hidden lg:flex items-center space-x-2 p-2 rounded-full hover:bg-gray-100"
             >
               <UserIcon className="h-6 w-6" />
               <span>Đăng nhập</span>
             </Link>
           )}
         </div>
       </div>

       {/* Search overlay */}
       <Transition
         show={searchOpen}
         enter="transition-opacity duration-200"
         enterFrom="opacity-0"
         enterTo="opacity-100"
         leave="transition-opacity duration-200"
         leaveFrom="opacity-100"
         leaveTo="opacity-0"
       >
         <div className="absolute inset-x-0 top-full bg-white shadow-lg p-4">
           <form onSubmit={handleSearch} className="max-w-2xl mx-auto">
             <div className="relative">
               <input
                 type="text"
                 placeholder="Tìm kiếm sách..."
                 className="w-full pl-10 pr-4 py-2 border rounded-full focus:outline-none focus:ring-2 focus:ring-blue-500"
                 value={searchTerm}
                 onChange={handleSearchChange}
               />
               <MagnifyingGlassIcon className="h-5 w-5 text-gray-400 absolute left-3 top-1/2 transform -translate-y-1/2" />
             </div>

             {/* Search results */}
             {(isSearching || searchResults.length > 0) && (
               <div className="absolute left-0 right-0 bg-white mt-2 rounded-lg shadow-lg max-h-96 overflow-y-auto">
                 {isSearching ? (
                   <div className="p-4 text-center text-gray-500">
                     Đang tìm kiếm...
                   </div>
                 ) : searchResults.length > 0 ? (
                   <div className="py-2">
                     {searchResults.map((item) => (
                       <Link
                         key={item.id}
                         to={`/product/${item.id}`}
                         className="flex items-center gap-4 p-4 hover:bg-gray-50"
                         onClick={() => setSearchOpen(false)}
                       >
                         <img
                           src={item.imageUrl || '/api/placeholder/60/90'}
                           alt={item.name}
                           className="w-12 h-16 object-cover rounded"
                         />
                         <div className="flex-1">
                           <h4 className="font-medium line-clamp-1">{item.name}</h4>
                           <p className="text-sm text-gray-500 line-clamp-1">
                             {item.author}
                           </p>
                           <p className="text-sm font-medium text-red-600">
                             {item.price.toLocaleString()}₫
                           </p>
                         </div>
                       </Link>
                     ))}
                     
                     {/* View all results link */}
                     {searchResults.length === 5 && (
                       <Link
                         to={`/category/all?q=${encodeURIComponent(searchTerm)}`}
                         className="block p-4 text-center text-blue-600 hover:bg-gray-50"
                         onClick={() => setSearchOpen(false)}
                       >
                         Xem tất cả kết quả
                       </Link>
                     )}
                   </div>
                 ) : (
                   <div className="p-4 text-center text-gray-500">
                     Không tìm thấy kết quả
                   </div>
                 )}
               </div>
             )}
           </form>
         </div>
       </Transition>
     </div>

     {/* Mobile menu */}
     <Transition
       show={mobileMenuOpen}
       enter="transition-opacity duration-200"
       enterFrom="opacity-0"
       enterTo="opacity-100"
       leave="transition-opacity duration-200"
       leaveFrom="opacity-100"
       leaveTo="opacity-0"
     >
       <div className="lg:hidden">
         <div className="px-2 pt-2 pb-3 space-y-1">
           <Link
             to="/category/business"
             className="block px-3 py-2 rounded-md text-base font-medium hover:bg-gray-50"
           >
             Kinh doanh
           </Link>
           <Link
             to="/category/literature" 
             className="block px-3 py-2 rounded-md text-base font-medium hover:bg-gray-50"
           >
             Văn học
           </Link>
           <Link
             to="/category/children"
             className="block px-3 py-2 rounded-md text-base font-medium hover:bg-gray-50"  
           >
             Sách thiếu nhi
           </Link>
           <Link
             to="/category/education"
             className="block px-3 py-2 rounded-md text-base font-medium hover:bg-gray-50"
           >
             Giáo dục
           </Link>

           {!user && (
             <>
               <Link
                 to="/login"
                 className="block px-3 py-2 rounded-md text-base font-medium hover:bg-gray-50"
               >
                 Đăng nhập
               </Link>
               <Link
                 to="/register" 
                 className="block px-3 py-2 rounded-md text-base font-medium hover:bg-gray-50"
               >
                 Đăng ký
               </Link>
             </>
           )}
         </div>
       </div>
     </Transition>

     {/* Quick links bar */}
     <div className="border-t">
       <div className="container mx-auto px-4">
         <div className="flex items-center justify-between h-12 text-sm">
           <div className="flex items-center space-x-4">
             <Link to="/flash-sale" className="text-red-600 font-medium flex items-center">
               🔥 Flash Sale
             </Link>
             <Link to="/new-releases" className="hover:text-blue-600">
               Sách mới
             </Link>
             <Link to="/bestsellers" className="hover:text-blue-600">
               Bán chạy
             </Link>
           </div>
           <div className="hidden lg:block">
             <span className="text-gray-500">Hotline:</span>{' '}
             <a href="tel:1900xxxx" className="font-medium hover:text-blue-600">
               1900.xxxx
             </a>
           </div>
         </div>
       </div>
     </div>
   </header>
 )
}

export default Header