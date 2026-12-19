import { useState, type FormEvent } from "react";
import { Link, useNavigate } from "react-router-dom";
import { motion } from "framer-motion";
import { Sparkles } from "lucide-react";
import UserService from "../services/UserService";

export default function RegisterPage() {
  const navigate = useNavigate();
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);

  const handleRegister = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault(); setError("");
    if (password !== confirmPassword) { setError("Passwords do not match."); return; }
    setSubmitting(true);
    try { await UserService.register(name, email, password); navigate("/stories"); }
    catch (err) { setError(err instanceof Error ? err.message : "Unable to create your account."); }
    finally { setSubmitting(false); }
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-gradient-to-b from-purple-50 to-white px-6">
      <motion.div initial={{ opacity: 0, y: 20 }} animate={{ opacity: 1, y: 0 }} className="w-full max-w-lg rounded-3xl bg-white p-10 shadow-xl">
        <div className="flex justify-center"><Sparkles className="h-12 w-12 text-purple-600" /></div>
        <h1 className="mt-6 text-center text-3xl font-bold">Create your account</h1>
        <p className="mt-2 text-center text-gray-500">Start creating magical stories for your children</p>
        <form onSubmit={handleRegister} className="mt-8 space-y-4">
          <input autoComplete="name" required maxLength={100} value={name} onChange={event => setName(event.target.value)} placeholder="Your name" className="w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500" />
          <input type="email" autoComplete="email" required value={email} onChange={event => setEmail(event.target.value)} placeholder="Email" className="w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500" />
          <input type="password" autoComplete="new-password" minLength={8} required value={password} onChange={event => setPassword(event.target.value)} placeholder="Password (at least 8 characters)" className="w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500" />
          <input type="password" autoComplete="new-password" required value={confirmPassword} onChange={event => setConfirmPassword(event.target.value)} placeholder="Confirm password" className="w-full rounded-xl border px-4 py-3 outline-none focus:border-purple-500" />
          {error && <p role="alert" className="text-sm text-red-600">{error}</p>}
          <button disabled={submitting} className="mt-4 w-full rounded-xl bg-purple-600 py-3 text-white transition hover:bg-purple-700 disabled:opacity-60">{submitting ? "Creating account…" : "Create Account"}</button>
        </form>
        <div className="mt-6 text-center text-sm text-gray-500">Already have an account? <Link to="/login" className="text-purple-600 hover:underline">Login</Link></div>
      </motion.div>
    </div>
  );
}
