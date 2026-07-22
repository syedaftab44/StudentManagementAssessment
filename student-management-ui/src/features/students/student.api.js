import { apiRequest } from "../../api/client";

const buildStudentsQuery = ({ searchTerm = "", pageNumber = 1, pageSize = 10 } = {}) => {
  const params = new URLSearchParams();

  if (searchTerm?.trim()) {
    params.set("searchTerm", searchTerm.trim());
  }

  params.set("pageNumber", String(pageNumber));
  params.set("pageSize", String(pageSize));

  const queryString = params.toString();
  return queryString ? `?${queryString}` : "";
};

// GET all students with optional search and pagination
export const getStudents = ({ searchTerm = "", pageNumber = 1, pageSize = 10 } = {}) => {
  const queryString = buildStudentsQuery({ searchTerm, pageNumber, pageSize });
  return apiRequest(`/api/students${queryString}`);
};

// GET single student by id (used to autofill edit form)
export const getStudentById = (id) => {
  return apiRequest(`/api/students/${id}`);
};

// Single endpoint for both add and edit.
// Add mode: id is omitted from the payload.
// Edit mode: id is included in the payload.
export const saveStudent = (values, id) => {
  const payload = id ? { id, ...values } : values;

  return apiRequest("/api/students", {
    method: "POST",
    body: JSON.stringify(payload),
  });
};

// DELETE student
export const deleteStudent = (id) => {
  return apiRequest(`/api/students/${id}`, {
    method: "DELETE",
  });
};
