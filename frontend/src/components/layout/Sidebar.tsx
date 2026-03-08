import { NavLink, useNavigate } from "react-router-dom";
import { useAppDispatch } from "../../hooks/useAppDispatch";
import { logout } from "../../app/slices/authSlice";
import { ROUTES } from "../../constanst/routes";
import {
  LayoutDashboard,
  Package,
  Tag,
  Truck,
  Warehouse,
  ArrowLeftRight,
  ShoppingCart,
  LogOut,
} from "lucide-react";

const navItems = [
  { to: ROUTES.DASHBOARD, icon: LayoutDashboard, label: "Dashboard" },
  { to: ROUTES.PRODUCTS, icon: Package, label: "Products" },
  { to: ROUTES.CATEGORIES, icon: Tag, label: "Categories" },
  { to: ROUTES.SUPPLIERS, icon: Truck, label: "Suppliers" },
  { to: ROUTES.WAREHOUSES, icon: Warehouse, label: "Warehouses" },
  { to: ROUTES.STOCK_MOVEMENTS, icon: ArrowLeftRight, label: "Stock Movements" },
  { to: ROUTES.PURCHASE_REQUESTS, icon: ShoppingCart, label: "Purchase Requests" },
];

const Sidebar = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const handleLogout = () => {
    dispatch(logout());
    navigate(ROUTES.LOGIN);
  };

  return (
    <aside className="w-64 bg-gray-900 border-r border-gray-800 flex flex-col">
      {/* Logo */}
      <div className="h-16 flex items-center px-6 border-b border-gray-800">
        <div className="flex items-center gap-2">
          <div className="w-7 h-7 bg-blue-500 rounded flex items-center justify-center">
            <Package size={16} className="text-white" />
          </div>
          <span className="text-white font-bold text-lg tracking-tight">
            Stock<span className="text-blue-500">Sense</span>
          </span>
        </div>
      </div>

      {/* Nav Items */}
      <nav className="flex-1 px-3 py-4 space-y-1">
        {navItems.map(({ to, icon: Icon, label }) => (
          <NavLink
            key={to}
            to={to}
            end={to === ROUTES.DASHBOARD}
            className={({ isActive }) =>
              `flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-all duration-150 ${
                isActive
                  ? "bg-blue-600 text-white"
                  : "text-gray-400 hover:text-gray-100 hover:bg-gray-800"
              }`
            }
          >
            <Icon size={18} />
            {label}
          </NavLink>
        ))}
      </nav>

      {/* Logout */}
      <div className="px-3 py-4 border-t border-gray-800">
        <button
          onClick={handleLogout}
          className="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-gray-400 hover:text-red-400 hover:bg-gray-800 transition-all duration-150 w-full"
        >
          <LogOut size={18} />
          Logout
        </button>
      </div>
    </aside>
  );
};

export default Sidebar;
