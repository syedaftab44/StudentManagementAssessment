import { useAuth } from "../../features/auth/AuthContext";
import { useNavigate } from "react-router-dom";
import { ROUTES } from "../../routes/routePaths";

const AppBar = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate(ROUTES.LOGIN);
  };

  return (
    <header className="h-16 bg-white border-b border-gray-200 flex items-center justify-between px-6">
      <h1 className="text-lg font-semibold text-gray-800">
        Student Management
      </h1>

      <div className="flex items-center gap-4">
        <button
          onClick={handleLogout}
          className="text-sm bg-red-500 text-white px-3 py-1.5 rounded-md hover:bg-red-600"
        >
          Logout
        </button>
      </div>
    </header>
  );
};

export default AppBar;
