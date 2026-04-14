import { Link, useNavigate } from "react-router-dom";
import { logout, isAuthenticated } from "../utils/auth";

const Navbar = () => {
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate("/");
  };

  if (!isAuthenticated()) return null;

  return (
    <nav className="navbar">
      <div className="navbar-left">
        <Link to="/products" className="nav-brand">
          Product App
        </Link>
      </div>

      <div className="navbar-right">
        <Link to="/products" className="nav-link">
          Products
        </Link>
        <Link to="/products/add" className="nav-link">
          Add Product
        </Link>
        <button className="logout-btn" onClick={handleLogout}>
          Logout
        </button>
      </div>
    </nav>
  );
};

export default Navbar;