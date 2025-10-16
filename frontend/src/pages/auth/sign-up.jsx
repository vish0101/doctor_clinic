import { useState, useRef, useEffect } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../../context/AuthContext";
import {
  Card,
  Input,
  Button,
  Typography,
  Select,
  Option,
  Textarea,
  Dialog,
  DialogHeader,
  DialogBody,
  DialogFooter,
} from "@material-tailwind/react";

export function SignUp() {
  const [formData, setFormData] = useState({
    email: "",
    password: "",
    confirmPassword: "",
    firstName: "",
    lastName: "",
    countryCode: "+91",
    phoneNumber: "",
    dateOfBirth: "",
    gender: "", // "0" | "1" | "2"
    illnessHistory: "",
    profilePicture: null,
  });

  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const [pictureMethod, setPictureMethod] = useState("");
  const [previewUrl, setPreviewUrl] = useState(null);
  const [cameraModalOpen, setCameraModalOpen] = useState(false);

  const videoRef = useRef(null);
  const canvasRef = useRef(null);
  const streamRef = useRef(null);

  const { register } = useAuth();
  const navigate = useNavigate();

  const countryCodes = [
    { code: "+91", name: "India" },
    { code: "+1", name: "USA/Canada" },
    { code: "+44", name: "UK" },
    { code: "+61", name: "Australia" },
    { code: "+971", name: "UAE" },
  ];

  useEffect(() => {
    return () => stopCamera();
  }, []);

  const handleChange = (e) => {
    const { name, value, type, files } = e.target;

    if (type === "file" && files[0]) {
      const file = files[0];
      if (!file.type.startsWith("image/")) {
        setErrors((prev) => ({ ...prev, profilePicture: "Please select an image file" }));
        return;
      }
      if (file.size > 5 * 1024 * 1024) {
        setErrors((prev) => ({ ...prev, profilePicture: "Image must be less than 5MB" }));
        return;
      }
      setFormData((prev) => ({ ...prev, profilePicture: file }));
      const reader = new FileReader();
      reader.onloadend = () => setPreviewUrl(reader.result);
      reader.readAsDataURL(file);

      setErrors((prev) => {
        const newErrors = { ...prev };
        delete newErrors.profilePicture;
        return newErrors;
      });
    } else {
      setFormData((prev) => ({ ...prev, [name]: value }));
    }

    if (errors[name]) setErrors((prev) => ({ ...prev, [name]: "" }));
  };

  const validateForm = () => {
    const newErrors = {};
    if (!formData.email.trim()) newErrors.email = "Email is required";
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) newErrors.email = "Invalid email address";

    if (!formData.password) newErrors.password = "Password is required";
    else if (formData.password.length < 8 || formData.password.length > 20)
      newErrors.password = "Password must be between 8 and 20 characters";
    else if (!/^(?=.*[A-Z])(?=.*[!@#$&*]).{8,}$/.test(formData.password))
      newErrors.password = "Password must have at least one uppercase letter and one special character (!@#$&*)";

    if (!formData.confirmPassword) newErrors.confirmPassword = "Confirm Password is required";
    else if (formData.password !== formData.confirmPassword)
      newErrors.confirmPassword = "Password and Confirm Password do not match";

    if (!formData.firstName.trim()) newErrors.firstName = "First name is required";
    else if (formData.firstName.length > 50) newErrors.firstName = "First name cannot be longer than 50 characters";

    if (!formData.lastName.trim()) newErrors.lastName = "Last name is required";
    else if (formData.lastName.length > 50) newErrors.lastName = "Last name cannot be longer than 50 characters";

    if (!formData.countryCode) newErrors.countryCode = "Country code is required";
    else if (!/^\+\d{1,3}$/.test(formData.countryCode)) newErrors.countryCode = "Invalid country code format";

    if (!formData.phoneNumber.trim()) newErrors.phoneNumber = "Phone number is required";
    else if (!/^\d{10}$/.test(formData.phoneNumber.replace(/\D/g, "")))
      newErrors.phoneNumber = "Phone number must be 10 digits";

    if (!formData.dateOfBirth) newErrors.dateOfBirth = "Date of Birth is required";

    if (!formData.gender) newErrors.gender = "Gender is required";

    if (formData.illnessHistory && formData.illnessHistory.length > 500)
      newErrors.illnessHistory = "Illness history cannot be longer than 500 characters";

    if (!formData.profilePicture) newErrors.profilePicture = "Profile picture is required";

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  // Camera functions
  const startCamera = async () => {
    try {
      const stream = await navigator.mediaDevices.getUserMedia({ video: { facingMode: "user" } });
      streamRef.current = stream;
      if (videoRef.current) videoRef.current.srcObject = stream;
    } catch (error) {
      console.error("Camera error:", error);
      setErrors((prev) => ({ ...prev, profilePicture: "Camera access denied. Use upload instead." }));
      setCameraModalOpen(false);
    }
  };

  const stopCamera = () => {
    if (streamRef.current) {
      streamRef.current.getTracks().forEach((track) => track.stop());
      streamRef.current = null;
    }
  };

  const openCameraModal = () => {
    setCameraModalOpen(true);
    setTimeout(startCamera, 100);
  };

  const closeCameraModal = () => {
    stopCamera();
    setCameraModalOpen(false);
  };

  const capturePhoto = () => {
    if (videoRef.current && canvasRef.current) {
      const video = videoRef.current;
      const canvas = canvasRef.current;
      canvas.width = video.videoWidth;
      canvas.height = video.videoHeight;
      const ctx = canvas.getContext("2d");
      ctx.drawImage(video, 0, 0);
      canvas.toBlob((blob) => {
        const file = new File([blob], "profile-photo.jpg", { type: "image/jpeg" });
        setFormData((prev) => ({ ...prev, profilePicture: file }));
        setPreviewUrl(canvas.toDataURL("image/jpeg"));
        closeCameraModal();
        setErrors((prev) => {
          const newErrors = { ...prev };
          delete newErrors.profilePicture;
          return newErrors;
        });
      }, "image/jpeg", 0.8);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validateForm()) return;
    setLoading(true);

    try {
      const formDataToSend = new FormData();

      // Required fields
      formDataToSend.append("Email", formData.email);
      formDataToSend.append("Password", formData.password);
      formDataToSend.append("ConfirmPassword", formData.confirmPassword);
      formDataToSend.append("FirstName", formData.firstName);
      formDataToSend.append("LastName", formData.lastName);
      formDataToSend.append("CountryCode", formData.countryCode);
      formDataToSend.append("PhoneNumber", formData.phoneNumber);

      // Date of Birth
      const dob = new Date(formData.dateOfBirth);
      dob.setHours(0, 0, 0, 0);
      formDataToSend.append("DateOfBirth", dob.toISOString());

      // Gender enum
      const genderMap = { "0": "Male", "1": "Female", "2": "Other" };
      formDataToSend.append("Gender", genderMap[formData.gender]);

      // Optional fields
      formDataToSend.append("IllnessHistory", formData.illnessHistory || "not provided"); // Always send a string

      if (formData.profilePicture) {
        formDataToSend.append("ProfilePicture", formData.profilePicture);
      }

      // Debug: log all FormData entries
      for (let [key, value] of formDataToSend.entries()) {
        console.log(key, value);
      }

      // Call backend
      const response = await register(formDataToSend);

      if (response.role === "Patient" || response.role === "Doctor") {
        navigate("/dashboard", { replace: true });
      } else {
        navigate("/login");
      }
    } catch (error) {
      console.error("Registration error:", error);

      // Show backend validation errors if available
      const backendErrors = error.response?.data?.errors;
      if (backendErrors) {
        const formattedErrors = {};
        Object.keys(backendErrors).forEach((key) => {
          formattedErrors[key] = backendErrors[key].join(", ");
        });
        setErrors(formattedErrors);
      } else {
        setErrors({ submit: error.response?.data?.message || "Registration failed. Please try again." });
      }
    } finally {
      stopCamera();
      setLoading(false);
    }
  };


  return (
    <section className="flex flex-col lg:flex-row m-8">
      <div className="hidden lg:block lg:w-2/5">
        <img src="/img/pattern.png" alt="Pattern" className="h-full w-full object-cover rounded-3xl" />
      </div>
      <div className="w-full lg:w-3/5 flex flex-col items-center justify-center">
        <Card className="w-full max-w-lg p-8">
          <Typography variant="h4" className="text-center font-bold mb-4">Patient Registration</Typography>
          <Typography variant="paragraph" color="blue-gray" className="text-center mb-6">
            Create your patient account
          </Typography>
          <form onSubmit={handleSubmit} className="flex flex-col gap-4">
            <div className="flex gap-4">
              <Input label="First Name *" name="firstName" value={formData.firstName} onChange={handleChange} error={!!errors.firstName} />
              <Input label="Last Name *" name="lastName" value={formData.lastName} onChange={handleChange} error={!!errors.lastName} />
            </div>
            <Input label="Email *" name="email" type="email" value={formData.email} onChange={handleChange} error={!!errors.email} />
            <div className="flex gap-4">
              <Input label="Password *" name="password" type="password" value={formData.password} onChange={handleChange} error={!!errors.password} />
              <Input label="Confirm Password *" name="confirmPassword" type="password" value={formData.confirmPassword} onChange={handleChange} error={!!errors.confirmPassword} />
            </div>
            <div className="flex gap-4">
              <Select label="Country Code *" value={formData.countryCode} onChange={(v) => setFormData((prev) => ({ ...prev, countryCode: v }))} error={!!errors.countryCode}>
                {countryCodes.map((c) => <Option key={c.code} value={c.code}>{c.code}</Option>)}
              </Select>
              <Input label="Phone Number *" name="phoneNumber" type="tel" value={formData.phoneNumber} onChange={handleChange} error={!!errors.phoneNumber} />
            </div>
            <div className="flex gap-4">
              <Input label="Date of Birth *" name="dateOfBirth" type="date" value={formData.dateOfBirth} onChange={handleChange} error={!!errors.dateOfBirth} />
              <Select label="Gender *" value={formData.gender} onChange={(v) => setFormData((prev) => ({ ...prev, gender: v }))} error={!!errors.gender}>
                <Option value="0">Male</Option>
                <Option value="1">Female</Option>
                <Option value="2">Other</Option>
              </Select>
            </div>
            <Textarea label={`Illness History (Optional) ${formData.illnessHistory.length}/500`} name="illnessHistory" value={formData.illnessHistory} onChange={handleChange} error={!!errors.illnessHistory} />
            <div className="flex gap-2 mt-2">
              <Button type="button" onClick={() => setPictureMethod("upload")}>📁 Upload</Button>
              <Button type="button" onClick={openCameraModal}>📷 Camera</Button>
            </div>
            {pictureMethod === "upload" && <input type="file" name="profilePicture" accept="image/*" onChange={handleChange} className="mt-2" />}
            {previewUrl && <div className="mt-2 text-center"><img src={previewUrl} alt="Preview" className="w-24 h-24 rounded-full mx-auto" /><p>{formData.profilePicture?.name}</p></div>}
            <canvas ref={canvasRef} style={{ display: "none" }} />
            {errors.profilePicture && <Typography color="red">{errors.profilePicture}</Typography>}
            {errors.submit && <Typography color="red">{errors.submit}</Typography>}
            <Button type="submit" fullWidth disabled={loading} className="mt-4">{loading ? "Creating Account..." : "Create Account"}</Button>
          </form>
          <Typography variant="paragraph" className="text-center mt-4 text-blue-gray-500">
            Already have an account? <Link to="/login" className="text-blue-500 font-medium">Sign in</Link>
          </Typography>
        </Card>
      </div>
      <Dialog open={cameraModalOpen} size="md" handler={closeCameraModal}>
        <DialogHeader>Capture Profile Photo</DialogHeader>
        <DialogBody className="flex flex-col items-center gap-2">
          <video ref={videoRef} autoPlay playsInline className="w-full rounded" />
        </DialogBody>
        <DialogFooter className="flex justify-between">
          <Button variant="text" color="red" onClick={closeCameraModal}>Cancel</Button>
          <Button onClick={capturePhoto}>Capture</Button>
        </DialogFooter>
      </Dialog>
    </section>
  );
}

export default SignUp;
