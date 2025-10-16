import { Routes, Route } from "react-router-dom";
import { Dashboard, Auth } from "@/layouts";
import { AuthProvider } from "./context/AuthContext.jsx";
import { SignIn, SignUp } from "./pages/auth/index.js";
import { ProtectedRoute } from "./ProtectedRoute.jsx";
import { AppointmentList } from "./pages/dashboard/index.js";

function App() {
  return (
    <AuthProvider>
      <Routes>
        {/* Public Routes */}
        <Route path="/" element={<SignIn />} />
        <Route path="/auth/*" element={<Auth />} />
        <Route path="*" element={<SignIn />} />
        <Route path="/auth/sign-in" element={<SignIn />} />
        <Route path="/auth/sign-up" element={<SignUp />} />
        {/* <Route path="/dashboard/apointmentList" element={<AppointmentList />} /> */}

        {/* Dashboard Layout */}
        <Route
          path="/dashboard/*"
          element={
            <ProtectedRoute allowedRoles={["Patient", "Doctor"]}>
              <Dashboard />
            </ProtectedRoute>
          }
        />
      </Routes>
    </AuthProvider>
  );
}

export default App;
