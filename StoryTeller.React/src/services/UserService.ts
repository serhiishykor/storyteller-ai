export type UserProfile = { id: string; name: string; email: string };

async function request<T>(path: string, method: string, body?: unknown): Promise<T> {
  const response = await fetch(`/api/users/${path}`, {
    method,
    credentials: "include",
    headers: body ? { "Content-Type": "application/json" } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  });

  if (!response.ok) {
    const result = await response.json().catch(() => null) as { message?: string } | null;
    throw new Error(result?.message ?? `Request failed (${response.status})`);
  }
  if (response.status === 204) return undefined as T;
  return response.json() as Promise<T>;
}

const UserService = {
  register: (name: string, email: string, password: string) =>
    request<UserProfile>("register", "POST", { name, email, password }),
  login: (email: string, password: string) =>
    request<UserProfile>("login", "POST", { email, password }),
  logout: () => request<void>("logout", "POST"),
  getProfile: () => request<UserProfile>("profile", "GET"),
  updateProfile: (name: string, email: string, password?: string) =>
    request<UserProfile>("profile", "PUT", { name, email, ...(password ? { password } : {}) }),
};

export default UserService;
