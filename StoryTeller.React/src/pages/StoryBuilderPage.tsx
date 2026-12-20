import { ArrowLeft, BookOpen, Check, ChevronDown, LoaderCircle, MessageCircle, Save, Send, Sparkles } from "lucide-react";
import { motion } from "framer-motion";
import { useEffect, useRef, useState, type FormEvent } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import ChildService, { type ChildProfile } from "../services/ChildService";
import CharacterService, { type CharacterProfile } from "../services/CharacterService";
import type { ChatMessage } from "../models/ChatMessage";
import StoryService, { type StoryDraftMetadata, type StoryInput } from "../services/StoryService";
import MarkdownContent from "../components/MarkdownContent";

const fieldClass = "mt-1 w-full rounded-xl border border-gray-200 bg-white px-4 py-3 outline-none transition focus:border-purple-500 focus:ring-2 focus:ring-purple-100";
export default function StoryBuilderPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [conversationId] = useState(() => crypto.randomUUID());
  const [children, setChildren] = useState<ChildProfile[]>([]);
  const [characters, setCharacters] = useState<CharacterProfile[]>([]);
  const [childId, setChildId] = useState("");
  const [characterIds, setCharacterIds] = useState<string[]>([]);
  const [selectedStoryId, setSelectedStoryId] = useState<string | null>(id ?? null);
  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [content, setContent] = useState("");
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [chatPrompt, setChatPrompt] = useState("");
  const [loading, setLoading] = useState(true);
  const [generating, setGenerating] = useState(false);
  const [chatting, setChatting] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const chatEndRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    chatEndRef.current?.scrollIntoView({ behavior: "smooth", block: "end" });
  }, [messages, chatting]);

  useEffect(() => {
    Promise.all([ChildService.getAll(), CharacterService.getAll(), id ? StoryService.get(id) : Promise.resolve(null)])
      .then(([loadedChildren, loadedCharacters, story]) => {
        setChildren(loadedChildren);
        setCharacters(loadedCharacters);
        if (story) {
          setSelectedStoryId(story.id);
          setChildId(story.childId);
          setCharacterIds(story.characterIds);
          setName(story.name);
          setDescription(story.description);
          setContent(story.content);
        } else if (loadedChildren[0]) setChildId(loadedChildren[0].id);
      })
      .catch(err => setError(err instanceof Error ? err.message : "Unable to load story details."))
      .finally(() => setLoading(false));
  }, [id]);

  const appendAssistantMessage = (content: string) => {
    setMessages(previous => [...previous, { id: crypto.randomUUID(), role: "assistant", content }]);
  };

  const applyDraftMetadata = (metadata: StoryDraftMetadata) => {
    const continuingSameStory = metadata.storyId !== null && metadata.storyId === selectedStoryId;
    setSelectedStoryId(metadata.storyId);
    setChildId(metadata.childId);
    setCharacterIds(previous => [...new Set([...previous, ...metadata.characterIds])]);
    if (!continuingSameStory) {
      if (metadata.name) setName(metadata.name);
      if (metadata.storyId) setDescription(metadata.description);
    }
  };

  const handleGenerate = async () => {
    if (!childId) {
      setError("Choose a child before generating.");
      return;
    }
    setError(""); setNotice(""); setGenerating(true);
    const previousContent = content;
    const request = description.trim() || "Create a delightful adventure inspired by the child's profile and selected characters.";
    let responseText = "";
    let receivedAssistantMessage = false;
    setMessages([]);
    try {
      await StoryService.stream(conversationId, { childId, characterIds, storyTitle: name.trim(), storyId: selectedStoryId ?? undefined, request }, {
        onChunk: chunk => {
          responseText += chunk;
          setContent(responseText);
        },
        onDraftUpdate: applyDraftMetadata,
        onToolMessage: appendAssistantMessage,
        onAssistantMessage: message => {
          receivedAssistantMessage = true;
          appendAssistantMessage(message);
        },
      });
      if (responseText.trim()) {
        setContent(responseText.trim());
        setNotice("Story generated. Review it and save when ready.");
      } else if (!receivedAssistantMessage) {
        throw new Error("The assistant returned no response.");
      }
    } catch (err) {
      setContent(previousContent);
      setError(err instanceof Error ? err.message : "Unable to generate the story.");
    } finally {
      setGenerating(false);
    }
  };

  const handleSave = async () => {
    if (!childId || !name.trim() || !content.trim()) {
      setError("Choose a child, add a story name, and generate or write story content before saving.");
      return;
    }
    setSaving(true); setError(""); setNotice("");
    const story: StoryInput = { childId, characterIds, name: name.trim(), description, content };
    try {
      if (selectedStoryId) {
        await StoryService.update(selectedStoryId, story);
        setNotice("Story saved. You can continue working on it any time.");
        if (id !== selectedStoryId) navigate(`/stories/${selectedStoryId}/edit`, { replace: true });
      } else {
        const saved = await StoryService.create(story);
        setNotice("Story saved. You can continue working on it any time.");
        setSelectedStoryId(saved.id);
        navigate(`/stories/${saved.id}/edit`, { replace: true });
      }
    } catch (err) { setError(err instanceof Error ? err.message : "Unable to save the story."); }
    finally { setSaving(false); }
  };

  const handleChat = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const prompt = chatPrompt.trim();
    if (!prompt || chatting) return;
    setError(""); setNotice(""); setChatPrompt(""); setChatting(true);
    const userMessage: ChatMessage = { id: crypto.randomUUID(), role: "user", content: prompt };
    const assistantMessage: ChatMessage = { id: crypto.randomUUID(), role: "assistant", content: "" };
    setMessages(previous => [...previous, userMessage, assistantMessage]);
    let responseText = "";
    let receivedAssistantMessage = false;
    const request = `Current story:\n${content}\n\nRequested change: ${prompt}`;
    const setAssistantText = (text: string) => setMessages(previous => previous.map(message => message.id === assistantMessage.id ? { ...message, content: text } : message));
    try {
      await StoryService.stream(conversationId, { childId, characterIds, storyTitle: name.trim(), storyId: selectedStoryId ?? undefined, request }, {
        onChunk: chunk => {
          responseText += chunk;
          setAssistantText(responseText);
        },
        onDraftUpdate: applyDraftMetadata,
        onToolMessage: message => setMessages(previous => {
          const assistantIndex = previous.findIndex(item => item.id === assistantMessage.id);
          const next = [...previous];
          next.splice(assistantIndex < 0 ? next.length : assistantIndex, 0, { id: crypto.randomUUID(), role: "assistant", content: message });
          return next;
        }),
        onAssistantMessage: message => {
          receivedAssistantMessage = true;
          setAssistantText(message);
        },
      });
      if (responseText.trim()) setContent(responseText.trim());
      else if (!receivedAssistantMessage) throw new Error("The assistant returned an empty response.");
    } catch (err) {
      setMessages(previous => previous.filter(message => message.id !== assistantMessage.id));
      setError(err instanceof Error ? err.message : "Unable to reach the story assistant.");
    } finally { setChatting(false); }
  };
  if (loading) return <div className="mx-auto max-w-5xl px-6 py-12 text-gray-500">Loading story builder…</div>;

  return (
    <div className="mx-auto max-w-5xl px-6 py-10">
      <Link to="/stories" className="inline-flex items-center gap-2 text-sm text-gray-500 hover:text-purple-700"><ArrowLeft size={16} /> Back to stories</Link>
      <motion.section initial={{ opacity: 0, y: 14 }} animate={{ opacity: 1, y: 0 }} className="mt-5 rounded-3xl bg-white p-6 shadow-sm md:p-9">
        <div className="flex items-center gap-3"><div className="rounded-xl bg-purple-100 p-3 text-purple-700"><BookOpen size={22} /></div><div><h1 className="text-3xl font-bold">{id ? "Continue your story" : "Build a story"}</h1><p className="mt-1 text-gray-500">Set the scene, choose the cast, and make it yours.</p></div></div>
        {children.length === 0 && <p className="mt-6 rounded-xl bg-amber-50 p-4 text-sm text-amber-800">Add a child profile before creating a story. <Link to="/children/new" className="font-semibold underline">Add a child</Link></p>}
        <div className="mt-8 grid gap-5 md:grid-cols-2">
          <div><label htmlFor="story-child" className="text-sm font-medium text-gray-700">For child</label><select id="story-child" value={childId} onChange={event => setChildId(event.target.value)} className={fieldClass} disabled={!children.length}><option value="" disabled>Select a child</option>{children.map(child => <option key={child.id} value={child.id}>{child.name}</option>)}</select></div>
          <div><label htmlFor="story-name" className="text-sm font-medium text-gray-700">Story name</label><input id="story-name" maxLength={160} value={name} onChange={event => setName(event.target.value)} placeholder="The moonlit meadow" className={fieldClass} /></div>
        </div>
        <div className="mt-5">
          <label className="text-sm font-medium text-gray-700">Characters <span className="font-normal text-gray-400">(optional, select any number)</span></label>
          <details className="group relative mt-1">
            <summary className="flex min-h-12 cursor-pointer list-none items-center justify-between gap-3 rounded-xl border border-gray-200 bg-white px-4 py-3 text-sm shadow-sm transition hover:border-purple-300 [&::-webkit-details-marker]:hidden"><span className={characterIds.length ? "truncate text-gray-800" : "text-gray-400"}>{characterIds.length ? characters.filter(character => characterIds.includes(character.id)).map(character => character.name).join(", ") || `${characterIds.length} selected` : "Choose characters"}</span><span className="flex shrink-0 items-center gap-2 text-xs text-gray-500">{characterIds.length} selected<ChevronDown size={16} className="transition group-open:rotate-180" /></span></summary>
            <div className="absolute z-20 mt-2 max-h-64 w-full overflow-y-auto rounded-xl border border-gray-200 bg-white p-2 shadow-lg ring-1 ring-black/5">
              {characters.length ? characters.map(character => {
                const selected = characterIds.includes(character.id);
                return <label key={character.id} className={`flex cursor-pointer items-center gap-3 rounded-lg px-3 py-2.5 text-sm transition ${selected ? "bg-purple-50 text-purple-900" : "text-gray-700 hover:bg-gray-50"}`}><input type="checkbox" checked={selected} onChange={() => setCharacterIds(previous => selected ? previous.filter(idValue => idValue !== character.id) : [...previous, character.id])} className="h-4 w-4 rounded border-gray-300 accent-purple-600" /><span>{character.icon} {character.name}</span>{selected && <Check size={15} className="ml-auto text-purple-700" />}</label>;
              }) : <div className="p-3 text-sm text-gray-500">No characters created yet. <Link to="/characters/new" className="font-medium text-purple-700">Create one</Link></div>}
            </div>
          </details>
        </div>
        <div className="mt-5"><div className="flex items-center justify-between"><label htmlFor="story-description" className="text-sm font-medium text-gray-700">Story description</label><span className="text-xs text-gray-400">{description.length}/4000</span></div><textarea id="story-description" maxLength={4000} rows={5} value={description} onChange={event => setDescription(event.target.value)} placeholder="Describe the kind of adventure, mood, or lesson you want in the story…" className={`${fieldClass} resize-y`} /></div>
        <div className="mt-6 flex flex-wrap justify-end gap-3 border-t pt-5"><Link to="/stories" className="rounded-xl border px-5 py-3 text-gray-600 hover:bg-gray-50">Cancel</Link><button type="button" onClick={handleGenerate} disabled={generating || !children.length} className="inline-flex items-center gap-2 rounded-xl bg-purple-100 px-5 py-3 font-medium text-purple-800 hover:bg-purple-200 disabled:opacity-60">{generating ? <LoaderCircle size={18} className="animate-spin" /> : <Sparkles size={18} />}{generating ? "Generating…" : "Generate story"}</button>{content && <button type="button" onClick={handleSave} disabled={saving} className="inline-flex items-center gap-2 rounded-xl bg-purple-600 px-5 py-3 font-medium text-white hover:bg-purple-700 disabled:opacity-60">{saving ? <LoaderCircle size={18} className="animate-spin" /> : <Save size={18} />}{saving ? "Saving…" : "Save story"}</button>}</div>
        {error && <p role="alert" className="mt-4 rounded-xl bg-red-50 p-4 text-sm text-red-700">{error}</p>}
        {notice && <p role="status" className="mt-4 rounded-xl bg-green-50 p-4 text-sm text-green-800">{notice}</p>}
      </motion.section>

      {(content || messages.length > 0) && (
        <div className={`mt-6 grid gap-6 ${content ? "lg:grid-cols-[1.1fr_.9fr]" : "grid-cols-1"}`}>
          {content && <motion.section initial={{ opacity: 0 }} animate={{ opacity: 1 }} className="rounded-3xl bg-white p-6 shadow-sm md:p-8"><h2 className="text-xl font-bold">{name || "Your story"}</h2><p className="mt-1 text-sm text-gray-500">A draft for {children.find(child => child.id === childId)?.name ?? "your child"}</p><MarkdownContent className="mt-5 text-gray-700">{content}</MarkdownContent><p className="mt-6 border-t pt-4 text-xs text-gray-400">Story draft</p></motion.section>}
          <motion.section initial={{ opacity: 0 }} animate={{ opacity: 1 }} className="flex min-h-[24rem] flex-col rounded-3xl bg-white p-6 shadow-sm md:p-7"><div className="flex items-center gap-3 border-b pb-4"><div className="rounded-lg bg-purple-100 p-2 text-purple-700"><MessageCircle size={19} /></div><div><h2 className="font-semibold">Story assistant</h2><p className="text-xs text-gray-500">Ask for a change to the story</p></div></div><div role="log" aria-label="Story assistant conversation" aria-live="polite" aria-busy={chatting || generating} className="max-h-[36rem] min-h-64 flex-1 space-y-3 overflow-y-auto py-4">{messages.length === 0 ? <p className="rounded-xl bg-purple-50 p-4 text-sm leading-6 text-purple-900">Try &ldquo;Make the ending funnier&rdquo; or &ldquo;Add a friendly dragon to the middle.&rdquo; The assistant will return a revised story draft.</p> : messages.map(message => <div key={message.id} className={`max-w-[90%] break-words rounded-2xl px-4 py-3 text-sm leading-6 ${message.role === "user" ? "ml-auto bg-purple-600 text-white" : "bg-gray-100 text-gray-700"}`}>{message.role === "assistant" && message.content ? <MarkdownContent className="[&_p]:mb-3 [&_p:last-child]:mb-0">{message.content}</MarkdownContent> : message.content || (chatting || generating ? <span className="inline-flex items-center gap-2 text-gray-500"><LoaderCircle size={14} className="animate-spin" /> Thinking...</span> : "")}</div>)}<div ref={chatEndRef} /></div><form onSubmit={handleChat} className="flex gap-2 border-t pt-4"><input value={chatPrompt} onChange={event => setChatPrompt(event.target.value)} disabled={chatting || generating} placeholder="How should we change it?" className="min-w-0 flex-1 rounded-xl border border-gray-200 px-4 py-3 text-sm outline-none focus:border-purple-500" /><button disabled={chatting || generating || !chatPrompt.trim()} aria-label="Send revision request" className="inline-flex items-center justify-center rounded-xl bg-purple-600 px-4 text-white hover:bg-purple-700 disabled:opacity-50">{chatting || generating ? <LoaderCircle size={18} className="animate-spin" /> : <Send size={18} />}</button></form><p className="mt-2 text-xs text-gray-400">Story text appears in the draft. Tool updates and questions appear here.</p></motion.section>
        </div>
      )}
    </div>
  );
}
