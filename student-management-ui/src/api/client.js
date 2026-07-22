const BASE_URL = import.meta.env.VITE_API_BASE_URL;

export async function apiRequest(endpoint, options = {}) {
  const token = localStorage.getItem("token");

  const response = await fetch(`${BASE_URL}${endpoint}`, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  });

  // Read body as text first, since it might be empty (e.g. 200 with no content)
  const rawText = await response.text();
  const data = rawText ? JSON.parse(rawText) : null;

  if (!response.ok || data?.error) {
    throw new Error(data?.error || data?.message || "Something went wrong");
  }

  // If backend returned no body at all, just return null/undefined instead of crashing
  return data?.response ?? data;
}
