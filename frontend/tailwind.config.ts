/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./components/**/*.{js,vue,ts}",
    "./layouts/**/*.vue",
    "./pages/**/*.vue",
    "./plugins/**/*.{js,ts}",
    "./app.vue",
    "./error.vue",
  ],
  theme: {
    extend: {
      colors: {
        primary: {
          DEFAULT: "var(--primary)",
          glow: "var(--primary-glow)",
        },
        secondary: {
          DEFAULT: "var(--secondary)",
        },
        accent: {
          DEFAULT: "var(--accent)",
        },
        bg: {
          app: "var(--bg-app)",
          soft: "var(--bg-soft)",
        },
        text: {
          main: "var(--text-main)",
          muted: "var(--text-muted)",
        }
      },
      fontFamily: {
        sans: ["var(--font-family, 'Inter', sans-serif)"],
        heading: ["'Outfit', sans-serif"],
      },
      borderRadius: {
        'xl': "var(--radius, 12px)",
      },
      boxShadow: {
        'premium': "var(--shadow)",
      }
    },
  },
  plugins: [],
}
