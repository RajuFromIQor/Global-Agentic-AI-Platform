import type { Metadata } from "next";
import "./globals.css";
import { Providers } from "../components/layout/providers";
export const metadata: Metadata = { title: "vGPT – Global Agentic AI Platform", description: "Local demonstration workspace for vGPT" };
export default function RootLayout({ children }: Readonly<{ children: React.ReactNode }>) { return <html lang="en"><body><Providers>{children}</Providers></body></html>; }
