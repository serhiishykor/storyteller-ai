import { Link, Outlet } from "react-router-dom";
import { Sparkles } from "lucide-react";

export default function PublicLayout() {
  return (
    <div className="min-h-screen bg-gradient-to-b from-purple-50 via-white to-white">

      <header className="px-6 py-5">

        <div
          className="
            mx-auto
            flex
            max-w-7xl
            items-center
            justify-between
            rounded-2xl
            bg-white/80
            px-6
            py-3
            shadow-sm
            backdrop-blur-md
          "
        >

          {/* Logo */}
          <Link
            to="/"
            className="
              flex
              items-center
              gap-3
              text-xl
              font-bold
              text-gray-900
            "
          >

            <div
              className="
                rounded-xl
                bg-purple-100
                p-2
              "
            >
              <Sparkles
                size={22}
                className="text-purple-600"
              />
            </div>


            Storyteller

          </Link>



          {/* Navigation */}
          <nav className="flex items-center gap-3">

            <Link
              to="/login"
              className="
                rounded-xl
                px-4
                py-2
                text-gray-600
                transition
                hover:bg-gray-100
              "
            >
              Login
            </Link>


            <Link
              to="/register"
              className="
                rounded-xl
                bg-purple-600
                px-5
                py-2
                text-white
                transition
                hover:bg-purple-700
              "
            >
              Get Started
            </Link>

          </nav>

        </div>

      </header>


      <main>
        <Outlet />
      </main>

    </div>
  );
}