import { Link } from "react-router-dom";
import { Sparkles, Home } from "lucide-react";
import { motion } from "framer-motion";

export default function NotFoundPage() {
  return (
    <div className="flex min-h-[70vh] items-center justify-center px-6">

      <motion.div
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        className="
          max-w-md
          rounded-3xl
          bg-white
          p-10
          text-center
          shadow-xl
        "
      >

        <div
          className="
            mx-auto
            flex
            h-20
            w-20
            items-center
            justify-center
            rounded-3xl
            bg-purple-100
          "
        >
          <Sparkles
            size={40}
            className="text-purple-600"
          />
        </div>


        <h1 className="mt-6 text-5xl font-bold">
          404
        </h1>


        <h2 className="mt-3 text-2xl font-bold">
          Lost in a magical forest?
        </h2>


        <p className="mt-3 text-gray-500">
          Looks like this page doesn't exist.
          Maybe a tiny dragon hid it somewhere.
        </p>


        <Link
          to="/"
          className="
            mt-8
            inline-flex
            items-center
            gap-2
            rounded-xl
            bg-purple-600
            px-6
            py-3
            text-white
            transition
            hover:bg-purple-700
          "
        >
          <Home size={18}/>
          Back home
        </Link>

      </motion.div>

    </div>
  );
}