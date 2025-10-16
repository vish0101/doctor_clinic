import axios from "axios";

// Create an Axios instance
const apiClient = axios.create({
  baseURL: "https://localhost:7219/api",
  headers: {
    "Content-Type": "application/json",
  },
});

// Get initial token if exists
const token = localStorage.getItem("accessToken");
if (token) {
  apiClient.defaults.headers.common["Authorization"] = `Bearer ${token}`;
}

export default apiClient;