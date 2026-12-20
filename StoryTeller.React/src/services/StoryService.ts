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
export type StoryDraftMetadata = Pick<StoryProfile, "childId" | "characterIds" | "name" | "description"> & { storyId: string | null };
export type StoryStreamCallbacks = {
  onChunk: (text: string) => void;
  onDraftUpdate?: (metadata: StoryDraftMetadata) => void;
  onToolMessage?: (message: string) => void;
  onAssistantMessage?: (message: string) => void;
};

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
  requestBody: StoryChatRequest,
  callbacks: StoryStreamCallbacks,
  signal?: AbortSignal,
): Promise<void> {
  const response = await fetch(`/api/stories/${conversationId}/stream`, {
    method: "POST",
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(requestBody),
    signal,
  });

  if (!response.ok) {
    const body = await response.json().catch(() => null) as { message?: string } | null;
    throw new Error(body?.message ?? `Story assistant failed (HTTP ${response.status}).`);
  }
  if (!response.body) throw new Error("The story assistant returned no response stream.");

  const reader = response.body.getReader();
  const decoder = new TextDecoder();
  let buffer = "";
  const dispatch = (frame: string) => {
    const lines = frame.split(/\r\n|\r|\n/);
    const eventName = lines.find(line => line.startsWith("event:"))?.slice(6).trim();
    const data = lines.filter(line => line.startsWith("data:"))
      .map(line => line.slice(5).replace(/^ /, "")).join("\n");
    if (!data || eventName === "done") return;

    if (eventName === "draft") callbacks.onDraftUpdate?.(JSON.parse(data) as StoryDraftMetadata);
    else if (eventName === "tool") callbacks.onToolMessage?.(JSON.parse(data) as string);
    else if (eventName === "assistant") callbacks.onAssistantMessage?.(JSON.parse(data) as string);
    else callbacks.onChunk(data);
  };
  const processFrames = () => {
    let separator = /\r?\n\r?\n/.exec(buffer);
    while (separator?.index !== undefined) {
      dispatch(buffer.slice(0, separator.index));
      buffer = buffer.slice(separator.index + separator[0].length);
      separator = /\r?\n\r?\n/.exec(buffer);
    }
  };

  while (true) {
    const { done, value } = await reader.read();
    if (done) break;
    buffer += decoder.decode(value, { stream: true });
    processFrames();
  }
  buffer += decoder.decode();
  if (buffer) dispatch(buffer);
}

const StoryService = {
  getAll: () => request<StoryProfile[]>(""),
  get: (id: string) => request<StoryProfile>(`/${id}`),
  create: (story: StoryInput) => request<StoryProfile>("", { method: "POST", body: JSON.stringify(story) }),
  update: (id: string, story: StoryInput) => request<StoryProfile>(`/${id}`, { method: "PUT", body: JSON.stringify(story) }),
  stream: (id: string, requestBody: StoryChatRequest, callbacks: StoryStreamCallbacks, signal?: AbortSignal) => stream(id, requestBody, callbacks, signal),
};

export default StoryService;
