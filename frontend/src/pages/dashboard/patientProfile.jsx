import React, { useEffect, useState } from "react";
import {
  Card,
  CardBody,
  Avatar,
  Typography,
  Tabs,
  TabsHeader,
  Tab,
  Tooltip,
  Button,
  Spinner,
} from "@material-tailwind/react";
import {
  HomeIcon,
  ChatBubbleLeftEllipsisIcon,
  Cog6ToothIcon,
  PencilIcon,
} from "@heroicons/react/24/solid";
import { useParams } from "react-router-dom";
import apiClient from "@/api/axios";
import { useAuth } from "@/context/AuthContext";
import EditPatientProfileDialog from "./editProfile";

export function PatientProfile() {
  const { user } = useAuth();
  const params = useParams();
  const userId = params.userId || (user && user.id);

  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [openEditDialog, setOpenEditDialog] = useState(false);

  // Fetch patient profile
  useEffect(() => {
    if (!userId) return;

    async function fetchProfile() {
      setLoading(true);
      setError("");
      try {
        const response = await apiClient.get("patient/profile");
        setProfile(response.data);
      } catch (err) {
        console.error("Profile fetch error:", err);
        setError(err.response?.data?.Message || "Failed to load profile");
      } finally {
        setLoading(false);
      }
    }

    fetchProfile();
  }, [userId]);

  // Merge updated fields into profile without changing other UI fields
  const handleProfileUpdated = (updatedData) => {
    setProfile((prev) => ({
      ...prev,
      ...updatedData, // only merge updated fields
    }));
  };

  if (!userId)
    return (
      <div className="text-center text-red-500 py-12 text-lg">
        No user ID found.
      </div>
    );

  if (loading)
    return (
      <div className="flex justify-center items-center py-20">
        <Spinner className="h-10 w-10 text-blue-500" />
      </div>
    );

  if (error)
    return (
      <div className="text-center text-red-500 py-12 text-lg">{error}</div>
    );

  if (!profile)
    return (
      <div className="text-center py-12 text-blue-gray-600 text-lg">
        No profile data found.
      </div>
    );

  return (
    <>
      {/* Background Section */}
      <div className="relative mt-8 h-72 w-full overflow-hidden rounded-xl bg-[url('/img/background-image.png')] bg-cover bg-center">
        <div className="absolute inset-0 h-full w-full bg-gray-900/70" />
      </div>

      {/* Main Profile Card */}
      <Card className="mx-3 -mt-16 mb-6 lg:mx-4 border border-blue-gray-100 shadow-lg">
        <CardBody className="p-6">
          <div className="mb-10 flex items-center justify-between flex-wrap gap-6">
            {/* Avatar and Name */}
            <div className="flex items-center gap-6">
              <Avatar
                src={
                  profile.profilePictureUrl
                    ? `https://localhost:7219${profile.profilePictureUrl}`
                    : `https://ui-avatars.com/api/?name=${encodeURIComponent(
                        (profile.firstName || "") +
                          " " +
                          (profile.lastName || "")
                      )}`
                }
                alt="Profile"
                size="xl"
                variant="rounded"
                className="rounded-lg shadow-lg shadow-blue-gray-500/40"
              />
              <div>
                <Typography variant="h5" color="blue-gray" className="mb-1">
                  {profile.firstName} {profile.lastName}
                </Typography>
                <Typography
                  variant="small"
                  className="font-normal text-blue-gray-600"
                >
                  {profile.email}
                </Typography>
                <div className="mt-2">
                  <span
                    className={`inline-block px-3 py-1 text-sm font-semibold rounded-full ${
                      profile.isBlocked
                        ? "bg-red-100 text-red-700"
                        : "bg-green-100 text-green-700"
                    }`}
                  >
                    {profile.isBlocked ? "Blocked" : "Active"}
                  </span>
                </div>
              </div>
            </div>

            {/* Tabs Section */}
            <div className="w-80">
              <Tabs value="overview">
                <TabsHeader>
                  <Tab value="overview">
                    <HomeIcon className="-mt-1 mr-2 inline-block h-5 w-5" />
                    Overview
                  </Tab>
                  <Tab value="chat">
                    <ChatBubbleLeftEllipsisIcon className="-mt-0.5 mr-2 inline-block h-5 w-5" />
                    Chat
                  </Tab>
                  <Tab value="settings">
                    <Cog6ToothIcon className="-mt-1 mr-2 inline-block h-5 w-5" />
                    Settings
                  </Tab>
                </TabsHeader>
              </Tabs>
            </div>
          </div>

          {/* Profile Info Section */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-8 px-2">
            <div>
              <Typography
                variant="small"
                className="font-semibold uppercase text-blue-gray-400 mb-1"
              >
                Phone Number
              </Typography>
              <Typography color="blue-gray" className="text-lg font-medium">
                {profile.phoneNumber || "-"}
              </Typography>
            </div>
            <div>
              <Typography
                variant="small"
                className="font-semibold uppercase text-blue-gray-400 mb-1"
              >
                Date of Birth
              </Typography>
              <Typography color="blue-gray" className="text-lg font-medium">
                {profile.dateOfBirth
                  ? new Date(profile.dateOfBirth).toLocaleDateString()
                  : "-"}
              </Typography>
            </div>
            <div>
              <Typography
                variant="small"
                className="font-semibold uppercase text-blue-gray-400 mb-1"
              >
                Gender
              </Typography>
              <Typography color="blue-gray" className="text-lg font-medium">
                {profile.gender || "-"}
              </Typography>
            </div>
            <div>
              <Typography
                variant="small"
                className="font-semibold uppercase text-blue-gray-400 mb-1"
              >
                User ID
              </Typography>
              <Typography color="blue-gray" className="text-lg font-medium">
                {profile.userId}
              </Typography>
            </div>
            <div className="md:col-span-2">
              <Typography
                variant="small"
                className="font-semibold uppercase text-blue-gray-400 mb-1"
              >
                Illness History
              </Typography>
              <Typography
                color="blue-gray"
                className="text-base whitespace-pre-line"
              >
                {profile.illnessHistory || "-"}
              </Typography>
            </div>
          </div>

          {/* Footer */}
          <div className="flex justify-between items-center mt-10">
            <Typography
              variant="small"
              color="blue-gray"
              className="font-medium"
            >
              Patient ID:{" "}
              <span className="text-blue-500 font-semibold">{profile.id}</span>
            </Typography>

            {/* Edit Button Opens Dialog */}
            <Tooltip content="Edit Profile">
              <Button
                variant="outlined"
                color="blue"
                size="sm"
                className="flex items-center gap-2"
                onClick={() => setOpenEditDialog(true)}
              >
                <PencilIcon className="h-4 w-4" />
                Edit
              </Button>
            </Tooltip>
          </div>
        </CardBody>
      </Card>

      {/* Edit Dialog Component */}
      <EditPatientProfileDialog
        open={openEditDialog}
        handleOpen={setOpenEditDialog}
        onClose={() => setOpenEditDialog(false)}
        profile={profile}
        onProfileUpdated={handleProfileUpdated} // pass updated data
      />
    </>
  );
}

export default PatientProfile;
