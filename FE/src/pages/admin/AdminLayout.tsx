// src/pages/admin/AdminLayout.tsx
import { Outlet } from "react-router-dom";
import { Sidebar } from "../../components/admin/Sidebar";

export const AdminLayout = () => {
  return (
    <div className="flex min-h-screen bg-gray-50">
      <Sidebar />
      <main className="flex-1 p-8">
        <Outlet />
      </main>
    </div>
  );
};
