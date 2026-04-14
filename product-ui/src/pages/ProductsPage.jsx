import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { deleteProductApi, getProductsApi } from "../api/productApi";
import Navbar from "../components/Navbar";

const ProductsPage = () => {
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const loadProducts = async () => {
    try {
      setError("");
      const data = await getProductsApi();
      setProducts(data || []);
    } catch (err) {
      setError("Failed to load products.");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadProducts();
  }, []);

  const handleDelete = async (id) => {
    const confirmed = window.confirm("Are you sure you want to delete this product?");
    if (!confirmed) return;

    try {
      await deleteProductApi(id);
      setProducts((prev) => prev.filter((x) => x.id !== id));
    } catch (err) {
      setError("Failed to delete product.");
    }
  };

  return (
    <>
      <Navbar />

      <div className="container">
        <div className="page-header">
          <h2>Products</h2>
          <Link to="/products/add" className="primary-btn">
            Add Product
          </Link>
        </div>

        {loading && <p>Loading products...</p>}
        {error && <p className="error-text">{error}</p>}

        {!loading && !error && (
          <div className="card">
            {products.length === 0 ? (
              <p>No products found.</p>
            ) : (
              <table className="product-table">
                <thead>
                  <tr>
                    <th>Name</th>
                    <th>Colour</th>
                    <th>Price</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {products.map((product) => (
                    <tr key={product.id}>
                      <td>{product.name}</td>
                      <td>{product.colour}</td>
                      <td>{product.price}</td>
                      <td>
                        <Link
                          to={`/products/edit/${product.id}`}
                          className="secondary-btn"
                        >
                          Edit
                        </Link>

                        <button
                          className="danger-btn"
                          onClick={() => handleDelete(product.id)}
                          style={{ marginLeft: "10px" }}
                        >
                          Delete
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>
        )}
      </div>
    </>
  );
};

export default ProductsPage;