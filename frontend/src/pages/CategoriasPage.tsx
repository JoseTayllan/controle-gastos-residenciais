import { useEffect, useState } from "react";
import { api } from "../services/api";
import type { Categoria } from "../types/Categoria";

export default function CategoriasPage() {
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [descricao, setDescricao] = useState("");
  const [finalidade, setFinalidade] = useState<number>(1);

  const [loading, setLoading] = useState(false);
  const [erro, setErro] = useState<string | null>(null);

  // ===== CARREGAR CATEGORIAS =====
  useEffect(() => {
    let ativo = true;

    async function fetchCategorias() {
      try {
        const response = await api.get<Categoria[]>("/Categorias");
        if (ativo) setCategorias(response.data);
      } catch {
        if (ativo) setErro("Erro ao carregar categorias.");
      }
    }

    fetchCategorias();
    return () => {
      ativo = false;
    };
  }, []);

  // ===== CRIAR CATEGORIA =====
  async function criarCategoria() {
    if (!descricao) {
      setErro("Informe a descrição da categoria.");
      return;
    }

    try {
      setLoading(true);
      setErro(null);

      await api.post("/Categorias", { descricao, finalidade });

      setDescricao("");
      setFinalidade(1);

      const response = await api.get<Categoria[]>("/Categorias");
      setCategorias(response.data);
    } catch {
      setErro("Erro ao cadastrar categoria.");
    } finally {
      setLoading(false);
    }
  }

  // ===== DELETAR CATEGORIA =====
  // ===== DELETAR CATEGORIA =====
async function deletarCategoria(id: number) {
  const confirmar = window.confirm(
    "Tem certeza que deseja excluir esta categoria?\nEla não pode estar vinculada a nenhuma transação."
  );

  if (!confirmar) return;

  try {
    setLoading(true);
    setErro(null);

    await api.delete(`/Categorias/${id}`);

    const response = await api.get<Categoria[]>("/Categorias");
    setCategorias(response.data);
  } catch {
    setErro(
      "Não foi possível excluir a categoria. Ela está vinculada a uma ou mais transações."
    );
  } finally {
    setLoading(false);
  }
}


  return (
    <div className="container">
      <h2>Categorias</h2>

      {/* ERRO */}
      {erro && <p style={{ color: "red" }}>{erro}</p>}

      {/* FORMULÁRIO */}
      <div className="form-grid">
        <input
          placeholder="Descrição"
          value={descricao}
          onChange={(e) => setDescricao(e.target.value)}
        />

        <select
          value={finalidade}
          onChange={(e) => setFinalidade(Number(e.target.value))}
        >
          <option value={1}>Despesa</option>
          <option value={2}>Receita</option>
          <option value={3}>Ambas</option>
        </select>

        <button onClick={criarCategoria} disabled={loading}>
          {loading ? "Salvando..." : "Cadastrar"}
        </button>
      </div>

      {/* LISTAGEM */}
      <table>
        <thead>
          <tr>
            <th>Descrição</th>
            <th>Finalidade</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          {categorias.length === 0 && (
            <tr>
              <td colSpan={3}>Nenhuma categoria cadastrada.</td>
            </tr>
          )}

          {categorias.map((c) => (
            <tr key={c.id}>
              <td>{c.descricao}</td>
              <td>
                {c.finalidade === 1 && "Despesa"}
                {c.finalidade === 2 && "Receita"}
                {c.finalidade === 3 && "Ambas"}
              </td>
              <td>
                <button
                  onClick={() => deletarCategoria(c.id!)}
                  disabled={loading}
                  style={{ backgroundColor: "#dc2626" }}
                >
                  Excluir
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
