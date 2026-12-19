import {
  User,
  Baby,
  Plus,
  Heart,
  Drama,
  Pencil,
  LogOut,
} from "lucide-react";
import { motion } from "framer-motion";
import { useEffect, useState, type FormEvent } from "react";
import { Link, useNavigate } from "react-router-dom";
import UserService from "../services/UserService";
import ChildService, { type ChildProfile } from "../services/ChildService";

function getAge(birthday: string): number {
  const birthDate = new Date(`${birthday}T00:00:00`);
  const today = new Date();
  let age = today.getFullYear() - birthDate.getFullYear();
  const birthdayHasPassed = today.getMonth() > birthDate.getMonth()
    || (today.getMonth() === birthDate.getMonth() && today.getDate() >= birthDate.getDate());
  if (!birthdayHasPassed) age -= 1;
  return age;
}

export default function FamilyPage() {
  const navigate = useNavigate();
  const [profile, setProfile] = useState({ name: "", email: "" });
  const [password, setPassword] = useState("");
  const [saved, setSaved] = useState(false);
  const [error, setError] = useState("");
  const [children, setChildren] = useState<ChildProfile[]>([]);

  useEffect(() => {
    UserService.getProfile()
      .then(user => setProfile({ name: user.name, email: user.email }))
      .catch(err => setError(err instanceof Error ? err.message : "Unable to load your profile."));
    ChildService.getAll().then(setChildren).catch(err => setError(err instanceof Error ? err.message : "Unable to load children."));
  }, []);

  const handleSave = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setError(""); setSaved(false);
    try {
      const updated = await UserService.updateProfile(profile.name, profile.email, password || undefined);
      setProfile({ name: updated.name, email: updated.email });
      setPassword(""); setSaved(true);
    } catch (err) { setError(err instanceof Error ? err.message : "Unable to save your profile."); }
  };

  const handleLogout = async () => {
    try { await UserService.logout(); navigate("/login"); }
    catch (err) { setError(err instanceof Error ? err.message : "Unable to log out."); }
  };


  return (
    <div className="mx-auto max-w-6xl px-8 py-10">

      <h1 className="text-4xl font-bold">
        Family ✨
      </h1>

      <p className="mt-2 text-gray-500">
        Manage your account and personalize stories for every child.
      </p>


      {/* Parent profile */}
      <motion.section
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        className="mt-8 rounded-3xl bg-white p-6 shadow"
      >

        <div className="flex w-full items-center justify-between">

          <div className="flex items-center gap-3">

            <User className="text-purple-600" />

            <h2 className="text-2xl font-bold">
              Parent profile
            </h2>

          </div>


        </div>


        <form onSubmit={handleSave}>
        <div className="mt-6 grid gap-4 md:grid-cols-2">

          <div>

            <label className="text-sm text-gray-500">
              Name
            </label>

            <input
              aria-label="Name"
              autoComplete="name"
              required
              value={profile.name}
              onChange={(event) => { setProfile({ ...profile, name: event.target.value }); setSaved(false); }}
              className="mt-1 w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500"
            />

          </div>


          <div>

            <label className="text-sm text-gray-500">
              Email
            </label>

            <input
              aria-label="Email"
              type="email"
              autoComplete="email"
              required
              value={profile.email}
              onChange={(event) => { setProfile({ ...profile, email: event.target.value }); setSaved(false); }}
              className="mt-1 w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500"
            />

          </div>

        </div>

        <div className="mt-4 grid gap-4 md:grid-cols-2">
          <div>
            <label htmlFor="new-password" className="text-sm text-gray-500">New password</label>
            <input
              id="new-password"
              type="password"
              autoComplete="new-password"
              minLength={8}
              placeholder="Leave blank to keep your current password"
              value={password}
              onChange={(event) => { setPassword(event.target.value); setSaved(false); }}
              className="mt-1 w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500"
            />
          </div>
        </div>

        <div className="mt-5 flex items-center gap-4">
          <button type="submit" className="rounded-xl bg-purple-600 px-5 py-3 font-medium text-white transition hover:bg-purple-700">
            Save changes
          </button>
          {saved && <span role="status" className="text-sm text-green-700">Profile updated.</span>}
          <button
            type="button"
            onClick={handleLogout}
            className="ml-auto flex items-center gap-2 rounded-xl border border-red-200 px-4 py-3 text-red-600 transition hover:bg-red-50"
          >
            <LogOut size={18} />
            Logout
          </button>
        </div>
        {error && <p role="alert" className="mt-3 text-sm text-red-600">{error}</p>}
        </form>

      </motion.section>



      {/* Children */}
      <section className="mt-10">

        <div className="flex items-center justify-between">

          <div className="flex items-center gap-3">

            <Baby className="text-purple-600" />

            <h2 className="text-2xl font-bold">
              Children
            </h2>

          </div>


          <button
            type="button"
            onClick={() => navigate("/children/new")}
            className="
              flex items-center gap-2
              rounded-xl
              bg-purple-600
              px-5 py-3
              text-white
              hover:bg-purple-700
            "
          >

            <Plus size={18} />

            Add child

          </button>

        </div>



        <div className="mt-6 space-y-6">

          {children.map((child) => (

            <motion.div
              key={child.id}
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              className="rounded-3xl bg-white p-6 shadow"
            >

              <div className="flex items-start justify-between">

                <div className="flex items-center gap-4">

                  <div className="text-5xl">
                    {child.gender === "Female" ? "👧" : child.gender === "Male" ? "👦" : child.gender === "NonBinary" ? "🧑‍🎨" : "👶"}
                  </div>


                  <div>

                    <h3 className="text-3xl font-bold">
                      {child.name}
                    </h3>

                    <p className="text-gray-500">
                      Birthday: {child.birthday} ({getAge(child.birthday)} years old)
                    </p>

                  </div>

                </div>


                <button
                  type="button"
                  aria-label={`Edit ${child.name}'s profile`}
                  onClick={() => navigate(`/children/${child.id}/edit`)}
                  className="
                    rounded-xl
                    p-2
                    hover:bg-gray-100
                  "
                >

                  <Pencil size={18} />

                </button>

              </div>



              {/* Interests */}
              <div className="mt-6">

                <h4 className="flex items-center gap-2 font-semibold">

                  <Heart
                    size={18}
                    className="text-purple-600"
                  />

                  Favorite topics

                </h4>


                <div className="mt-2 rounded-xl bg-purple-50 p-4 text-gray-700">

                  {child.favoriteTopics.length ? child.favoriteTopics.join(", ") : "No favourite topics added yet."}

                </div>

              </div>



              {/* Characters */}
              <div className="mt-6">

                <h4 className="flex items-center gap-2 font-semibold">

                  <Drama
                    size={18}
                    className="text-purple-600"
                  />

                  Favorite characters

                </h4>


                <div className="mt-3 flex flex-wrap gap-3">

                  {child.favoriteCharacters.map((character) => (

                    <div
                      key={character}
                      className="
                        flex items-center gap-2
                        rounded-2xl
                        bg-gray-100
                        px-4 py-3
                      "
                    >

                      <span className="font-medium">{character}</span>

                    </div>

                  ))}



                  <Link
                    to="/characters/new"
                    className="
                      flex items-center gap-2
                      rounded-2xl
                      border border-dashed
                      px-4 py-3
                      text-purple-700
                      transition hover:border-purple-300 hover:bg-purple-50
                    "
                  >

                    <Plus size={16} />

                    Create a character

                  </Link>

                </div>

              </div>


            </motion.div>

          ))}
          {children.length === 0 && <p className="rounded-2xl border border-dashed bg-white p-8 text-center text-gray-500">No child profiles yet. Add a child to personalize their stories.</p>}

        </div>

      </section>


    </div>
  );
}
