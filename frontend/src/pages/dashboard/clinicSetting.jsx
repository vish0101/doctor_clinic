import React, { useState, useEffect } from "react";
import { Card, CardHeader, CardBody, Typography, Input, Button } from "@material-tailwind/react";

export function ClinicSettings({ setting, onSave }) {
  const [isEditing, setIsEditing] = useState(false);
  const [formData, setFormData] = useState({
    clinicStartTime: "",
    clinicEndTime: "",
    slotDurationMinutes: "",
    advanceBookingDays: "",
  });

  useEffect(() => {
    if (setting) {
      setFormData({
        clinicStartTime: setting.clinicStartTime?.slice(0, 5) || "",
        clinicEndTime: setting.clinicEndTime?.slice(0, 5) || "",
        slotDurationMinutes: setting.slotDurationMinutes || "",
        advanceBookingDays: setting.advanceBookingDays || "",
      });
    }
  }, [setting]);

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    onSave(formData);
    setIsEditing(false);
  };

  return (
    <Card className="shadow-lg">
      <CardHeader variant="gradient" color="blue" className="flex justify-between items-center p-4">
        <Typography variant="h6" color="white">Clinic Settings</Typography>
        <Button size="sm" color="white" variant="text" onClick={() => setIsEditing(!isEditing)}>
          {isEditing ? "Cancel" : "Edit Settings"}
        </Button>
      </CardHeader>
      <CardBody>
        {isEditing ? (
          <form onSubmit={handleSubmit} className="space-y-4">
            <div className="grid grid-cols-1 gap-4">
              <Input type="time" label="Clinic Start Time" name="clinicStartTime" value={formData.clinicStartTime} onChange={handleInputChange} required />
              <Input type="time" label="Clinic End Time" name="clinicEndTime" value={formData.clinicEndTime} onChange={handleInputChange} required />
              <Input type="number" label="Slot Duration (minutes)" name="slotDurationMinutes" value={formData.slotDurationMinutes} onChange={handleInputChange} min={10} max={240} required />
              <Input type="number" label="Advance Booking Days" name="advanceBookingDays" value={formData.advanceBookingDays} onChange={handleInputChange} min={1} max={180} required />
            </div>
            <Button type="submit" color="blue">Save Changes</Button>
          </form>
        ) : (
          <div className="space-y-4">
            <div className="border rounded p-4">
              <Typography variant="small" className="text-gray-500">Clinic Hours</Typography>
              <Typography className="mt-1"><strong>Start:</strong> {setting.clinicStartTime}</Typography>
              <Typography><strong>End:</strong> {setting.clinicEndTime}</Typography>
            </div>
            <div className="border rounded p-4">
              <Typography variant="small" className="text-gray-500">Appointment Settings</Typography>
              <Typography className="mt-1"><strong>Slot Duration:</strong> {setting.slotDurationMinutes} minutes</Typography>
              <Typography><strong>Advance Booking:</strong> {setting.advanceBookingDays} days</Typography>
            </div>
          </div>
        )}
      </CardBody>
    </Card>
  );
}

export default ClinicSettings;
