import { Package, Warehouse, Truck, AlertTriangle, ShoppingCart, TrendingUp } from "lucide-react";
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from "recharts";
import {
  useDashboardSummary,
  useTopMovingProducts,
  useMonthlyMovements,
} from "../../hooks/useDashboard";
import { formatCurrency } from "../../utils/formatCurrency";

const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

const StatCard = ({
  label,
  value,
  icon: Icon,
  accent = "blue",
}: {
  label: string;
  value: string | number;
  icon: React.ElementType;
  accent?: "blue" | "green" | "yellow" | "red" | "purple";
}) => {
  const accents = {
    blue: "bg-blue-500/10 text-blue-400",
    green: "bg-emerald-500/10 text-emerald-400",
    yellow: "bg-yellow-500/10 text-yellow-400",
    red: "bg-red-500/10 text-red-400",
    purple: "bg-purple-500/10 text-purple-400",
  };

  return (
    <div className="bg-gray-900 border border-gray-800 rounded-xl p-5">
      <div className="flex items-center justify-between mb-4">
        <span className="text-sm text-gray-400">{label}</span>
        <div className={`w-9 h-9 rounded-lg flex items-center justify-center ${accents[accent]}`}>
          <Icon size={18} />
        </div>
      </div>
      <p className="text-2xl font-bold text-white">{value}</p>
    </div>
  );
};

const DashboardPage = () => {
  const { data: summaryRes, isLoading: summaryLoading } = useDashboardSummary();
  const { data: topProductsRes, isLoading: topLoading } = useTopMovingProducts(5);
  const { data: monthlyRes, isLoading: monthlyLoading } = useMonthlyMovements();

  const summary = summaryRes?.data;
  const topProducts = topProductsRes?.data ?? [];
  const monthlyData = (monthlyRes?.data ?? []).map((m) => ({
    name: months[m.month - 1],
    In: m.totalIn,
    Out: m.totalOut,
  }));

  if (summaryLoading) {
    return (
      <div className="flex items-center justify-center h-64">
        <div className="w-8 h-8 border-2 border-blue-500 border-t-transparent rounded-full animate-spin" />
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-xl font-semibold text-white">Dashboard</h1>
        <p className="text-sm text-gray-400 mt-0.5">Welcome back. Here's what's happening.</p>
      </div>

      {/* Stat Cards */}
      <div className="grid grid-cols-2 lg:grid-cols-3 xl:grid-cols-6 gap-4">
        <StatCard
          label="Total Products"
          value={summary?.totalProducts ?? 0}
          icon={Package}
          accent="blue"
        />
        <StatCard
          label="Warehouses"
          value={summary?.totalWarehouses ?? 0}
          icon={Warehouse}
          accent="purple"
        />
        <StatCard
          label="Suppliers"
          value={summary?.totalSuppliers ?? 0}
          icon={Truck}
          accent="green"
        />
        <StatCard
          label="Low Stock"
          value={summary?.lowStockCount ?? 0}
          icon={AlertTriangle}
          accent="red"
        />
        <StatCard
          label="Pending Requests"
          value={summary?.pendingPurchaseRequests ?? 0}
          icon={ShoppingCart}
          accent="yellow"
        />
        <StatCard
          label="Stock Value"
          value={formatCurrency(summary?.totalStockValue ?? 0)}
          icon={TrendingUp}
          accent="green"
        />
      </div>

      {/* Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-4">
        {/* Monthly Movements */}
        <div className="bg-gray-900 border border-gray-800 rounded-xl p-5">
          <h2 className="text-sm font-medium text-white mb-4">Monthly Movements</h2>
          {monthlyLoading ? (
            <div className="flex items-center justify-center h-48">
              <div className="w-6 h-6 border-2 border-blue-500 border-t-transparent rounded-full animate-spin" />
            </div>
          ) : monthlyData.length === 0 ? (
            <div className="flex items-center justify-center h-48 text-gray-500 text-sm">
              No data available.
            </div>
          ) : (
            <ResponsiveContainer width="100%" height={220}>
              <BarChart data={monthlyData} barGap={4}>
                <CartesianGrid strokeDasharray="3 3" stroke="#1f2937" />
                <XAxis
                  dataKey="name"
                  tick={{ fill: "#6b7280", fontSize: 12 }}
                  axisLine={false}
                  tickLine={false}
                />
                <YAxis tick={{ fill: "#6b7280", fontSize: 12 }} axisLine={false} tickLine={false} />
                <Tooltip
                  contentStyle={{
                    backgroundColor: "#111827",
                    border: "1px solid #1f2937",
                    borderRadius: "8px",
                  }}
                  labelStyle={{ color: "#f3f4f6" }}
                  itemStyle={{ color: "#9ca3af" }}
                />
                <Bar dataKey="In" fill="#3b82f6" radius={[4, 4, 0, 0]} />
                <Bar dataKey="Out" fill="#ef4444" radius={[4, 4, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          )}
        </div>

        {/* Top Moving Products */}
        <div className="bg-gray-900 border border-gray-800 rounded-xl p-5">
          <h2 className="text-sm font-medium text-white mb-4">Top Moving Products</h2>
          {topLoading ? (
            <div className="flex items-center justify-center h-48">
              <div className="w-6 h-6 border-2 border-blue-500 border-t-transparent rounded-full animate-spin" />
            </div>
          ) : topProducts.length === 0 ? (
            <div className="flex items-center justify-center h-48 text-gray-500 text-sm">
              No data available.
            </div>
          ) : (
            <div className="space-y-3">
              {topProducts.map((product, index) => (
                <div key={product.sku} className="flex items-center gap-3">
                  <span className="text-xs text-gray-500 w-4">{index + 1}</span>
                  <div className="flex-1 min-w-0">
                    <p className="text-sm text-gray-100 truncate">{product.productName}</p>
                    <p className="text-xs text-gray-500">{product.sku}</p>
                  </div>
                  <div className="text-right">
                    <p className="text-xs text-emerald-400">+{product.totalQuantityIn}</p>
                    <p className="text-xs text-red-400">-{product.totalQuantityOut}</p>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default DashboardPage;
