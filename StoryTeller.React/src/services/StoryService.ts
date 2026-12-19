import type { StoryChatRequest } from "../models/StoryChatRequest";

export type StoryProfile = {
  id: string;
  childId: string;
  characterIds: string[];
  name: string;
  description: string;
  content: string;
  createdAtUtc: string;
  updatedAtUtc: string;
};

export type StoryInput = Omit<StoryProfile, "id" | "createdAtUtc" | "updatedAtUtc">;

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(`/api/stories${path}`, {
    ...options,
    credentials: "include",
    headers: { "Content-Type": "application/json", ...options.headers },
  });
  if (!response.ok) {
    const body = await response.json().catch(() => null) as { message?: string } | null;
    throw new Error(body?.message ?? "Unable to save the story.");
  }
  return response.json() as Promise<T>;
}

async function stream(
        conversationId: string,
        request: StoryChatRequest,
        onChunk: (text: string) => void,
        signal?: AbortSignal): Promise<void> {

        const response = await fetch(`/api/stories/${conversationId}/stream`, {
            method: "POST",
            credentials: "include",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(request),
            signal
        });

        if (!response.ok)
            throw new Error(`HTTP ${response.status}`);

        if (!response.body)
            throw new Error("Response body is null.");

        const reader = response.body.getReader();

        const decoder = new TextDecoder();

        let buffer = "";

        while (true) {

            const { done, value } = await reader.read();

            if (done)
                break;

            buffer += decoder.decode(value, { stream: true });

            const events = buffer.split("\n\n");

            buffer = events.pop() ?? "";

            for (const event of events) {

                const lines = event.split("\n")
                    .filter(line => line.startsWith("data: "));

                const data = lines
                    .map(line => line.substring(6))
                    .join("\n")
                    .replace(/\n{3,}/g, "\n\n");;

                if (data) {
                    onChunk(data);
                }
            }
        }
    }

const StoryService = {
  getAll: () => request<StoryProfile[]>(""),
  get: (id: string) => request<StoryProfile>(`/${id}`),
  create: (story: StoryInput) => request<StoryProfile>("", { method: "POST", body: JSON.stringify(story) }),
  update: (id: string, story: StoryInput) => request<StoryProfile>(`/${id}`, { method: "PUT", body: JSON.stringify(story) }),
  stream: (id: string, request: StoryChatRequest, onChunk: (text: string) => void, signal?: AbortSignal) => stream(id, request, onChunk, signal)
};

export default StoryService;
