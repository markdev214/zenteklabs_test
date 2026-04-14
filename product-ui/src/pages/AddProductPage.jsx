import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { createProductApi } from "../api/productApi";
import Navbar from "../components/Navbar";

const AddProductPage = () => {
  const navigate = useNavigate();

  const [formData, setFormData] = useState({
    name: "",
    colour: "",
    price: "",
  });

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleChange = (e) => {
    const { name, value } = e.target;

    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    setLoading(true);

    try {
      await createProductApi({
        name: formData.name,
        colour: formData.colour,
        price: Number(formData.price),
      });

      navigate("/products");
    } catch (err) {
      setError("Failed to add product.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <>
      <Navbar />

      <div className="container">
        <div className="card form-card">
          <h2>Add Product</h2>

          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label>Name</label>
              <input
                type="text"
                name="name"
                value={formData.name}
                onChange={handleChange}
                placeholder="Enter product name"
                required
              />
            </div>

            <div className="form-group">
              <label>Colour</label>
              <input
                type="text"
                name="colour"
                value={formData.colour}
                onChange={handleChange}
                placeholder="Enter colour"
                required
              />
            </div>

            <div className="form-group">
              <label>Price</label>
              <input
                type="number"
                name="price"
                value={formData.price}
                onChange={handleChange}
                placeholder="Enter price"
                step="0.01"
                required
              />
            </div>

            {error && <p className="error-text">{error}</p>}

            <button className="primary-btn" type="submit" disabled={loading}>
              {loading ? "Saving..." : "Save Product"}
            </button>
          </form>
        </div>
      </div>
    </>
  );
};

export default AddProductPage;