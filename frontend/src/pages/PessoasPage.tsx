import { useEffect, useState } from "react";
import { api } from "../services/api";
import type { Pessoa } from "../types/Pessoa";

export default function PessoasPage() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState<number>(0);

  const [loading, setLoading] = useState(false);
  const [erro, setErro] = useState<string | null>(null);

  // ===== CARREGAR PESSOAS =====
  useEffect(() => {
    let ativo = true;

    async function fetchPessoas() {
      try {
        const response = await api.get<Pessoa[]>("/Pessoas");
        if (ativo) setPessoas(response.data);
      } catch {
        if (ativo) setErro("Erro ao carregar pessoas.");
      }
    }

    fetchPessoas();

    return () => {
      ativo = false;
    };
  }, []);

  // ===== CRIAR PESSOA =====
  async function criarPessoa() {
    if (!nome || idade <= 0) {
      setErro("Informe um nome e uma idade válida.");
      return;
    }

    try {
      setLoading(true);
      setErro(null);

      await api.post("/Pessoas", { nome, idade });

      setNome("");
      setIdade(0);

      const response = await api.get<Pessoa[]>("/Pessoas");
      setPessoas(response.data);
    } catch {
      setErro("Erro ao cadastrar pessoa.");
    } finally {
      setLoading(false);
    }
  }

  // ===== DELETAR PESSOA =====
  async function deletarPessoa(id: number) {
    const confirmar = window.confirm(
      "Tem certeza que deseja excluir esta pessoa?\nTodas as transações vinculadas também serão removidas."
    );

    if (!confirmar) return;

    try {
      setLoading(true);
      setErro(null);

      await api.delete(`/Pessoas/${id}`);

      const response = await api.get<Pessoa[]>("/Pessoas");
      setPessoas(response.data);
    } catch {
      setErro("Erro ao excluir pessoa.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="container">
      <h2>Pessoas</h2>

      {/* ERRO */}
      {erro && <p style={{ color: "red" }}>{erro}</p>}

      {/* FORMULÁRIO */}
      <div className="form-grid">
        <input
          placeholder="Nome"
          value={nome}
          onChange={(e) => setNome(e.target.value)}
        />

        <input
          type="number"
          placeholder="Idade"
          value={idade}
          onChange={(e) => setIdade(Number(e.target.value))}
        />

        <button onClick={criarPessoa} disabled={loading}>
          {loading ? "Salvando..." : "Cadastrar"}
        </button>
      </div>

      {/* LISTAGEM */}
      <table>
        <thead>
          <tr>
            <th>Nome</th>
            <th>Idade</th>
            <th>Ações</th>
          </tr>
        </thead>
        <tbody>
          {pessoas.length === 0 && (
            <tr>
              <td colSpan={3}>Nenhuma pessoa cadastrada.</td>
            </tr>
          )}

          {pessoas.map((p) => (
            <tr key={p.id}>
              <td>{p.nome}</td>
              <td>{p.idade}</td>
              <td>
                <button
                  onClick={() => deletarPessoa(p.id!)}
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
