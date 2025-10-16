import {
  HomeIcon,
  UserCircleIcon,
  UsersIcon,
  ClipboardDocumentListIcon,
  CalendarIcon,
  Cog6ToothIcon,
  LockClosedIcon,
} from "@heroicons/react/24/solid";

import { Home, Profile, PatientList, Notifications, AppointmentList, DoctorSettingsPage, PatientProfile, AppointmentBooking } from "@/pages/dashboard";
import { SignIn, SignUp } from "./pages/auth";

const icon = {
  className: "w-5 h-5 text-inherit",
};

export const routes = [
  {
    layout: "dashboard",
    roles: ["Doctor"], // Only doctors can access this layout
    pages: [
      // {
      //   icon: <UserCircleIcon {...icon} />,
      //   name: "Profile",
      //   path: "/profile",
      //   element: <Profile />,
      //   roles: ["Doctor", "admin"], // Allowed roles for this page
      // },
      {
        icon: <UsersIcon {...icon} />,
        name: "Patient List",
        path: "/patientList",
        element: <PatientList />,
        roles: ["Doctor"],
      },
      {
        icon: <ClipboardDocumentListIcon {...icon} />,
        name: "Appointment List",
        path: "/",
        element: <AppointmentList />,
        roles: ["Doctor", "Patient"],
      },
      {
        icon: <Cog6ToothIcon {...icon} />,
        name: "Doctor Settings",
        path: "/settingPage",
        element: <DoctorSettingsPage />,
        roles: ["Doctor"],
      },
    ],
  },
  {
    layout: "dashboard",
    roles: ["Patient"], // Only patients can access this layout
    pages: [
      {
        icon: <UserCircleIcon {...icon} />,
        name: "Profile",
        path: "/profile",
        element: <PatientProfile />,
        roles: ["Patient"],
      },
      {
        icon: <ClipboardDocumentListIcon {...icon} />,
        name: "Appointment List",
        path: "/apointmentList",
        element: <AppointmentList />,
        roles: ["Patient"],
      },
      {
        icon: <ClipboardDocumentListIcon {...icon} />,
        name: "Book Appointment",
        path: "/apointmentBooking",
        element: <AppointmentBooking />,
        roles: ["Patient"],
      },
      
    ],
  },
];

export default routes;


// {
  //   layout: "auth",
  //   pages: [
  //     {
  //       icon: <LockClosedIcon {...icon} />,
  //       name: "Sign In",
  //       path: "/sign-in",
  //       element: <SignIn />,
  //     },
  //     {
  //       icon: <LockClosedIcon {...icon} />,
  //       name: "Sign Up",
  //       path: "/sign-up",
  //       element: <SignUp />,
  //     },
  //   ],
  // },
