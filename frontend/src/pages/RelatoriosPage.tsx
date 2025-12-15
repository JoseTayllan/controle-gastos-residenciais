import { useEffect, useState } from "react";
import { api } from "../services/api";
import type{ PessoaResumo, TotaisGerais } from "../types/Relatorios";
import { Bar } from "react-chartjs-2";
import "../charts/chartConfig";

export default function RelatoriosPage() {
  const [porPessoa, setPorPessoa] = useState<PessoaResumo[]>([]);
  const [totais, setTotais] = useState<TotaisGerais | null>(null);

  const [mostrarGraficos, setMostrarGraficos] = useState(false);
  const [pessoaSelecionada, setPessoaSelecionada] = useState<number | null>(null);

  useEffect(() => {
    let ativo = true;

    async function fetchRelatorios() {
      const [pessoasRes, geralRes] = await Promise.all([
        api.get<PessoaResumo[]>("/Relatorios/pessoas"),
        api.get<TotaisGerais>("/Relatorios/geral"),
      ]);

      if (ativo) {
        setPorPessoa(pessoasRes.data);
        setTotais(geralRes.data);
      }
    }

    fetchRelatorios();
    return () => {
      ativo = false;
    };
  }, []);

  // ===== DADOS DO GRÁFICO GERAL =====
  const graficoGeral = {
    labels: porPessoa.map((p) => p.nome),
    datasets: [
      {
        label: "Receitas",
        data: porPessoa.map((p) => p.totalReceitas),
        backgroundColor: "#22c55e",
      },
      {
        label: "Despesas",
        data: porPessoa.map((p) => p.totalDespesas),
        backgroundColor: "#ef4444",
      },
    ],
  };

  // ===== DADOS DO GRÁFICO POR PESSOA =====
  const pessoa = porPessoa.find((p) => p.pessoaId === pessoaSelecionada);

  const graficoPessoa =
    pessoa && mostrarGraficos
      ? {
          labels: ["Receitas", "Despesas"],
          datasets: [
            {
              label: pessoa.nome,
              data: [pessoa.totalReceitas, pessoa.totalDespesas],
              backgroundColor: ["#22c55e", "#ef4444"],
            },
          ],
        }
      : null;

  return (
    <div className="container">
      <h2>Relatórios</h2>

      {/* ===== TOTAIS GERAIS ===== */}
      {totais && (
        <ul>
          <li>Receitas: R$ {totais.totalReceitas.toFixed(2)}</li>
          <li>Despesas: R$ {totais.totalDespesas.toFixed(2)}</li>
          <li>Saldo Líquido: R$ {totais.saldoLiquido.toFixed(2)}</li>
        </ul>
      )}

      {/* ===== TABELA POR PESSOA ===== */}
      <h3>Totais por Pessoa</h3>
      <table>
        <thead>
          <tr>
            <th>Nome</th>
            <th>Receitas</th>
            <th>Despesas</th>
            <th>Saldo</th>
          </tr>
        </thead>
        <tbody>
          {porPessoa.map((p) => (
            <tr key={p.pessoaId}>
              <td>{p.nome}</td>
              <td>R$ {p.totalReceitas.toFixed(2)}</td>
              <td>R$ {p.totalDespesas.toFixed(2)}</td>
              <td>R$ {p.saldo.toFixed(2)}</td>
            </tr>
          ))}
        </tbody>
      </table>

      {/* ===== TOGGLE DE GRÁFICOS ===== */}
      <div style={{ marginTop: "20px" }}>
        <button onClick={() => setMostrarGraficos((v) => !v)}>
          {mostrarGraficos ? "Ocultar gráficos" : "Mostrar gráficos"}
        </button>
      </div>

      {/* ===== GRÁFICOS (CONDICIONAL) ===== */}
      {mostrarGraficos && (
        <>
          <h3>Gráfico Geral</h3>
          <Bar data={graficoGeral} />

          <h3>Gráfico por Pessoa</h3>
          <select
            value={pessoaSelecionada ?? ""}
            onChange={(e) => setPessoaSelecionada(Number(e.target.value))}
          >
            <option value="">Selecione uma pessoa</option>
            {porPessoa.map((p) => (
              <option key={p.pessoaId} value={p.pessoaId}>
                {p.nome}
              </option>
            ))}
          </select>

          {graficoPessoa && <Bar data={graficoPessoa} />}
        </>
      )}
    </div>
  );
}
