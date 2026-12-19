import { ArrowLeft, Pencil, Plus, Sparkles } from "lucide-react";
import { motion } from "framer-motion";
import { useEffect, useState, type FormEvent } from "react";
import { Link, useLocation, useNavigate, useParams } from "react-router-dom";
import CharacterService, { type CharacterInput, type CharacterProfile } from "../services/CharacterService";

const icons = ["🦄", "🐉", "🦊", "🐻", "🐰", "🦁", "🐼", "🐸", "🦋", "🧚", "🦸", "🧙", "🚀", "⭐", "🐢", "🐱"];
const emptyCharacter: CharacterInput = { name: "", type: "", icon: icons[0], description: "" };
const fieldClass = "mt-1 w-full rounded-xl border border-gray-200 px-4 py-3 outline-none focus:border-purple-500";

export default function CharacterPage() {
  const { id } = useParams();
  const location = useLocation();
  const isNew = location.pathname.endsWith("/new");
  const navigate = useNavigate();
  const [character, setCharacter] = useState<CharacterInput>(emptyCharacter);
  const [characters, setCharacters] = useState<CharacterProfile[]>([]);
  const [loading, setLoading] = useState(() => Boolean(id) || !isNew);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    if (id) {
      CharacterService.get(id).then(({ name, type, icon, description }) => setCharacter({ name, type, icon, description }))
        .catch(err => setError(err instanceof Error ? err.message : "Unable to load the character."))
        .finally(() => setLoading(false));
      return;
    }
    if (isNew) return;
    CharacterService.getAll().then(setCharacters)
      .catch(err => setError(err instanceof Error ? err.message : "Unable to load characters."))
      .finally(() => setLoading(false));
  }, [id, isNew]);

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault(); setError(""); setSaving(true);
    try {
      if (id) await CharacterService.update(id, character);
      else await CharacterService.create(character);
      navigate("/characters");
    } catch (err) { setError(err instanceof Error ? err.message : "Unable to save the character."); }
    finally { setSaving(false); }
  };

  const isForm = Boolean(id) || isNew;
  if (loading) return <div className="mx-auto max-w-5xl px-6 py-12 text-gray-500">Loading characters…</div>;

  if (!isForm) return (
    <div className="mx-auto max-w-5xl px-6 py-10">
      <div className="flex flex-wrap items-end justify-between gap-4"><div><h1 className="text-4xl font-bold">Characters ✨</h1><p className="mt-2 text-gray-500">Create characters to bring into your child’s stories.</p></div><Link to="/characters/new" className="flex items-center gap-2 rounded-xl bg-purple-600 px-5 py-3 text-white hover:bg-purple-700"><Plus size={18} /> Create character</Link></div>
      {error && <p role="alert" className="mt-6 text-sm text-red-600">{error}</p>}
      {characters.length === 0 && !error ? <p className="mt-8 rounded-2xl border border-dashed bg-white p-10 text-center text-gray-500">No characters yet. Create one to get started.</p> : <div className="mt-8 grid gap-4 sm:grid-cols-2 lg:grid-cols-3">{characters.map(item => <motion.article key={item.id} initial={{ opacity: 0, y: 12 }} animate={{ opacity: 1, y: 0 }} className="rounded-2xl bg-white p-5 shadow-sm"><div className="flex items-start justify-between"><span className="text-4xl" aria-hidden="true">{item.icon}</span><Link to={`/characters/${item.id}/edit`} aria-label={`Edit ${item.name}`} className="rounded-lg p-2 text-gray-500 hover:bg-gray-100"><Pencil size={17} /></Link></div><h2 className="mt-4 text-xl font-semibold">{item.name}</h2><p className="text-sm text-purple-700">{item.type}</p>{item.description && <p className="mt-3 line-clamp-3 whitespace-pre-wrap text-sm text-gray-600">{item.description}</p>}</motion.article>)}</div>}
    </div>
  );

  return (
    <div className="mx-auto max-w-3xl px-6 py-10">
      <Link to="/characters" className="inline-flex items-center gap-2 text-sm text-gray-500 hover:text-purple-700"><ArrowLeft size={16} /> Back to characters</Link>
      <motion.section initial={{ opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }} className="mt-5 rounded-3xl bg-white p-6 shadow md:p-9">
        <div className="flex items-center gap-3"><Sparkles className="text-purple-600" /><div><h1 className="text-3xl font-bold">{id ? "Edit character" : "Create a character"}</h1><p className="mt-1 text-gray-500">Give a story character their own look and personality.</p></div></div>
        <form onSubmit={handleSubmit} className="mt-8 space-y-5">
          <div><label htmlFor="character-name" className="text-sm font-medium text-gray-700">Name</label><input id="character-name" required maxLength={100} value={character.name} onChange={event => setCharacter({ ...character, name: event.target.value })} className={fieldClass} /></div>
          <div><label htmlFor="character-type" className="text-sm font-medium text-gray-700">Type</label><input id="character-type" required maxLength={100} placeholder="Animal, Dragon, Superhero" value={character.type} onChange={event => setCharacter({ ...character, type: event.target.value })} className={fieldClass} /></div>
          <fieldset><legend className="text-sm font-medium text-gray-700">Choose an icon</legend><div className="mt-2 grid grid-cols-8 gap-2 sm:grid-cols-10">{icons.map(icon => <button key={icon} type="button" aria-label={`Choose ${icon}`} aria-pressed={character.icon === icon} onClick={() => setCharacter({ ...character, icon })} className={`rounded-xl border p-2 text-2xl transition hover:bg-purple-50 ${character.icon === icon ? "border-purple-500 bg-purple-50 ring-2 ring-purple-200" : "border-gray-200"}`}>{icon}</button>)}</div></fieldset>
          <div><label htmlFor="character-description" className="text-sm font-medium text-gray-700">Description</label><textarea id="character-description" maxLength={2000} rows={7} placeholder="Describe your character’s appearance, personality, and story…" value={character.description} onChange={event => setCharacter({ ...character, description: event.target.value })} className={`${fieldClass} resize-y`} /><p className="mt-1 text-right text-xs text-gray-500">{character.description.length}/2000</p></div>
          {error && <p role="alert" className="text-sm text-red-600">{error}</p>}
          <div className="flex justify-end gap-3 border-t pt-5"><Link to="/characters" className="rounded-xl border px-5 py-3 text-gray-600 hover:bg-gray-50">Cancel</Link><button disabled={saving} className="rounded-xl bg-purple-600 px-5 py-3 font-medium text-white hover:bg-purple-700 disabled:opacity-60">{saving ? "Saving…" : "Save character"}</button></div>
        </form>
      </motion.section>
    </div>
  );
}
