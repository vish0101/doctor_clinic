import React from "react";
import { useNavigate } from "react-router-dom";
import { useAuth} from "@/context/AuthContext";
import apiClient from "@/api/axios";
import { Button } from "@material-tailwind/react";
import { ArrowRightOnRectangleIcon } from "@heroicons/react/24/outline";

export function SignOut() {
  const { logout, refreshToken } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    try {
      // Call backend to invalidate refresh token
      console.log("Refreshing token to logout:", refreshToken);
      await apiClient.post("/auth/logout", refreshToken);
    } catch (err) {
      console.error("Logout error:", err);
    } finally {
      logout();
      navigate("/",{ replace: true });
    }
  };

  return (
    <Button
      variant="gradient"
      color="red"
      size="sm"
      className="flex items-center gap-2"
      onClick={handleLogout}
    >
      <ArrowRightOnRectangleIcon className="h-4 w-4" />
      Logout
    </Button>
  );
}

export default SignOut;
