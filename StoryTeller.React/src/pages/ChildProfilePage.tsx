import { ArrowLeft, ChevronDown, Sparkles } from "lucide-react";
import { motion } from "framer-motion";
import { useEffect, useRef, useState, type FormEvent } from "react";
import { Link, useNavigate, useParams } from "react-router-dom";
import ChildService, { type ChildProfileInput } from "../services/ChildService";
import CharacterService, { type CharacterProfile } from "../services/CharacterService";

const emptyProfile: ChildProfileInput = { name: "", gender: "Unspecified", birthday: "", favoriteTopics: [], favoriteCharacters: [] };
const fieldClass = "mt-1 w-full rounded-xl border border-gray-200 px-4 py-3 outline-none focus:border-purple-500";

export default function ChildProfilePage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const characterDropdownRef = useRef<HTMLDetailsElement>(null);
  const [profile, setProfile] = useState<ChildProfileInput>(emptyProfile);
  const [topics, setTopics] = useState("");
  const [characters, setCharacters] = useState<CharacterProfile[]>([]);
  const [loading, setLoading] = useState(Boolean(id));
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    const closeOnOutsideClick = (event: PointerEvent) => {
      if (!characterDropdownRef.current?.contains(event.target as Node)) {
        characterDropdownRef.current?.removeAttribute("open");
      }
    };

    document.addEventListener("pointerdown", closeOnOutsideClick);
    return () => document.removeEventListener("pointerdown", closeOnOutsideClick);
  }, []);

  useEffect(() => {
    CharacterService.getAll()
      .then(setCharacters)
      .catch(err => setError(err instanceof Error ? err.message : "Unable to load characters."));
  }, []);

  useEffect(() => {
    if (!id) return;
    ChildService.get(id).then(child => {
      setProfile({ name: child.name, gender: child.gender, birthday: child.birthday, favoriteTopics: child.favoriteTopics, favoriteCharacters: child.favoriteCharacters.slice(0, 5) });
      setTopics(child.favoriteTopics.join(", "));
    }).catch(err => setError(err instanceof Error ? err.message : "Unable to load the child profile.")).finally(() => setLoading(false));
  }, [id]);

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault(); setError(""); setSaving(true);
    const payload = { ...profile, favoriteTopics: topics.split(",").map(value => value.trim()).filter(Boolean) };
    try {
      if (id) await ChildService.update(id, payload);
      else await ChildService.create(payload);
      navigate("/family");
    } catch (err) { setError(err instanceof Error ? err.message : "Unable to save the child profile."); }
    finally { setSaving(false); }
  };

  if (loading) return <div className="mx-auto max-w-3xl px-6 py-12 text-gray-500">Loading child profile…</div>;

  return (
    <div className="mx-auto max-w-3xl px-6 py-10">
      <Link to="/family" className="inline-flex items-center gap-2 text-sm text-gray-500 hover:text-purple-700"><ArrowLeft size={16} /> Back to family</Link>
      <motion.section initial={{ opacity: 0, y: 16 }} animate={{ opacity: 1, y: 0 }} className="mt-5 rounded-3xl bg-white p-6 shadow md:p-9">
        <div className="flex items-center gap-3"><Sparkles className="text-purple-600" /><div><h1 className="text-3xl font-bold">{id ? "Edit child profile" : "Add a child"}</h1><p className="mt-1 text-gray-500">Personalize the stories made just for them.</p></div></div>
        <form onSubmit={handleSubmit} className="mt-8 space-y-5">
          <div><label htmlFor="child-name" className="text-sm font-medium text-gray-700">Name</label><input id="child-name" required maxLength={100} autoComplete="off" value={profile.name} onChange={event => setProfile({ ...profile, name: event.target.value })} className={fieldClass} /></div>
          <div className="grid gap-5 md:grid-cols-2">
            <div><label htmlFor="child-gender" className="text-sm font-medium text-gray-700">Gender</label><select id="child-gender" value={profile.gender} onChange={event => setProfile({ ...profile, gender: event.target.value as ChildProfileInput["gender"] })} className={fieldClass}><option value="Unspecified">Prefer not to say</option><option value="Female">Girl</option><option value="Male">Boy</option><option value="NonBinary">Non-binary</option></select></div>
            <div><label htmlFor="child-birthday" className="text-sm font-medium text-gray-700">Birthday</label><input id="child-birthday" type="date" required max={new Date().toISOString().slice(0, 10)} value={profile.birthday} onChange={event => setProfile({ ...profile, birthday: event.target.value })} className={fieldClass} /></div>
          </div>
          <div><label htmlFor="child-topics" className="text-sm font-medium text-gray-700">Favourite topics</label><input id="child-topics" placeholder="Unicorns, Fairy, Animals" value={topics} onChange={event => setTopics(event.target.value)} className={fieldClass} /><p className="mt-1 text-xs text-gray-500">Separate topics with commas.</p></div>
          <div>
            <label className="text-sm font-medium text-gray-700">Favourite characters</label>
            <details ref={characterDropdownRef} className="group relative mt-1">
              <summary className="flex min-h-12 cursor-pointer list-none items-center justify-between gap-3 rounded-xl border border-gray-200 bg-white px-4 py-3 text-left shadow-sm outline-none transition hover:border-purple-300 focus-visible:ring-2 focus-visible:ring-purple-300 [&::-webkit-details-marker]:hidden">
                <span className={profile.favoriteCharacters.length ? "truncate text-gray-800" : "text-gray-400"}>
                  {profile.favoriteCharacters.length
                    ? profile.favoriteCharacters.join(", ")
                    : characters.length ? "Choose up to five characters" : "No characters created yet"}
                </span>
                <span className="flex shrink-0 items-center gap-2 text-xs text-gray-500">
                  {profile.favoriteCharacters.length}/5
                  <ChevronDown size={16} className="transition group-open:rotate-180" />
                </span>
              </summary>
              <div className="absolute z-20 mt-2 max-h-60 w-full overflow-y-auto rounded-xl border border-gray-200 bg-white p-2 shadow-lg ring-1 ring-black/5">
                {characters.length ? characters.map(character => {
                  const selected = profile.favoriteCharacters.includes(character.name);
                  const atLimit = profile.favoriteCharacters.length >= 5;
                  return (
                    <label key={character.id} className={`flex cursor-pointer items-center gap-3 rounded-lg px-3 py-2.5 text-sm transition ${selected ? "bg-purple-50 text-purple-900" : "text-gray-700 hover:bg-gray-50"} ${!selected && atLimit ? "cursor-not-allowed opacity-45" : ""}`}>
                      <input
                        type="checkbox"
                        checked={selected}
                        disabled={!selected && atLimit}
                        onChange={event => setProfile({
                          ...profile,
                          favoriteCharacters: event.target.checked
                            ? [...profile.favoriteCharacters, character.name].slice(0, 5)
                            : profile.favoriteCharacters.filter(name => name !== character.name),
                        })}
                        className="h-4 w-4 rounded border-gray-300 accent-purple-600 focus:ring-purple-500"
                      />
                      <span className="min-w-0 flex-1 truncate">{character.icon} {character.name}</span>
                      {selected && <span className="text-xs font-medium text-purple-700">Selected</span>}
                    </label>
                  );
                }) : <p className="px-3 py-3 text-sm text-gray-500">Create a character to add it here.</p>}
              </div>
            </details>
            <p className="mt-1 text-xs text-gray-500">Select up to five characters from your collection.</p>
            <Link to="/characters/new" className="mt-3 inline-flex rounded-xl border border-purple-200 px-4 py-2 text-sm font-medium text-purple-700 hover:bg-purple-50">Create a character</Link>
          </div>
          {error && <p role="alert" className="text-sm text-red-600">{error}</p>}
          <div className="flex justify-end gap-3 border-t pt-5"><Link to="/family" className="rounded-xl border px-5 py-3 text-gray-600 hover:bg-gray-50">Cancel</Link><button disabled={saving} className="rounded-xl bg-purple-600 px-5 py-3 font-medium text-white hover:bg-purple-700 disabled:opacity-60">{saving ? "Saving…" : "Save profile"}</button></div>
        </form>
      </motion.section>
    </div>
  );
}
