import { BookOpen, Plus, Sparkles } from "lucide-react";
import { motion } from "framer-motion";
import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import ChildService, { type ChildProfile } from "../services/ChildService";
import StoryService, { type StoryProfile } from "../services/StoryService";
import MarkdownContent from "../components/MarkdownContent";

export default function StoriesPage() {
  const [stories, setStories] = useState<StoryProfile[]>([]);
  const [children, setChildren] = useState<ChildProfile[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    Promise.all([StoryService.getAll(), ChildService.getAll()])
      .then(([savedStories, savedChildren]) => { setStories(savedStories); setChildren(savedChildren); })
      .catch(err => setError(err instanceof Error ? err.message : "Unable to load your stories."))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="mx-auto max-w-5xl px-6 py-12 text-gray-500">Loading stories…</div>;

  return (
    <div className="mx-auto max-w-5xl px-6 py-10">
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div><h1 className="text-4xl font-bold">Stories ✨</h1><p className="mt-2 text-gray-500">Create and continue personalized stories for your children.</p></div>
        <Link to="/stories/new" className="inline-flex items-center gap-2 rounded-xl bg-purple-600 px-5 py-3 font-medium text-white hover:bg-purple-700"><Plus size={18} /> New story</Link>
      </div>
      {error && <p role="alert" className="mt-6 rounded-xl bg-red-50 p-4 text-sm text-red-700">{error}</p>}
      {!error && stories.length === 0 && <div className="mt-8 rounded-3xl border border-dashed bg-white p-12 text-center"><BookOpen className="mx-auto text-purple-500" size={32} /><h2 className="mt-3 text-xl font-semibold">Your storybook is waiting</h2><p className="mt-1 text-gray-500">Start a story for one of your children and keep building it over time.</p><Link to="/stories/new" className="mt-5 inline-flex items-center gap-2 rounded-xl bg-purple-600 px-5 py-3 text-white hover:bg-purple-700"><Sparkles size={17} /> Create your first story</Link></div>}
      <div className="mt-8 grid gap-4 md:grid-cols-2">
        {stories.map(story => (
          <motion.article key={story.id} initial={{ opacity: 0, y: 10 }} animate={{ opacity: 1, y: 0 }} className="rounded-2xl bg-white p-6 shadow-sm">
            <div className="flex items-start justify-between gap-3"><div><p className="text-sm font-medium text-purple-700">{children.find(child => child.id === story.childId)?.name ?? "Child"}</p><h2 className="mt-1 text-xl font-semibold">{story.name}</h2></div><BookOpen className="shrink-0 text-purple-500" size={21} /></div>
            <MarkdownContent className="mt-3 max-h-24 overflow-hidden text-sm text-gray-600 [&_p]:mb-2 [&_h1]:mt-0 [&_h2]:mt-0 [&_h3]:mt-0 [&_ul]:mb-2 [&_ol]:mb-2">{story.content || story.description || "Your story is ready to continue."}</MarkdownContent>
            <div className="mt-5 flex items-center justify-between border-t pt-4"><span className="text-xs text-gray-500">Updated {new Date(story.updatedAtUtc).toLocaleDateString()}</span><Link to={`/stories/${story.id}/edit`} className="rounded-lg px-3 py-2 text-sm font-medium text-purple-700 hover:bg-purple-50">Continue story</Link></div>
          </motion.article>
        ))}
      </div>
    </div>
  );
}
