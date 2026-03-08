import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import "./index.css";
import App from "./App.tsx";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { Provider } from "react-redux";
import { store } from "./app/store.ts";
import { Toaster } from "react-hot-toast";

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1, // retry: 1 — istek başarısız olursa kaç kez tekrar denesin: 1
      staleTime: 1000 * 60 * 5, // staleTime: 1000 * 60 * 5 — veri ne kadar süre "taze" sayılsın: 5
      refetchOnWindowFocus: false, //Tarayıcı sekmesi focus'a gelince otomatik refetch yapma: false
    },
  },
});

createRoot(document.getElementById("root")!).render(
  <StrictMode>
    <Provider store={store}>
      <QueryClientProvider client={queryClient}>
        <App />
        <Toaster position="top-right" />
      </QueryClientProvider>
    </Provider>
  </StrictMode>,
);
