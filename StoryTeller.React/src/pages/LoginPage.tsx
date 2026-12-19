import { useState, type FormEvent } from "react";
import { Link, useNavigate } from "react-router-dom";
import { Sparkles } from "lucide-react";
import { motion } from "framer-motion";
import UserService from "../services/UserService";

export default function LoginPage() {
  const navigate = useNavigate();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);

  const handleLogin = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault(); setError(""); setSubmitting(true);
    try { await UserService.login(email, password); navigate("/stories"); }
    catch (err) { setError(err instanceof Error ? err.message : "Unable to log in."); }
    finally { setSubmitting(false); }
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-gradient-to-b from-purple-50 to-white px-6">
      <motion.div initial={{ opacity: 0, y: 20 }} animate={{ opacity: 1, y: 0 }} className="w-full max-w-md rounded-3xl bg-white p-8 shadow-xl">
        <div className="mb-8 flex justify-center"><Sparkles className="h-12 w-12 text-purple-600" /></div>
        <h1 className="text-center text-3xl font-bold">Welcome back</h1>
        <p className="mt-2 text-center text-gray-500">Continue your magical adventures</p>
        <form onSubmit={handleLogin} className="mt-8 space-y-4">
          <input type="email" autoComplete="email" required value={email} onChange={event => setEmail(event.target.value)} placeholder="Email" className="w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500" />
          <input type="password" autoComplete="current-password" required value={password} onChange={event => setPassword(event.target.value)} placeholder="Password" className="w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500" />
          {error && <p role="alert" className="text-sm text-red-600">{error}</p>}
          <button disabled={submitting} className="w-full rounded-xl bg-purple-600 py-3 text-white transition hover:bg-purple-700 disabled:opacity-60">{submitting ? "Logging in…" : "Login"}</button>
        </form>
        <div className="mt-6 text-center text-sm text-gray-500">Don't have an account? <Link to="/register" className="text-purple-600 hover:underline">Create one</Link></div>
      </motion.div>
    </div>
  );
}
