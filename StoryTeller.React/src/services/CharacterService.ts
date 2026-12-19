export type CharacterProfile = {
  id: string;
  name: string;
  type: string;
  icon: string;
  description: string;
};

export type CharacterInput = Omit<CharacterProfile, "id">;

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(`/api/characters${path}`, {
    ...options,
    credentials: "include",
    headers: { "Content-Type": "application/json", ...options.headers },
  });
  if (!response.ok) {
    const body = await response.json().catch(() => null) as { message?: string } | null;
    throw new Error(body?.message ?? "Unable to save the character.");
  }
  return response.json() as Promise<T>;
}

const CharacterService = {
  getAll: () => request<CharacterProfile[]>(""),
  get: (id: string) => request<CharacterProfile>(`/${id}`),
  create: (character: CharacterInput) => request<CharacterProfile>("", { method: "POST", body: JSON.stringify(character) }),
  update: (id: string, character: CharacterInput) => request<CharacterProfile>(`/${id}`, { method: "PUT", body: JSON.stringify(character) }),
};

export default CharacterService;
