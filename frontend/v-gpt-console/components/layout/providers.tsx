"use client";
import { useState, type ReactNode } from "react";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { DemoProvider } from "../../services/demo-context";
import { AuthProvider } from "../../services/auth-context";
export function Providers({ children }: { children: ReactNode }) {
  const [client] = useState(() => new QueryClient({ defaultOptions: { queries: { staleTime: Infinity, retry: false } } }));
  return <QueryClientProvider client={client}><AuthProvider><DemoProvider>{children}</DemoProvider></AuthProvider></QueryClientProvider>;
}
