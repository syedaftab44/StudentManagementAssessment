import { apiRequest } from "../../api/client";

export const loginApi = (values) => {
  return apiRequest("/api/Auth/login", {
    method: "POST",
    body: JSON.stringify(values),
  });
};
