# Sistema de Controle de Gastos Residenciais

## 📌 Visão Geral
Este projeto foi desenvolvido como **teste técnico para Desenvolvedor Full Stack**, com o objetivo de implementar um sistema de **controle de gastos residenciais**, atendendo integralmente aos requisitos propostos.

A solução foi construída com **separação clara entre backend (Web API)** e **frontend (React)**, aplicando boas práticas, regras de negócio no servidor e uma interface simples, funcional e responsiva.

---

## 🧱 Arquitetura do Projeto

```
controle-gastos-residenciais/
│
├── backend/
│   └── ControleGastos.Api   # ASP.NET Core Web API
│
└── frontend/
    └── React + TypeScript   # Interface Web
```

---

## 🛠 Tecnologias Utilizadas

### Backend
- C#
- .NET (ASP.NET Core Web API)
- Entity Framework Core
- SQLite (persistência local)

### Frontend
- React 18
- TypeScript
- Vite
- Axios
- React Router
- Chart.js (visualização de dados)

---

## 👤 Funcionalidades Implementadas

### Cadastro de Pessoas
- Criar, listar e excluir pessoas
- Campos: identificador, nome e idade
- **Regra:** ao excluir uma pessoa, todas as suas transações são removidas (cascade delete)

### Cadastro de Categorias
- Criar e listar categorias
- Campos: identificador, descrição e finalidade (despesa, receita ou ambas)
- Exclusão protegida: categorias vinculadas a transações não podem ser removidas

### Cadastro de Transações
- Criar e listar transações
- Campos: descrição, valor, tipo, pessoa e categoria
- **Regras de negócio:**
  - Menores de idade só podem registrar despesas
  - Categorias devem ser compatíveis com o tipo da transação

---

## 📊 Relatórios

### Totais por Pessoa
- Total de receitas
- Total de despesas
- Saldo (receita - despesa)

### Totais Gerais
- Soma geral de receitas
- Soma geral de despesas
- Saldo líquido

### Visualização Gráfica (opcional)
- Gráfico geral comparando receitas e despesas por pessoa
- Gráfico individual por pessoa
- Exibição controlada pelo usuário (mostrar/ocultar gráficos)

---

## 🎨 Interface
- Layout centralizado com containers
- Responsividade para desktop e mobile
- Feedback visual de carregamento e erros
- Código organizado e tipado

---

## ▶️ Como Executar o Projeto

### Backend
```bash
cd backend/ControleGastos.Api
dotnet run
```

A API estará disponível em:
```
http://localhost:PORT/swagger
```

### Frontend
```bash
cd frontend
npm install
npm run dev
```

A aplicação estará disponível em:
```
http://localhost:5173
```

---

## 🧪 Testes Realizados
- Testes manuais de interface (desktop e mobile)
- Validação de regras de negócio no backend
- Exclusão em cascata
- Conferência de consistência dos relatórios

---

## ✅ Considerações Finais

O sistema atende integralmente aos requisitos funcionais propostos, aplica corretamente as regras de negócio no backend e apresenta uma interface clara, responsiva e consistente.

O projeto foi desenvolvido como parte de um desafio técnico e também compõe o meu portfólio pessoal , servindo como demonstração prática de conhecimentos em .NET, React, arquitetura de sistemas e boas práticas de desenvolvimento full stack.

