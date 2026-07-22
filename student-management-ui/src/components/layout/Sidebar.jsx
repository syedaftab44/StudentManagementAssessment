import { NavLink } from "react-router-dom";

const Sidebar = () => {
  const linkClasses = ({ isActive }) =>
    `block px-4 py-2 rounded-md text-sm font-medium ${isActive ? "bg-blue-600 text-white" : "text-gray-700 hover:bg-gray-100"}`;

  return (
    <aside className="w-60 bg-white border-r border-gray-200 h-full p-4">
      <nav className="space-y-1">
        <NavLink to="/students" className={linkClasses}>
          Manage Students
        </NavLink>
      </nav>
    </aside>
  );
};

export default Sidebar;
