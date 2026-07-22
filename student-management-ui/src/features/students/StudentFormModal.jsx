import { useFormik } from "formik";
import { useState } from "react";
import Modal from "../../components/UI/Modal";
import { studentSchema } from "./student.schema";
import { saveStudent } from "./student.api";

const emptyValues = {
  name: "",
  email: "",
  age: 0,
  course: "",
};

const StudentFormModal = ({ isOpen, onClose, onSuccess, editingStudent }) => {
  const [apiError, setApiError] = useState("");
  const isEditMode = Boolean(editingStudent);

  const formik = useFormik({
    initialValues: editingStudent
      ? {
          name: editingStudent.name,
          email: editingStudent.email,
          age: editingStudent.age,
          course: editingStudent.course,
        }
      : emptyValues,
    enableReinitialize: true,
    validationSchema: studentSchema,
    onSubmit: async (values, { setSubmitting, resetForm }) => {
      setApiError("");
      try {
        // pass id only when editing; undefined in add mode
        await saveStudent(values, editingStudent?.id);
        resetForm();
        onSuccess();
        onClose();
      } catch (err) {
        setApiError(err instanceof Error ? err.message : "Failed to save student");
      } finally {
        setSubmitting(false);
      }
    },
  });

  const { values, errors, touched, handleChange, handleBlur, handleSubmit, resetForm, isSubmitting } = formik;

  const handleClose = () => {
    resetForm();
    setApiError("");
    onClose();
  };

  return (
    <Modal isOpen={isOpen} onClose={handleClose} title={isEditMode ? "Edit Student" : "Add Student"}>
      {apiError && <p className="text-red-500 text-sm mb-3">{apiError}</p>}

      <form onSubmit={handleSubmit} className="space-y-4">
        <div>
          <label className="block text-sm font-medium text-gray-700">Name</label>
          <input
            name="name"
            value={values.name}
            onChange={handleChange}
            onBlur={handleBlur}
            className="mt-1 w-full border border-gray-300 rounded-md px-3 py-2 text-sm"
          />
          {touched.name && errors.name && <p className="text-red-500 text-xs mt-1">{errors.name}</p>}
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700">Email</label>
          <input
            type="email"
            name="email"
            value={values.email}
            onChange={handleChange}
            onBlur={handleBlur}
            className="mt-1 w-full border border-gray-300 rounded-md px-3 py-2 text-sm"
          />
          {touched.email && errors.email && <p className="text-red-500 text-xs mt-1">{errors.email}</p>}
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700">Age</label>
          <input
            type="number"
            name="age"
            value={values.age}
            onChange={handleChange}
            onBlur={handleBlur}
            className="mt-1 w-full border border-gray-300 rounded-md px-3 py-2 text-sm"
          />
          {touched.age && errors.age && <p className="text-red-500 text-xs mt-1">{errors.age}</p>}
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700">Course</label>
          <select
            name="course"
            value={values.course}
            onChange={handleChange}
            onBlur={handleBlur}
            className="mt-1 w-full border border-gray-300 rounded-md px-3 py-2 text-sm"
          >
            <option value="">Select course</option>
            <option value="B.Tech">B.Tech</option>
            <option value="B.Sc">B.Sc</option>
            <option value="BCA">BCA</option>
            <option value="MBA">MBA</option>
          </select>
          {touched.course && errors.course && <p className="text-red-500 text-xs mt-1">{errors.course}</p>}
        </div>

        <div className="flex gap-3 pt-2">
          <button
            type="submit"
            disabled={isSubmitting}
            className="bg-blue-600 text-white px-4 py-2 rounded-md text-sm font-medium hover:bg-blue-700 disabled:opacity-50"
          >
            {isSubmitting ? "Saving..." : isEditMode ? "Update" : "Add"}
          </button>
          <button
            type="button"
            onClick={handleClose}
            className="bg-gray-200 text-gray-700 px-4 py-2 rounded-md text-sm font-medium hover:bg-gray-300"
          >
            Cancel
          </button>
        </div>
      </form>
    </Modal>
  );
};

export default StudentFormModal;
