// src/components/AppointmentList.jsx
import React, { useState, useEffect } from "react";
import {
  Card,
  CardHeader,
  CardBody,
  Typography,
  Select,
  Option,
  Input,
  Dialog,
  DialogHeader,
  DialogBody,
  DialogFooter,
  Button,
} from "@material-tailwind/react";
import Calendar from "react-calendar";
import apiClient from "@/api/axios";
import { useAuth } from "@/context/AuthContext";
import "react-calendar/dist/Calendar.css";

const BookingStatusOptions = [
  { value: "Pending", label: "Pending" },
  { value: "Confirmed", label: "Confirmed" },
  { value: "Rejected", label: "Rejected" },
  { value: "Cancelled", label: "Cancelled" },
  { value: "Completed", label: "Completed" },
];

const AppointmentList = () => {
  const { role } = useAuth();
  const [appointments, setAppointments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [selectedStatus, setSelectedStatus] = useState("");
  const [filterMode, setFilterMode] = useState(false);
  const [searchName, setSearchName] = useState("");
  const [showToday, setShowToday] = useState(false);
  const [calendarDate, setCalendarDate] = useState(null);
  const [modalIsOpen, setModalIsOpen] = useState(false);
  const [viewMode, setViewMode] = useState("list");

  useEffect(() => {
    const fetchAppointments = async () => {
      setLoading(true);
      try {
        const response = await apiClient.get("/bookings");
        setAppointments(response.data || []);
      } catch (err) {
        console.error(err);
        setError(err.response?.data?.message || "Failed to fetch appointments.");
      } finally {
        setLoading(false);
      }
    };
    fetchAppointments();
  }, []);

  const handleStatusChange = async (bookingId, newStatus) => {
    try {
      await apiClient.patch(`/bookings/${bookingId}/status`, { status: newStatus });
      setAppointments((prev) =>
        prev.map((a) => (a.id === bookingId ? { ...a, status: newStatus } : a))
      );
    } catch (err) {
      console.error("Failed to update status", err);
      alert("Failed to update status.");
    }
  };

  const filterByName = (rows, name) =>
    name ? rows.filter((row) => row.patientName?.toLowerCase().includes(name.toLowerCase())) : rows;

  const filterBySelectedStatus = (rows, status) =>
    status ? rows.filter((row) => row.status === status) : rows;

  const sortBySelectedStatus = (rows, status) => {
    if (!status) return rows;
    const matching = rows.filter((row) => row.status === status);
    const others = rows.filter((row) => row.status !== status);
    return [...matching, ...others];
  };

  const filterByToday = (rows, showToday) => {
    if (!showToday) return rows;
    const today = new Date();
    return rows.filter((row) => {
      const apptDate = new Date(row.appointmentDateTime);
      return (
        apptDate.getFullYear() === today.getFullYear() &&
        apptDate.getMonth() === today.getMonth() &&
        apptDate.getDate() === today.getDate()
      );
    });
  };

  const handleCalendarChange = (date) => {
    setCalendarDate(date);
    setModalIsOpen(true);
  };

  const closeModal = () => {
    setModalIsOpen(false);
    setCalendarDate(null);
  };

  const appointmentsOnSelectedDate = appointments.filter((row) => {
    if (!calendarDate) return false;
    const apptDate = new Date(row.appointmentDateTime);
    return (
      apptDate.getFullYear() === calendarDate.getFullYear() &&
      apptDate.getMonth() === calendarDate.getMonth() &&
      apptDate.getDate() === calendarDate.getDate()
    );
  });

  const filteredAppointments = filterByName(
    filterByToday(
      filterMode
        ? filterBySelectedStatus(appointments, selectedStatus)
        : sortBySelectedStatus(appointments, selectedStatus),
      showToday
    ),
    searchName
  );

  return (
    <div className="container my-5">
      {error && <div className="text-red-500 mb-3">{error}</div>}

      {/* View Mode Toggle */}
      <div className="mb-3 flex gap-2">
        <Button size="sm" color={viewMode === "list" ? "blue" : "gray"} onClick={() => setViewMode("list")}>
          List View
        </Button>
        <Button size="sm" color={viewMode === "calendar" ? "blue" : "gray"} onClick={() => setViewMode("calendar")}>
          Calendar View
        </Button>
      </div>

      {/* Filters */}
      {viewMode === "list" && (
        <div className="relative min-w-[120px] mb-8 flex items-center gap-6 flex-nowrap">
          <Select
            label={filterMode ? "Filter by Booking Status" : "Sort by Booking Status"}
            value={selectedStatus}
            onChange={(val) => setSelectedStatus(val)}
          >
            <Option value="">All</Option>
            {BookingStatusOptions.map((opt) => (
              <Option key={opt.value} value={opt.value}>
                {opt.label}
              </Option>
            ))}
          </Select>

          <label className="flex items-center gap-1">
            <input
              type="checkbox"
              checked={filterMode}
              onChange={(e) => setFilterMode(e.target.checked)}
            />
            Filter
          </label>

          <Input
            label="Search by patient name"
            value={searchName}
            onChange={(e) => setSearchName(e.target.value)}
            className="min-w-[150px]"
          />

          <label className="flex items-center gap-1">
            <input
              type="checkbox"
              checked={showToday}
              onChange={(e) => setShowToday(e.target.checked)}
            />
            today's appointments
          </label>
        </div>
      )}

      {/* List View */}
      {viewMode === "list" && (
        <Card>
          <CardHeader color="gray" className="p-4">
            <Typography variant="h6" color="white">
              Appointments
            </Typography>
          </CardHeader>
          <CardBody className="overflow-x-auto p-4">
            {loading ? (
              <Typography>Loading...</Typography>
            ) : filteredAppointments.length === 0 ? (
              <Typography>No data available.</Typography>
            ) : (
              <table className="w-full table-auto">
                <thead>
                  <tr>
                    {["Patient Name", "Reason", "Appointment Date", "Appointment Time", "Status"].map((head) => (
                      <th
                        key={head}
                        className="border-b py-2 px-3 text-left text-xs font-bold text-gray-400 uppercase"
                      >
                        {head}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {filteredAppointments.map((appt) => (
                    <tr key={appt.id} className="hover:bg-gray-50">
                      {/* Plain Name (no click) */}
                      <td className="py-2 px-3 whitespace-nowrap overflow-hidden text-ellipsis">
                        {appt.patientName || "-"}
                      </td>
                      <td className="py-2 px-3">{appt.reason}</td>
                      <td className="py-2 px-3">
                        {new Date(appt.appointmentDateTime).toLocaleDateString()}
                      </td>
                      <td className="py-2 px-3">
                        {new Date(appt.appointmentDateTime).toLocaleTimeString([], {
                          hour: "2-digit",
                          minute: "2-digit",
                        })}
                      </td>
                      <td className="py-2 px-3">
                        <select
                          value={appt.status}
                          onChange={(e) => handleStatusChange(appt.id, e.target.value)}
                          disabled={
                            (role === "Patient" && appt.status !== "Pending") ||
                            (role === "Doctor" &&
                              !(
                                appt.status === "Pending" ||
                                appt.status === "Confirmed"
                              ))
                          }
                          className={`border rounded px-2 py-1 font-medium ${appt.status === "Completed"
                              ? "bg-green-100 text-green-800"
                              : appt.status === "Pending"
                                ? "bg-yellow-100 text-yellow-800"
                                : appt.status === "Cancelled" || appt.status === "Rejected"
                                  ? "bg-red-100 text-red-800"
                                  : "bg-blue-100 text-blue-800"
                            } ${(role === "Patient" && appt.status !== "Pending") ||
                              (role === "Doctor" && !(appt.status === "Pending" || appt.status === "Confirmed"))
                              ? "opacity-70 cursor-not-allowed"
                              : ""
                            }`}
                        >
                          <option value={appt.status}>{appt.status}</option>
                          {role === "Doctor" && appt.status === "Pending" && ["Confirmed", "Rejected"].map((s) => (
                            <option key={s} value={s}>{s}</option>
                          ))}
                          {role === "Doctor" && appt.status === "Confirmed" && ["Completed"].map((s) => (
                            <option key={s} value={s}>{s}</option>
                          ))}
                          {role === "Patient" && appt.status === "Pending" && <option value="Cancelled">Cancelled</option>}
                        </select>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </CardBody>
        </Card>
      )}

      {/* Calendar View */}
      {viewMode === "calendar" && (
        <div className="flex justify-center items-center my-8">
          <div className="w-full max-w-[1200px] aspect-[12/5]">
            <Calendar
              onClickDay={handleCalendarChange}
              className="!w-full !h-full border rounded-2xl shadow-lg p-4 text-base calendar-grid"
              tileContent={({ date, view }) => {
                if (view === "month") {
                  const bookingsOnDay = appointments.filter((appt) => {
                    const apptDate = new Date(appt.appointmentDateTime);
                    return (
                      apptDate.getFullYear() === date.getFullYear() &&
                      apptDate.getMonth() === date.getMonth() &&
                      apptDate.getDate() === date.getDate()
                    );
                  });
                  if (bookingsOnDay.length === 0) return null;
                  const statusColors = {
                    Completed: "bg-green-500",
                    Pending: "bg-yellow-400",
                    Rejected: "bg-red-500",
                    Cancelled: "bg-red-500",
                    Confirmed: "bg-blue-500",
                  };
                  const uniqueStatuses = [...new Set(bookingsOnDay.map((b) => b.status))];
                  return (
                    <div className="mt-1 flex justify-center gap-1">
                      {uniqueStatuses.map((status) => (
                        <span key={status} className={`w-2 h-2 rounded-full ${statusColors[status]}`}></span>
                      ))}
                    </div>
                  );
                }
              }}
            />
          </div>
        </div>
      )}

      {/* Date Modal */}
      <Dialog open={modalIsOpen} handler={closeModal} size="lg">
        <DialogHeader>
          Appointments on {calendarDate?.toLocaleDateString()}
        </DialogHeader>
        <DialogBody divider>
          {appointmentsOnSelectedDate.length === 0 ? (
            <Typography>No appointments on this date.</Typography>
          ) : (
            <table className="w-full table-auto">
              <thead>
                <tr>
                  {["Patient Name", "Reason", "Appointment Date", "Appointment Time", "Status"].map(
                    (head) => (
                      <th
                        key={head}
                        className="border-b py-2 px-3 text-left text-xs font-bold text-gray-400 uppercase"
                      >
                        {head}
                      </th>
                    )
                  )}
                </tr>
              </thead>
              <tbody>
                {appointmentsOnSelectedDate.map((appt) => (
                  <tr key={appt.id} className="hover:bg-gray-50">
                    <td className="py-2 px-3">{appt.patientName || "-"}</td>
                    <td className="py-2 px-3">{appt.reason}</td>
                    <td className="py-2 px-3">{new Date(appt.appointmentDateTime).toLocaleDateString()}</td>
                    <td className="py-2 px-3">
                      {new Date(appt.appointmentDateTime).toLocaleTimeString([], { hour: "2-digit", minute: "2-digit" })}
                    </td>
                    <td className="py-2 px-3">
                      <select
                        value={appt.status}
                        onChange={(e) => handleStatusChange(appt.id, e.target.value)}
                        disabled={
                          (role === "Patient" && appt.status !== "Pending") ||
                          (role === "Doctor" &&
                            !(appt.status === "Pending" || appt.status === "Confirmed"))
                        }
                        className={`border rounded px-2 py-1 font-medium ${appt.status === "Completed"
                          ? "bg-green-100 text-green-800"
                          : appt.status === "Pending"
                            ? "bg-yellow-100 text-yellow-800"
                            : appt.status === "Cancelled" || appt.status === "Rejected"
                              ? "bg-red-100 text-red-800"
                              : "bg-blue-100 text-blue-800"
                          } ${(role === "Patient" && appt.status !== "Pending") ||
                            (role === "Doctor" && !(appt.status === "Pending" || appt.status === "Confirmed"))
                            ? "opacity-70 cursor-not-allowed"
                            : ""
                          }`}
                      >
                        <option value={appt.status}>{appt.status}</option>
                        {role === "Doctor" && appt.status === "Pending" && ["Confirmed", "Rejected"].map((s) => (
                          <option key={s} value={s}>{s}</option>
                        ))}
                        {role === "Doctor" && appt.status === "Confirmed" && ["Completed"].map((s) => (
                          <option key={s} value={s}>{s}</option>
                        ))}
                        {role === "Patient" && appt.status === "Pending" && <option value="Cancelled">Cancelled</option>}
                      </select>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </DialogBody>
        <DialogFooter>
          <Button variant="text" color="gray" onClick={closeModal}>
            Close
          </Button>
        </DialogFooter>
      </Dialog>
    </div>
  );
};

export default AppointmentList;
