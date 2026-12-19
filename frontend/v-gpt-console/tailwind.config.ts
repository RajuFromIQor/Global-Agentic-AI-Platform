import type { Config } from "tailwindcss";
export default {
  content: ["./app/**/*.{ts,tsx}", "./components/**/*.{ts,tsx}", "./features/**/*.{ts,tsx}"],
  theme: { extend: { colors: { brand: "#5b45d6", navy: "#111a33" } } },
  plugins: [],
} satisfies Config;
