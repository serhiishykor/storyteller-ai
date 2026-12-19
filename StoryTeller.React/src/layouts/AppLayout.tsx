import { Outlet, NavLink } from "react-router-dom";
import {
  Sparkles,
  BookOpen,
  Users,
  Drama,
} from "lucide-react";


export default function AppLayout() {
  return (
    <div className="min-h-screen bg-gray-50">

      <header className="sticky top-0 z-10 px-6 py-4">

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
          <NavLink
            to="/"
            className="
              flex
              items-center
              gap-2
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
                className="text-purple-600"
                size={22}
              />
            </div>

            Storyteller

          </NavLink>



          {/* Navigation */}
          <nav className="flex items-center gap-2">

            <NavLink
              to="/stories"
              className={({isActive}) =>
                `
                flex
                items-center
                gap-2
                rounded-xl
                px-4
                py-2
                transition
                ${
                  isActive
                    ? "bg-purple-100 text-purple-700"
                    : "text-gray-600 hover:bg-gray-100"
                }
                `
              }
            >
              <BookOpen size={18}/>
              Stories
            </NavLink>

            <NavLink
              to="/characters"
              className={({isActive}) => `flex items-center gap-2 rounded-xl px-4 py-2 transition ${isActive ? "bg-purple-100 text-purple-700" : "text-gray-600 hover:bg-gray-100"}`}
            >
              <Drama size={18}/>
              Characters
            </NavLink>

            <NavLink
              to="/family"
              className={({isActive}) =>
                `
                flex
                items-center
                gap-2
                rounded-xl
                px-4
                py-2
                transition
                ${
                  isActive
                    ? "bg-purple-100 text-purple-700"
                    : "text-gray-600 hover:bg-gray-100"
                }
                `
              }
            >
              <Users size={18}/>
              Family
            </NavLink>

          </nav>

        </div>

      </header>


      <main>
        <Outlet />
      </main>

    </div>
  );
}
