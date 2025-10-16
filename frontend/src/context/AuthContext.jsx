import { createContext, useState, useEffect, useContext, useCallback } from "react";
import apiClient from "../api/axios";
import { jwtDecode } from "jwt-decode";

export const AuthContext = createContext(null);

// ✅ Decode user from JWT
function getUserFromToken(token) {
  if (!token) return null;
  try {
    const decoded = jwtDecode(token);
    const now = Math.floor(Date.now() / 1000);
    if (decoded.exp && decoded.exp < now) return null;

    return {
      id: decoded.sub || decoded.userId || null,
      email: decoded.email || decoded.Email || null,
      role:
        decoded.role ||
        decoded.Roles ||
        decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ||
        null,
      exp: decoded.exp,
    };
  } catch (err) {
    console.error("JWT decode error:", err);
    return null;
  }
}

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [accessToken, setAccessToken] = useState(null);
  const [refreshToken, setRefreshToken] = useState(null);
  const [loading, setLoading] = useState(true);

  // ✅ Clear everything
  const clearAuth = useCallback(() => {
    localStorage.removeItem("accessToken");
    localStorage.removeItem("refreshToken");
    setAccessToken(null);
    setRefreshToken(null);
    setUser(null);
  }, []);

  // ✅ Refresh token
  const refreshAccessToken = useCallback(async () => {
    try {
      const storedRefresh = localStorage.getItem("refreshToken");
      if (!storedRefresh) throw new Error("No refresh token");

      const res = await apiClient.post("/auth/refresh-token", { refreshToken: storedRefresh });
      const { token: newAccess, refreshToken: newRefresh } = res.data;

      localStorage.setItem("accessToken", newAccess);
      localStorage.setItem("refreshToken", newRefresh);

      const decoded = getUserFromToken(newAccess);
      setAccessToken(newAccess);
      setRefreshToken(newRefresh);
      setUser(decoded);

      return newAccess;
    } catch (err) {
      clearAuth();
      throw err;
    }
  }, [clearAuth]);

  // ✅ On mount: restore tokens
  useEffect(() => {
    const init = async () => {
      const savedAccess = localStorage.getItem("accessToken");
      const savedRefresh = localStorage.getItem("refreshToken");

      if (!savedAccess || !savedRefresh) {
        clearAuth();
        setLoading(false);
        return;
      }

      const decoded = getUserFromToken(savedAccess);
      if (decoded) {
        setAccessToken(savedAccess);
        setRefreshToken(savedRefresh);
        setUser(decoded);
      } else {
        try {
          await refreshAccessToken();
        } catch {
          clearAuth();
        }
      }
      setLoading(false);
    };

    init();
  }, [refreshAccessToken, clearAuth]);

  //login
  const login = async (identifier, password) => {
    const res = await apiClient.post("/auth/login", { identifier, password });
    const { token, refreshToken: newRefresh } = res.data;

    if (!token) {
      // Return backend message for blocked or invalid login
      return { role: null, data: res.data, message: res.data.message };
    }

    localStorage.setItem("accessToken", token);
    localStorage.setItem("refreshToken", newRefresh);

    const decoded = getUserFromToken(token);
    setAccessToken(token);
    setRefreshToken(newRefresh);
    setUser(decoded);

    return { role: decoded.role, data: res.data, message: res.data.message };
  };

  // ✅ Register
  const register = async (formData) => {
    console.log("FormData contents:");
    for (let [key, value] of formData.entries()) {
      console.log(key, value);
    }
    const res = await apiClient.post("/auth/register", formData, {
      headers: { "Content-Type": "multipart/form-data" },
    });

    const { token, refreshToken: newRefresh } = res.data;
    localStorage.setItem("accessToken", token);
    localStorage.setItem("refreshToken", newRefresh);

    const decoded = getUserFromToken(token);
    setAccessToken(token);
    setRefreshToken(newRefresh);
    setUser(decoded);

    return decoded;
  };

  // ✅ Logout
  const logout = () => {
    clearAuth();
  };

  // ✅ Axios interceptors
  useEffect(() => {
    // Request: always attach token
    const reqInterceptor = apiClient.interceptors.request.use(
      (config) => {
        const token = localStorage.getItem("accessToken");
        if (token) config.headers.Authorization = `Bearer ${token}`;
        return config;
      },
      (err) => Promise.reject(err)
    );

    // Response: auto-refresh on 401
    const resInterceptor = apiClient.interceptors.response.use(
      (res) => res,
      async (error) => {
        const original = error.config;
        if (
          error.response?.status === 401 &&
          !original._retry &&
          original.url !== "/auth/refresh-token"
        ) {
          original._retry = true;
          try {
            const newToken = await refreshAccessToken();
            original.headers.Authorization = `Bearer ${newToken}`;
            return apiClient(original);
          } catch (err) {
            clearAuth();
            return Promise.reject(err);
          }
        }
        return Promise.reject(error);
      }
    );

    return () => {
      apiClient.interceptors.request.eject(reqInterceptor);
      apiClient.interceptors.response.eject(resInterceptor);
    };
  }, [refreshAccessToken, clearAuth]);

  return (
    <AuthContext.Provider
      value={{
        user,
        role: user?.role || null,
        accessToken,
        refreshToken,
        loading,
        login,
        register,
        logout,
        refreshAccessToken,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

// ✅ Hook
export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used inside AuthProvider");
  return ctx;
}
