import { useEffect, useState } from "react";
import { getStudents, deleteStudent } from "./student.api";
import StudentFormModal from "./StudentFormModal";
import { FiEdit2, FiTrash2, FiSearch, FiXCircle } from "react-icons/fi";

const StudentListPage = () => {
  const [students, setStudents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [searchInput, setSearchInput] = useState("");
  const [searchTerm, setSearchTerm] = useState("");
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [refreshToken, setRefreshToken] = useState(0);
  const [pagination, setPagination] = useState({
    totalCount: 0,
    totalPages: 1,
    pageNumber: 1,
    pageSize: 10,
  });

  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingStudent, setEditingStudent] = useState(null);

  useEffect(() => {
    let ignore = false;

    const loadStudents = async () => {
      setLoading(true);
      setError("");

      try {
        const data = await getStudents({ searchTerm, pageNumber, pageSize });

        if (!ignore) {
          const items = data?.items ?? data?.response?.items ?? [];
          const totalCount = data?.totalCount ?? data?.response?.totalCount ?? items.length;
          const totalPages =
            data?.totalPages ?? data?.response?.totalPages ?? Math.max(1, Math.ceil(totalCount / pageSize));
          const resolvedPageNumber = data?.pageNumber ?? data?.response?.pageNumber ?? pageNumber;

          setStudents(items);
          setPagination({
            totalCount,
            totalPages,
            pageNumber: resolvedPageNumber,
            pageSize: data?.pageSize ?? data?.response?.pageSize ?? pageSize,
          });
        }
      } catch (err) {
        if (!ignore) {
          setError(err instanceof Error ? err.message : "Failed to load students");
        }
      } finally {
        if (!ignore) {
          setLoading(false);
        }
      }
    };

    loadStudents();

    return () => {
      ignore = true;
    };
  }, [pageNumber, pageSize, searchTerm, refreshToken]);

  const refreshStudents = () => {
    setRefreshToken((prev) => prev + 1);
  };

  const handleSearch = (event) => {
    if (event?.preventDefault) {
      event.preventDefault();
    }

    setPageNumber(1);
    setSearchTerm(searchInput.trim());
  };

  const handleClearSearch = () => {
    setSearchInput("");
    setSearchTerm("");
    setPageNumber(1);
  };

  const handlePageSizeChange = (event) => {
    setPageNumber(1);
    setPageSize(Number(event.target.value));
  };

  const handleAddClick = () => {
    setEditingStudent(null);
    setIsModalOpen(true);
  };

  const handleEditClick = (student) => {
    setEditingStudent(student);
    setIsModalOpen(true);
  };

  const handleDelete = async (id) => {
    const confirmed = window.confirm("Are you sure you want to delete this student?");
    if (!confirmed) return;

    try {
      await deleteStudent(id);
      refreshStudents();
    } catch (err) {
      alert(err instanceof Error ? err.message : "Failed to delete student");
    }
  };

  const startIndex = pagination.totalCount === 0 ? 0 : (pagination.pageNumber - 1) * pageSize + 1;
  const endIndex = Math.min(pagination.pageNumber * pageSize, pagination.totalCount);

  return (
    <div className="space-y-4">
      <div className="flex flex-col gap-3 md:flex-row md:items-center md:justify-between">
        <h2 className="text-xl font-semibold text-gray-800">Students</h2>

        <div className="flex flex-col gap-2 sm:flex-row sm:items-center">
          <form onSubmit={handleSearch} className="flex items-center gap-2">
            <label className="flex items-center gap-2 rounded-md border border-gray-300 bg-white px-3 py-2 text-sm text-gray-500 shadow-sm">
              <FiSearch size={16} />
              <input
                type="text"
                value={searchInput}
                onChange={(event) => setSearchInput(event.target.value)}
                placeholder="Search students"
                className="w-44 border-0 bg-transparent outline-none"
              />
            </label>
            <button
              type="submit"
              className="rounded-md bg-blue-600 px-3 py-2 text-sm font-medium text-white hover:bg-blue-700"
            >
              Search
            </button>
            {(searchTerm || searchInput) && (
              <button
                type="button"
                onClick={handleClearSearch}
                className="flex items-center gap-1 rounded-md border border-gray-300 px-3 py-2 text-sm text-gray-600 hover:bg-gray-50"
              >
                <FiXCircle size={14} />
                Clear
              </button>
            )}
          </form>

          <button
            onClick={handleAddClick}
            className="rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white hover:bg-blue-700"
          >
            + Add Student
          </button>
        </div>
      </div>

      <div className="flex flex-col gap-2 sm:flex-row sm:items-center sm:justify-between">
        <p className="text-sm text-gray-500">
          {loading ? "Loading students..." : `${pagination.totalCount === 0 ? 0 : startIndex} - ${pagination.totalCount === 0 ? 0 : endIndex} of ${pagination.totalCount} students`}
        </p>

        <div className="flex items-center gap-2 text-sm text-gray-600">
          <span>Rows per page</span>
          <select
            value={pageSize}
            onChange={handlePageSizeChange}
            className="rounded-md border border-gray-300 px-2 py-1"
          >
            <option value={5}>5</option>
            <option value={10}>10</option>
            <option value={20}>20</option>
          </select>
        </div>
      </div>

      {loading && <p className="text-gray-500 text-sm">Loading students...</p>}
      {error && <p className="text-red-500 text-sm">{error}</p>}

      {!loading && !error && students?.length === 0 && (
        <p className="text-gray-500 text-sm">No students found. Try a different search term or add a new student.</p>
      )}

      {!loading && !error && students?.length > 0 && (
        <div className="overflow-x-auto rounded-md bg-white shadow">
          <table className="min-w-full text-left text-sm">
            <thead className="bg-gray-100 uppercase text-xs text-gray-600">
              <tr>
                <th className="px-4 py-3">Name</th>
                <th className="px-4 py-3">Email</th>
                <th className="px-4 py-3">Age</th>
                <th className="px-4 py-3">Course</th>
                <th className="px-4 py-3 text-center">Actions</th>
              </tr>
            </thead>
            <tbody>
              {students.map((student) => (
                <tr key={student.id} className="border-t border-gray-100">
                  <td className="px-4 py-3">{student.name}</td>
                  <td className="px-4 py-3">{student.email}</td>
                  <td className="px-4 py-3">{student.age}</td>
                  <td className="px-4 py-3">{student.course}</td>
                  <td className="px-4 py-3 text-center">
                    <div className="flex items-center justify-center gap-3">
                      <button onClick={() => handleEditClick(student)} className="text-blue-600 hover:text-blue-800" title="Edit">
                        <FiEdit2 size={16} />
                      </button>
                      <button onClick={() => handleDelete(student.id)} className="text-red-600 hover:text-red-800" title="Delete">
                        <FiTrash2 size={16} />
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {pagination.totalPages > 1 && (
        <div className="flex items-center justify-between rounded-md border border-gray-200 bg-white px-4 py-3 text-sm text-gray-600 shadow-sm">
          <button
            type="button"
            onClick={() => setPageNumber((prev) => Math.max(prev - 1, 1))}
            disabled={pageNumber === 1}
            className="rounded-md border border-gray-300 px-3 py-1.5 disabled:cursor-not-allowed disabled:opacity-50"
          >
            Previous
          </button>

          <span>
            Page {pagination.pageNumber} of {pagination.totalPages}
          </span>

          <button
            type="button"
            onClick={() => setPageNumber((prev) => Math.min(prev + 1, pagination.totalPages))}
            disabled={pageNumber >= pagination.totalPages}
            className="rounded-md border border-gray-300 px-3 py-1.5 disabled:cursor-not-allowed disabled:opacity-50"
          >
            Next
          </button>
        </div>
      )}

      {isModalOpen && (
        <StudentFormModal
          isOpen={isModalOpen}
          onClose={() => setIsModalOpen(false)}
          onSuccess={refreshStudents}
          editingStudent={editingStudent}
        />
      )}
    </div>
  );
};

export default StudentListPage;
