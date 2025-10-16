import React, { useState, useEffect } from "react";
import apiClient from "@/api/axios";
import { Card, CardHeader, CardBody, Typography, Button, Input } from "@material-tailwind/react";

export default function DoctorVacations() {
  const [vacations, setVacations] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [formData, setFormData] = useState({ startDate: "", endDate: "", reason: "" });

  const fetchVacations = async () => {
    try {
      const res = await apiClient.get("/doctor/vacations");
      setVacations(res.data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { fetchVacations(); }, []);

  const handleInputChange = (e) => setFormData({ ...formData, [e.target.name]: e.target.value });

  const handleAddVacation = async () => {
  try {
    // 1️⃣ Check for conflict first
    const conflictRes = await apiClient.post("/doctor/settings/check-conflict", {
      vacationStart: formData.startDate,
      vacationEnd: formData.endDate
    });
    console.log(conflictRes.data.conflict);
    if (conflictRes.data.conflict) {
      const proceed = window.confirm(
        "This vacation overlaps with existing appointments. Do you want to continue?"
      );
      if (!proceed) return; // Stop if user cancels
    }

    // 2️⃣ Proceed to add vacation
    await apiClient.post("/doctor/vacations", formData);
    setFormData({ startDate: "", endDate: "", reason: "" });
    setShowForm(false);
    fetchVacations();
  } catch (err) {
    console.error(err);
    alert("Error adding vacation");
  }
};


  const handleDeleteVacation = async (id) => {
    if (!window.confirm("Are you sure?")) return;
    await apiClient.delete(`/doctor/vacations/${id}`);
    fetchVacations();
  };

  return (
    <Card className="shadow-lg">
      <CardHeader variant="gradient" color="purple" className="flex justify-between items-center p-4">
        <Typography variant="h6" color="white">Doctor Vacations</Typography>
        <Button size="sm" color="white" variant="text" onClick={() => setShowForm(!showForm)}>
          {showForm ? "Cancel" : "Add Vacation"}
        </Button>
      </CardHeader>
      <CardBody>
        {showForm && (
          <div className="space-y-3 mb-4">
            <Input type="date" label="Start Date" name="startDate" value={formData.startDate} onChange={handleInputChange} />
            <Input type="date" label="End Date" name="endDate" value={formData.endDate} onChange={handleInputChange} />
            <Input type="text" label="Reason (Optional)" name="reason" value={formData.reason} onChange={handleInputChange} />
            <Button color="purple" onClick={handleAddVacation}>Save</Button>
          </div>
        )}
        {loading ? (
          <Typography>Loading vacations...</Typography>
        ) : vacations.length === 0 ? (
          <Typography>No vacations found.</Typography>
        ) : (
          <table className="w-full table-auto border-collapse border border-gray-200">
            <thead className="bg-gray-100">
              <tr>
                <th className="border px-2 py-1">Start</th>
                <th className="border px-2 py-1">End</th>
                <th className="border px-2 py-1">Reason</th>
                <th className="border px-2 py-1">Actions</th>
              </tr>
            </thead>
            <tbody>
              {vacations.map(v => (
                <tr key={v.id} className="hover:bg-gray-50">
                  <td className="border px-2 py-1">{new Date(v.startDate).toLocaleDateString()}</td>
                  <td className="border px-2 py-1">{new Date(v.endDate).toLocaleDateString()}</td>
                  <td className="border px-2 py-1">{v.reason || "-"}</td>
                  <td className="border px-2 py-1">
                    <Button size="sm" color="red" variant="text" onClick={() => handleDeleteVacation(v.id)}>Delete</Button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </CardBody>
    </Card>
  );
}
