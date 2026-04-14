import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { getProductByIdApi, updateProductApi } from "../api/productApi";
import Navbar from "../components/Navbar";

const EditProductPage = () => {
  const { id } = useParams();
  const navigate = useNavigate();

  const [formData, setFormData] = useState({
    name: "",
    colour: "",
    price: "",
  });

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    const loadProduct = async () => {
      try {
        const data = await getProductByIdApi(id);

        setFormData({
          name: data.name || "",
          colour: data.colour || "",
          price: data.price?.toString() || "",
        });
      } catch (err) {
        setError("Failed to load product.");
      } finally {
        setLoading(false);
      }
    };

    if (id) {
      loadProduct();
    }
  }, [id]);

  const handleChange = (e) => {
    const { name, value } = e.target;

    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setSaving(true);
    setError("");

    try {
      await updateProductApi(id, {
        name: formData.name.trim(),
        colour: formData.colour.trim(),
        price: Number(formData.price),
      });

      navigate("/products");
    } catch (err) {
      setError("Failed to update product.");
    } finally {
      setSaving(false);
    }
  };

  return (
    <>
      <Navbar />

      <div className="container">
        <div className="card form-card">
          <h2>Edit Product</h2>

          {loading ? (
            <p>Loading product...</p>
          ) : (
            <form onSubmit={handleSubmit}>
              <div className="form-group">
                <label>Name</label>
                <input
                  type="text"
                  name="name"
                  value={formData.name}
                  onChange={handleChange}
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
                  step="0.01"
                  required
                />
              </div>

              {error && <p className="error-text">{error}</p>}

              <button className="primary-btn" type="submit" disabled={saving}>
                {saving ? "Updating..." : "Update Product"}
              </button>
            </form>
          )}
        </div>
      </div>
    </>
  );
};

export default EditProductPage;