import { BrowserRouter, Routes, Route, Link } from "react-router-dom";
import PessoasPage from "./pages/PessoasPage";
import CategoriasPage from "./pages/CategoriasPage";
import TransacoesPage from "./pages/TransacoesPage";
import RelatoriosPage from "./pages/RelatoriosPage";

export default function App() {
  return (
    <BrowserRouter>
      <nav style={{ display: "flex", gap: "10px" }}>
        <Link to="/">Pessoas</Link>
        <Link to="/categorias">Categorias</Link>
        <Link to="/transacoes">Transações</Link>
        <Link to="/relatorios">Relatórios</Link>
      </nav>

      <Routes>
        <Route path="/" element={<PessoasPage />} />
        <Route path="/categorias" element={<CategoriasPage />} />
        <Route path="/transacoes" element={<TransacoesPage />} />
        <Route path="/relatorios" element={<RelatoriosPage />} />
      </Routes>
    </BrowserRouter>
  );
}
