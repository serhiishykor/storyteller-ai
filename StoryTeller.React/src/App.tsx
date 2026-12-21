import {
  BrowserRouter,
  Routes,
  Route
} from "react-router-dom";

import AppLayout from "./layouts/AppLayout";
import PublicLayout from "./layouts/PublicLayout";

import LandingPage from "./pages/LandingPage";
import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import StoriesPage from "./pages/StoriesPage";
import StoryBuilderPage from "./pages/StoryBuilderPage";
import FamilyPage from "./pages/FamilyPage";
import ChildProfilePage from "./pages/ChildProfilePage";
import CharacterPage from "./pages/CharacterPage";
import NotFoundPage from "./pages/NotFoundPage";

export default function App() {

  return (
    <BrowserRouter>
      <Routes>
        <Route element={<AppLayout />}>
          <Route
            path="/stories"
            element={<StoriesPage />}
          />
          <Route path="/stories/new" element={<StoryBuilderPage />} />
          <Route path="/stories/:id/edit" element={<StoryBuilderPage />} />

          <Route
            path="/family"
            element={<FamilyPage />}
          />
          <Route path="/children/new" element={<ChildProfilePage />} />
          <Route path="/children/:id/edit" element={<ChildProfilePage />} />
          <Route path="/characters" element={<CharacterPage key="characters-list" />} />
          <Route path="/characters/new" element={<CharacterPage key="new-character" />} />
          <Route path="/characters/:id/edit" element={<CharacterPage />} />
        </Route>

        <Route element={<PublicLayout />}>
            <Route
                path="/"
                element={<LandingPage />}
            />

            <Route
                path="/login"
                element={<LoginPage />}
            />

            <Route
                path="/register"
                element={<RegisterPage />}
            />

            <Route
                path="*"
                element={<NotFoundPage />}
            />
        </Route>

      </Routes>
    </BrowserRouter>
  );
}
