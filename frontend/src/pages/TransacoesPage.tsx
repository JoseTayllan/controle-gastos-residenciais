import { useEffect, useState } from "react";
import { api } from "../services/api";
import type { Transacao } from "../types/Transacao";
import type { Pessoa } from "../types/Pessoa";
import type { Categoria } from "../types/Categoria";

export default function TransacoesPage() {
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);

  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState<number>(0);
  const [tipo, setTipo] = useState<number>(1);
  const [pessoaId, setPessoaId] = useState<number>(0);
  const [categoriaId, setCategoriaId] = useState<number>(0);

  useEffect(() => {
    let ativo = true;

    async function fetchDados() {
      const [t, p, c] = await Promise.all([
        api.get<Transacao[]>("/Transacoes"),
        api.get<Pessoa[]>("/Pessoas"),
        api.get<Categoria[]>("/Categorias"),
      ]);

      if (ativo) {
        setTransacoes(t.data);
        setPessoas(p.data);
        setCategorias(c.data);
      }
    }

    fetchDados();
    return () => {
      ativo = false;
    };
  }, []);

  async function criarTransacao() {
    await api.post("/Transacoes", {
      descricao,
      valor,
      tipo,
      pessoaId,
      categoriaId,
    });

    setDescricao("");
    setValor(0);

    const response = await api.get<Transacao[]>("/Transacoes");
    setTransacoes(response.data);
  }

  return (
    <div className="container">
      <h2>Transações</h2>

      {/* FORMULÁRIO */}
      <div className="form-grid-2">
        <input
          placeholder="Descrição"
          value={descricao}
          onChange={(e) => setDescricao(e.target.value)}
        />

        <input
          type="number"
          placeholder="Valor"
          value={valor}
          onChange={(e) => setValor(Number(e.target.value))}
        />

        <select value={tipo} onChange={(e) => setTipo(Number(e.target.value))}>
          <option value={1}>Despesa</option>
          <option value={2}>Receita</option>
        </select>

        <select value={pessoaId} onChange={(e) => setPessoaId(Number(e.target.value))}>
          <option value={0}>Pessoa</option>
          {pessoas.map((p) => (
            <option key={p.id} value={p.id}>
              {p.nome}
            </option>
          ))}
        </select>

        <select
          value={categoriaId}
          onChange={(e) => setCategoriaId(Number(e.target.value))}
        >
          <option value={0}>Categoria</option>
          {categorias.map((c) => (
            <option key={c.id} value={c.id}>
              {c.descricao}
            </option>
          ))}
        </select>

        <button onClick={criarTransacao}>Cadastrar</button>
      </div>

      {/* LISTAGEM */}
      <table>
        <thead>
          <tr>
            <th>Descrição</th>
            <th>Valor</th>
            <th>Tipo</th>
          </tr>
        </thead>
        <tbody>
          {transacoes.map((t) => (
            <tr key={t.id}>
              <td>{t.descricao}</td>
              <td>R$ {t.valor.toFixed(2)}</td>
              <td>{t.tipo === 1 ? "Despesa" : "Receita"}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
