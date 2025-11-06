import React from "react";
import ReactDOM from "react-dom/client";
import App from "./App";
import IsEmriDetailPage from "./IsEmriDetailPage"; // Detay sayfası
import { BrowserRouter, Routes, Route } from "react-router-dom";

ReactDOM.createRoot(document.getElementById("root")).render(
  <React.StrictMode>
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<App />} />
        <Route path="/detay/:isEmriNo" element={<IsEmriDetailPage />} />
      </Routes>
    </BrowserRouter>
  </React.StrictMode>
);

