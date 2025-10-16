import React, { useEffect, useState } from "react";
import ClinicSettings from "./clinicSetting";
import DoctorVacations from "./doctorVacations";
import apiClient from "@/api/axios";
import { Typography } from "@material-tailwind/react";
import Swal from "sweetalert2";

export function DoctorSettingsPage() {
  const [setting, setSetting] = useState(null);
  const [loading, setLoading] = useState(true);

  const fetchSetting = async () => {
    setLoading(true);
    try {
      const res = await apiClient.get("/doctor/settings");
      setSetting(res.data);
    } catch (err) {
      console.error(err);
      Swal.fire({
        icon: "error",
        title: "Error",
        text: "Failed to load settings",
      });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchSetting();
  }, []);

  const handleSaveSettings = async (data) => {
    try {
      // 1️⃣ Check for conflict first
      const conflictRes = await apiClient.post("/doctor/settings/check-conflict", {
        clinicStartTime: data.clinicStartTime + ":00",
        clinicEndTime: data.clinicEndTime + ":00",
        advanceBookingDays: parseInt(data.advanceBookingDays, 10),
      });

      // 2️⃣ If conflict exists — show SweetAlert confirmation
      if (conflictRes.data.conflict) {
        const result = await Swal.fire({
          title: "Possible Conflict Detected",
          text: "Changing clinic settings may conflict with existing appointments. Do you want to continue?",
          icon: "warning",
          showCancelButton: true,
          confirmButtonText: "Yes, continue",
          cancelButtonText: "Cancel",
        });

        if (!result.isConfirmed) {
          Swal.fire("Cancelled", "Settings were not changed.", "info");
          return;
        }
      }

      // 3️⃣ Proceed to update settings
      await apiClient.put("/doctor/settings", {
        ...data,
        clinicStartTime: data.clinicStartTime + ":00",
        clinicEndTime: data.clinicEndTime + ":00",
        slotDurationMinutes: parseInt(data.slotDurationMinutes, 10),
        advanceBookingDays: parseInt(data.advanceBookingDays, 10),
      });

      await Swal.fire({
        icon: "success",
        title: "Settings Updated",
        text: "Your clinic settings have been successfully saved!",
        timer: 2000,
        showConfirmButton: false,
      });

      fetchSetting();
    } catch (err) {
      console.error(err);
      Swal.fire({
        icon: "error",
        title: "Update Failed",
        text: "There was an error updating the settings. Please try again.",
      });
    }
  };

  if (loading) return <Typography>Loading...</Typography>;

  return (
    <div className="container mx-auto mt-6">
      <Typography variant="h4" className="mb-4">
        Doctor Settings
      </Typography>
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6 container mx-auto mt-8">
        <ClinicSettings
          setting={setting}
          loading={loading}
          onSave={handleSaveSettings}
        />
        <DoctorVacations />
      </div>
    </div>
  );
}

export default DoctorSettingsPage;
