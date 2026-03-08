import { useAppSelector } from "../../hooks/useAppSelector";
import { User } from "lucide-react";

const Navbar = () => {
  const { user } = useAppSelector((state) => state.auth);

  return (
    <header className="h-16 bg-gray-900 border-b border-gray-800 flex items-center justify-end px-6">
      <div className="flex items-center gap-3">
        <div className="text-right">
          <p className="text-sm font-medium text-gray-100">{user?.fullName}</p>
          <p className="text-xs text-blue-400">{user?.role}</p>
        </div>
        <div className="w-9 h-9 bg-gray-800 border border-gray-700 rounded-full flex items-center justify-center">
          <User size={18} className="text-gray-400" />
        </div>
      </div>
    </header>
  );
};

export default Navbar;
