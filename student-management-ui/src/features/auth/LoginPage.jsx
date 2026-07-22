import { useFormik } from "formik";
import { loginSchema } from "./auth.schema";
import { useNavigate } from "react-router";
import { useAuth } from "./AuthContext";
import { useState } from "react";
import { loginApi } from "./auth.api";
import { ROUTES } from "../../routes/routePaths";

const LoginPage = () => {
  const [apiError, setApiError] = useState("");
  const { login } = useAuth();
  const navigate = useNavigate();

  const formik = useFormik({
    initialValues: {
      userName: "",
      password: "",
    },
    validationSchema: loginSchema,
    onSubmit: async (values, { setSubmitting }) => {
      setApiError("");
      try {
        const { accessToken } = await loginApi(values);
        login(accessToken, {
          id: "string",
          name: "string",
          userName: "string",
        });
        navigate(ROUTES.STUDENTS);
      } catch (error) {
        setApiError(error instanceof Error ? error.message : "Login failed");
      } finally {
        setSubmitting(false);
      }
    },
  });

  const { values, errors, touched, handleChange, handleBlur, handleSubmit, isSubmitting } = formik;

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-100">
      <div className="bg-white p-8 rounded-lg shadow-md w-full max-w-sm">
        <h1 className="text-2xl font-semibold text-center mb-6">Login</h1>

        {apiError && <p className="text-red-500 text-sm text-center mb-4">{apiError}</p>}

        <form onSubmit={handleSubmit} className="space-y-4">
          {/* userName field */}
          <div>
            <label htmlFor="userName" className="block text-sm font-medium text-gray-700">
              User Name
            </label>
            <input
              id="userName"
              name="userName"
              type="userName"
              value={values.userName}
              onChange={handleChange}
              onBlur={handleBlur}
              className="mt-1 w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
            {touched.userName && errors.userName && <p className="text-red-500 text-xs mt-1">{errors.userName}</p>}
          </div>

          {/* Password field */}
          <div>
            <label htmlFor="password" className="block text-sm font-medium text-gray-700">
              Password
            </label>
            <input
              id="password"
              name="password"
              type="password"
              value={values.password}
              onChange={handleChange}
              onBlur={handleBlur}
              className="mt-1 w-full border border-gray-300 rounded-md px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
            {touched.password && errors.password && <p className="text-red-500 text-xs mt-1">{errors.password}</p>}
          </div>

          <button
            type="submit"
            disabled={isSubmitting}
            className="w-full bg-blue-600 text-white py-2 rounded-md text-sm font-medium hover:bg-blue-700 disabled:opacity-50"
          >
            {isSubmitting ? "Logging in..." : "Login"}
          </button>
        </form>
      </div>
    </div>
  );
};

export default LoginPage;
