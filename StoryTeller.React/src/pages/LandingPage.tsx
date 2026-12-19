import { Link } from "react-router-dom";
import {
  Sparkles,
  BookOpen,
  Users,
  WandSparkles,
} from "lucide-react";
import { motion } from "framer-motion";


export default function LandingPage() {
  return (
    <div>

      {/* Hero */}
      <section
        className="
          flex
          min-h-[calc(100vh-96px)]
          items-center
          justify-center
          px-6
        "
      >

        <motion.div
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          className="
            mx-auto
            max-w-4xl
            text-center
          "
        >

          <div
            className="
              mx-auto
              flex
              w-fit
              items-center
              gap-2
              rounded-full
              bg-purple-100
              px-4
              py-2
              text-sm
              font-medium
              text-purple-700
            "
          >
            <Sparkles size={16} />

            AI-powered storytelling

          </div>



          <h1
            className="
              mt-8
              text-5xl
              font-bold
              leading-tight
              text-gray-900
              md:text-6xl
            "
          >
            Create magical stories
            <br />
            with AI ✨
          </h1>



          <p
            className="
              mx-auto
              mt-6
              max-w-2xl
              text-lg
              text-gray-500
            "
          >
            Create personalized adventures for your children
            with unique characters, worlds and stories
            tailored to their imagination.
          </p>



          <div
            className="
              mt-8
              flex
              justify-center
              gap-4
            "
          >

            <Link
              to="/register"
              className="
                rounded-xl
                bg-purple-600
                px-6
                py-3
                font-medium
                text-white
                transition
                hover:bg-purple-700
              "
            >
              Start creating
            </Link>


            <Link
              to="/login"
              className="
                rounded-xl
                border
                border-gray-200
                px-6
                py-3
                font-medium
                text-gray-700
                transition
                hover:bg-gray-50
              "
            >
              Login
            </Link>

          </div>


        </motion.div>

      </section>



      {/* Features */}
      <section className="bg-white px-6 py-20">

        <div className="mx-auto max-w-5xl">

          <h2
            className="
              text-center
              text-3xl
              font-bold
            "
          >
            Everything needed for magical adventures
          </h2>



          <div
            className="
              mt-10
              grid
              gap-6
              md:grid-cols-3
            "
          >

            <FeatureCard
              icon={<WandSparkles />}
              title="AI Stories"
              text="Generate unique stories based on your child's interests."
            />


            <FeatureCard
              icon={<Users />}
              title="Personal Characters"
              text="Create characters your children will love."
            />


            <FeatureCard
              icon={<BookOpen />}
              title="Story Library"
              text="Keep all generated adventures in one place."
            />

          </div>

        </div>

      </section>

    </div>
  );
}

function FeatureCard({
  icon,
  title,
  text,
}: {
  icon: React.ReactNode;
  title: string;
  text: string;
}) {

  return (
    <div
      className="
        rounded-3xl
        bg-gray-50
        p-6
      "
    >

      <div
        className="
          flex
          h-12
          w-12
          items-center
          justify-center
          rounded-xl
          bg-purple-100
          text-purple-600
        "
      >
        {icon}
      </div>


      <h3
        className="
          mt-5
          text-xl
          font-bold
        "
      >
        {title}
      </h3>


      <p
        className="
          mt-2
          text-gray-500
        "
      >
        {text}
      </p>

    </div>
  );
}