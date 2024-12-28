// src/components/admin/Sidebar.tsx
import { Link, useLocation } from "react-router-dom";
import {
  HomeIcon,
  BookOpenIcon,
  UsersIcon,
  ChartBarIcon,
} from "@heroicons/react/24/outline";

export const Sidebar = () => {
  const location = useLocation();

  const isActive = (path: string) => {
    return location.pathname.startsWith(path);
  };
  // note để lấy commit thôi
  const menuItems = [
    { path: "/admin", icon: HomeIcon, label: "Dashboard" },
    { path: "/admin/products", icon: BookOpenIcon, label: "Sản phẩm" },
    { path: "/admin/users", icon: UsersIcon, label: "Người dùng" },
    { path: "/admin/orders", icon: ChartBarIcon, label: "Đơn hàng" },
  ];

  return (
    <div className="bg-white w-64 min-h-screen shadow-sm">
      <div className="p-4">
        <h2 className="text-xl font-bold">Admin Panel</h2>
      </div>
      <nav className="mt-4">
        {menuItems.map((item) => (
          <Link
            key={item.path}
            to={item.path}
            className={`flex items-center gap-3 px-4 py-3 hover:bg-gray-50 ${
              isActive(item.path) ? "bg-blue-50 text-blue-600" : ""
            }`}
          >
            <item.icon className="w-5 h-5" />
            <span>{item.label}</span>
          </Link>
        ))}
      </nav>
    </div>
  );
};
