import React, { useEffect, useState } from "react";
import {
  Dialog,
  DialogHeader,
  DialogBody,
  DialogFooter,
  Input,
  Button,
  Textarea,
  Select,
  Option,
  Typography,
} from "@material-tailwind/react";
import apiClient from "@/api/axios";

export default function EditPatientProfileDialog({
  open,
  onClose,
  profile,
  onProfileUpdated,
}) {
  const [formData, setFormData] = useState({
    firstName: "",
    lastName: "",
    email: "",
    phoneNumber: "",
    countryCode: "",
    dateOfBirth: "",
    gender: "",
    illnessHistory: "",
  });

  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  useEffect(() => {
    if (profile) {
      setFormData({
        firstName: profile.firstName || "",
        lastName: profile.lastName || "",
        email: profile.email || "",
        phoneNumber: profile.phoneNumber || "",
        countryCode: profile.countryCode || "",
        dateOfBirth: profile.dateOfBirth
          ? new Date(profile.dateOfBirth).toISOString().slice(0, 10)
          : "",
        gender: profile.gender || "Other",
        illnessHistory: profile.illnessHistory || "",
      });
    }
  }, [profile]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleGenderChange = (value) => {
    setFormData((prev) => ({ ...prev, gender: value }));
  };

  const handleSubmit = async () => {
    if (!formData.firstName || !formData.lastName || !formData.email) {
      setMessage("Please fill all required fields.");
      return;
    }

    setLoading(true);
    setMessage("");

    const payload = {
      firstName: formData.firstName,
      lastName: formData.lastName,
      email: formData.email,
      phoneNumber: formData.phoneNumber,
      countryCode: formData.countryCode,
      dateOfBirth: formData.dateOfBirth
        ? new Date(formData.dateOfBirth).toISOString()
        : null,
      gender: formData.gender,
      illnessHistory: formData.illnessHistory,
    };

    try {
      await apiClient.put("/patient/profile", payload, {
        headers: { "Content-Type": "application/json" },
      });

      setMessage("✅ Profile updated successfully!");

      // Immediately update parent component state
      onProfileUpdated(payload);

      setTimeout(() => {
        setMessage("");
        onClose();
      }, 1200);
    } catch (error) {
      console.error("Profile update failed:", error);
      setMessage(
        error.response?.data?.message || "❌ Failed to update profile"
      );
    } finally {
      setLoading(false);
    }
  };

  if (!profile) return null;

  return (
    <Dialog open={open} handler={onClose} size="sm" className="max-h-[90vh] flex flex-col">
      <DialogHeader>Edit Profile</DialogHeader>

      <DialogBody className="flex-1 overflow-y-auto space-y-4">
        {message && (
          <Typography
            variant="small"
            color={message.includes("✅") ? "green" : "red"}
            className="p-2 rounded bg-gray-50 text-center"
          >
            {message}
          </Typography>
        )}

        <div className="space-y-4">
          <Input label="First Name" name="firstName" value={formData.firstName} onChange={handleChange} />
          <Input label="Last Name" name="lastName" value={formData.lastName} onChange={handleChange} />
          <Input label="Email" name="email" type="email" value={formData.email} onChange={handleChange} />
          <Input label="Country Code" name="countryCode" value={formData.countryCode} onChange={handleChange} />
          <Input label="Phone Number" name="phoneNumber" value={formData.phoneNumber} onChange={handleChange} />
          <Input type="date" label="Date of Birth" name="dateOfBirth" value={formData.dateOfBirth} onChange={handleChange} />
          <Select label="Gender" value={formData.gender} onChange={handleGenderChange}>
            <Option value="Male">Male</Option>
            <Option value="Female">Female</Option>
            <Option value="Other">Other</Option>
          </Select>
          <Textarea label="Illness History" name="illnessHistory" value={formData.illnessHistory} onChange={handleChange} rows={3} />
        </div>
      </DialogBody>

      <DialogFooter className="flex justify-end gap-2 border-t border-blue-gray-50 mt-2 pt-3">
        <Button variant="outlined" color="blue-gray" onClick={onClose}>
          Cancel
        </Button>
        <Button color="blue" onClick={handleSubmit} disabled={loading}>
          {loading ? "Updating..." : "Update"}
        </Button>
      </DialogFooter>
    </Dialog>
  );
}
