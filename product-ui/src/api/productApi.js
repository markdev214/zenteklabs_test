import axiosClient from "./axiosClient";

export const loginApi = async (payload) => {
  const response = await axiosClient.post("/api/auth/login", payload);
  return response.data;
};

export const getProductsApi = async () => {
  const response = await axiosClient.get("/api/products");
  return response.data;
};

export const getProductByIdApi = async (id) => {
  const response = await axiosClient.get(`/api/products/${id}`);
  return response.data;
};

export const getProductsByColourApi = async (colour) => {
  const response = await axiosClient.get(`/api/products/by-colour/${colour}`);
  return response.data;
};

export const createProductApi = async (payload) => {
  const response = await axiosClient.post("/api/products", payload);
  return response.data;
};

export const updateProductApi = async (id, payload) => {
  const response = await axiosClient.put(`/api/products/${id}`, payload);
  return response.data;
};

export const deleteProductApi = async (id) => {
  const response = await axiosClient.delete(`/api/products/${id}`);
  return response.data;
};