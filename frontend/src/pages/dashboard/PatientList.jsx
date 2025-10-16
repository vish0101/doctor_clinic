import React, { useEffect, useState } from "react";
import { useAuth } from "../../context/AuthContext";
import apiClient from "@/api/axios";
import Swal from "sweetalert2";
import {
  Card,
  CardHeader,
  CardBody,
  Typography,
  Avatar,
  Chip,
  Dialog,
  DialogHeader,
  DialogBody,
  DialogFooter,
  Button,
} from "@material-tailwind/react";

export default function Patient() {
  const { loading: authLoading, accessToken } = useAuth();
  const [patients, setPatients] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");
  const [selectedPatient, setSelectedPatient] = useState(null);
  const [open, setOpen] = useState(false);

  // 🔹 Fetch patients
  useEffect(() => {
    if (!authLoading && accessToken) {
      const fetchPatients = async () => {
        setLoading(true);
        setError("");
        try {
          const response = await apiClient.get("/doctor/patients");
          setPatients(response.data);
        } catch (err) {
          setError("Failed to load patients");
        } finally {
          setLoading(false);
        }
      };
      fetchPatients();
    }
  }, [authLoading, accessToken]);

  // 🔹 Block / Unblock with SweetAlert2
  const handleBlockToggle = async (patient) => {
    const action = patient.isBlocked ? "Unblock" : "Block";

    const result = await Swal.fire({
      title: `${action} Patient`,
      text: `Are you sure you want to ${action.toLowerCase()} ${patient.firstName} ${patient.lastName}?`,
      icon: "warning",
      showCancelButton: true,
      confirmButtonColor: patient.isBlocked ? "#3085d6" : "#d33",
      cancelButtonColor: "#6c757d",
      confirmButtonText: `Yes, ${action.toLowerCase()}!`,
    });

    if (result.isConfirmed) {
      try {
        await apiClient.put(`/doctor/patients/${patient.userId}/block_unblock`);
        setPatients((prev) =>
          prev.map((p) =>
            p.id === patient.id ? { ...p, isBlocked: !p.isBlocked } : p
          )
        );

        // ✅ Sweet success toast
        Swal.fire({
          toast: true,
          position: "top-end",
          icon: "success",
          title: `Patient ${action.toLowerCase()}ed successfully`,
          showConfirmButton: false,
          timer: 1500,
          timerProgressBar: true,
        });
      } catch (err) {
        Swal.fire({
          icon: "error",
          title: "Action Failed",
          text: "Failed to update block status. Please try again.",
        });
      }
    }
  };

  // 🔹 Open Patient Details
  const handleProfileClick = (patient) => {
    setSelectedPatient(patient);
    setOpen(true);
  };

  const handleClose = () => {
    setOpen(false);
    setSelectedPatient(null);
  };

  // 🔹 Search filter
  const filteredPatients = patients.filter((row) => {
    if (!row) return false;
    const fullName = `${row.firstName || ""} ${row.lastName || ""}`.toLowerCase();
    const email = (row.email || "").toLowerCase();
    const blockStatus = row.isBlocked ? "blocked" : "unblocked";
    const searchTerm = search.toLowerCase();
    return (
      fullName.includes(searchTerm) ||
      email.includes(searchTerm) ||
      blockStatus.includes(searchTerm)
    );
  });

  return (
    <div className="p-6">
      <Card>
        <CardHeader
          variant="gradient"
          color="gray"
          className="mb-4 p-6 flex justify-between items-center"
        >
          <Typography variant="h6" color="white">
            Patient List
          </Typography>
          <input
            type="text"
            placeholder="Search by name, email, block..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="p-2 rounded border border-gray-300"
          />
        </CardHeader>

        <CardBody className="overflow-x-auto px-0 pt-0 pb-2">
          {error && <Typography color="red">{error}</Typography>}
          <table className="w-full min-w-[640px] table-auto">
            <thead>
              <tr>
                {["#", "Profile", "Full Name", "Email", "Gender", "Blocked"].map((el) => (
                  <th
                    key={el}
                    className="border-b border-blue-gray-50 py-3 px-5 text-left"
                  >
                    <Typography
                      variant="small"
                      className="text-[11px] font-bold uppercase text-blue-gray-400"
                    >
                      {el}
                    </Typography>
                  </th>
                ))}
              </tr>
            </thead>
            <tbody>
              {loading ? (
                <tr>
                  <td colSpan={6} className="text-center py-4">
                    Loading...
                  </td>
                </tr>
              ) : filteredPatients.length === 0 ? (
                <tr>
                  <td colSpan={6} className="text-center py-4">
                    No patients found.
                  </td>
                </tr>
              ) : (
                filteredPatients.map((patient, idx) => (
                  <tr key={patient.id}>
                    <td className="py-3 px-5">{idx + 1}</td>
                    <td
                      className="py-3 px-5 cursor-pointer"
                      onClick={() => handleProfileClick(patient)}
                    >
                      {patient.profilePictureUrl ? (
                        <Avatar
                          src={`https://localhost:7219${patient.profilePictureUrl}`}
                          alt="Profile"
                          size="sm"
                          variant="rounded"
                        />
                      ) : (
                        "-"
                      )}
                    </td>
                    <td className="py-3 px-5">
                      <Typography
                        variant="small"
                        color="blue-gray"
                        className="font-semibold"
                      >
                        {`${patient.firstName || ""} ${patient.lastName || ""}`}
                      </Typography>
                    </td>
                    <td className="py-3 px-5">{patient.email}</td>
                    <td className="py-3 px-5">{patient.gender}</td>
                    <td className="py-3 px-5">
                      <Chip
                        variant="gradient"
                        color={patient.isBlocked ? "red" : "green"}
                        value={patient.isBlocked ? "Blocked" : "Active"}
                        className="cursor-pointer"
                        onClick={() => handleBlockToggle(patient)}
                      />
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </CardBody>
      </Card>

      {/* 👇 Patient Detail Popup */}
      <Dialog open={open} handler={handleClose} size="sm">
        <DialogHeader>Patient Details</DialogHeader>
        <DialogBody divider>
          {selectedPatient ? (
            <div className="flex flex-col items-center space-y-4">
              {selectedPatient.profilePictureUrl && (
                <Avatar
                  src={`https://localhost:7219${selectedPatient.profilePictureUrl}`}
                  alt="Profile"
                  size="xl"
                  variant="rounded"
                />
              )}
              <div className="w-full space-y-2 text-center">
                <Typography variant="h6">
                  {selectedPatient.firstName} {selectedPatient.lastName}
                </Typography>
                <Typography variant="small" color="blue-gray">
                  <strong>Email:</strong> {selectedPatient.email}
                </Typography>
                <Typography variant="small" color="blue-gray">
                  <strong>Phone:</strong> {selectedPatient.phoneNumber || "N/A"}
                </Typography>
                <Typography variant="small" color="blue-gray">
                  <strong>Gender:</strong> {selectedPatient.gender || "N/A"}
                </Typography>
                <Typography variant="small" color="blue-gray">
                  <strong>Illness History:</strong>{" "}
                  {selectedPatient.illnessHistory || "Not provided"}
                </Typography>
                <div className="mt-2">
                  <Chip
                    variant="gradient"
                    color={selectedPatient.isBlocked ? "red" : "green"}
                    value={selectedPatient.isBlocked ? "Blocked" : "Active"}
                  />
                </div>
              </div>
            </div>
          ) : (
            <Typography>Loading details...</Typography>
          )}
        </DialogBody>
        <DialogFooter>
          <Button variant="text" color="red" onClick={handleClose}>
            Close
          </Button>
        </DialogFooter>
      </Dialog>
    </div>
  );
}
