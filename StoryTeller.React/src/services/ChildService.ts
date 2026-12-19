export type ChildProfile = {
  id: string;
  name: string;
  gender: "Unspecified" | "Female" | "Male" | "NonBinary";
  birthday: string;
  favoriteTopics: string[];
  favoriteCharacters: string[];
};

export type ChildProfileInput = Omit<ChildProfile, "id">;

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(`/api/children${path}`, {
    ...options,
    credentials: "include",
    headers: { "Content-Type": "application/json", ...options.headers },
  });
  if (!response.ok) {
    const body = await response.json().catch(() => null) as { message?: string } | null;
    throw new Error(body?.message ?? "Unable to save the child profile.");
  }
  return response.json() as Promise<T>;
}

const ChildService = {
  getAll: () => request<ChildProfile[]>(""),
  get: (id: string) => request<ChildProfile>(`/${id}`),
  create: (profile: ChildProfileInput) => request<ChildProfile>("", { method: "POST", body: JSON.stringify(profile) }),
  update: (id: string, profile: ChildProfileInput) => request<ChildProfile>(`/${id}`, { method: "PUT", body: JSON.stringify(profile) }),
};

export default ChildService;
