import { BrowserRouter } from "react-router";
import "./App.css";
import AppRoutes from "./routes/AppRoutes";
import { AuthProvider } from "./features/auth/AuthContext";

function App() {
  return (
    <>
      <AuthProvider>
        <BrowserRouter>
          <AppRoutes />
        </BrowserRouter>
      </AuthProvider>
    </>
  );
}

export default App;
