import { Routes, Route, Link } from "react-router-dom";
import { Helmet } from "react-helmet-async";
import CustomersView from "./views/CustomersView.jsx";
import ProductsView from "./views/ProductsView.jsx";
import OrdersView from "./views/OrdersView.jsx";

const App = () => (
  <div className="min-h-screen bg-gray-100">
    <Helmet>
      <title>Order Management System</title>
    </Helmet>

    <nav className="bg-white shadow-sm">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between h-16">
          <div className="flex space-x-8">
            <Link
              to="/"
              className="inline-flex items-center px-1 pt-1 text-sm font-medium text-gray-900"
            >
              Home
            </Link>
            <Link
              to="/customers"
              className="inline-flex items-center px-1 pt-1 text-sm font-medium text-gray-500 hover:text-gray-900"
            >
              Customers
            </Link>
            <Link
              to="/products"
              className="inline-flex items-center px-1 pt-1 text-sm font-medium text-gray-500 hover:text-gray-900"
            >
              Products
            </Link>
            <Link
              to="/orders"
              className="inline-flex items-center px-1 pt-1 text-sm font-medium text-gray-500 hover:text-gray-900"
            >
              Orders
            </Link>
          </div>
        </div>
      </div>
    </nav>

    <main className="max-w-7xl mx-auto py-6 sm:px-6 lg:px-8">
      <Routes>
        <Route
          path="/"
          element={
            <div className="px-4 py-6 sm:px-0">
              <div className="text-center">
                <h1 className="text-3xl font-bold text-gray-900">
                  Order Management System
                </h1>
                <p className="mt-2 text-gray-600">
                  Select a section from the menu above
                </p>
              </div>
            </div>
          }
        />
        <Route path="/customers" element={<CustomersView />} />
        <Route path="/products" element={<ProductsView />} />
        <Route path="/orders" element={<OrdersView />} />
      </Routes>
    </main>
  </div>
);

export default App;
