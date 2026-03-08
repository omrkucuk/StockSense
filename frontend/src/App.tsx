import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import "./App.css";
import { ROUTES } from "./constanst/routes";
import LoginPage from "./pages/auth/LoginPage";
import DashboardPage from "./pages/dashboard/DashboardPage";
import ProductsPage from "./pages/products/ProductsPage";
import CategoriesPage from "./pages/categories/CategoriesPage";
import SuppliersPage from "./pages/suppliers/SuppliersPage";
import WarehousesPage from "./pages/warehouses/WarehousesPage";
import StockMovementsPage from "./pages/stockMovements/StockMovementsPage";
import PurchaseRequestsPage from "./pages/purchaseRequests/PurchaseRequestsPage";
import Layout from "./components/layout/Layout";
import { useAppSelector } from "./hooks/useAppSelector";

const PrivateRoute = ({ children }: { children: React.ReactNode }) => {
  const { isAuthenticated } = useAppSelector((state) => state.auth);
  return isAuthenticated ? <>{children}</> : <Navigate to={ROUTES.LOGIN} />;
};

const App = () => {
  return (
    <BrowserRouter>
      <Routes>
        <Route path={ROUTES.LOGIN} element={<LoginPage />} />
        <Route
          path="/"
          element={
            <PrivateRoute>
              <Layout />
            </PrivateRoute>
          }
        >
          <Route index element={<DashboardPage />} />
          <Route path={ROUTES.PRODUCTS} element={<ProductsPage />} />
          <Route path={ROUTES.CATEGORIES} element={<CategoriesPage />} />
          <Route path={ROUTES.SUPPLIERS} element={<SuppliersPage />} />
          <Route path={ROUTES.WAREHOUSES} element={<WarehousesPage />} />
          <Route path={ROUTES.STOCK_MOVEMENTS} element={<StockMovementsPage />} />
          <Route path={ROUTES.PURCHASE_REQUESTS} element={<PurchaseRequestsPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
};

export default App;
