Sistema de Controle Financeiro Empresarial
Um sistema para controle de receitas e despesas de uma pequena empresa, permitindo categorização de transações, filtros e relatórios básicos.
Tecnologias Utilizadas

.NET 7 (ASP.NET Core Web API)
Entity Framework Core (ORM)
SQL Server (Banco de Dados)
Swagger (Documentação da API)
AutoMapper (DTOs e Mapeamentos)
xUnit / NUnit (opcional - Testes Unitários)
Funcionalidades

CRUD completo de Transações
CRUD de Categorias
Filtros por data, categoria e tipo (Receita/Despesa)
Relatório de saldo por período
Relatório de agrupamento por categoria
Documentação da API com Swagger
Estrutura do Banco de Dados

CREATE TABLE Categorias ( Id INT PRIMARY KEY IDENTITY, Nome NVARCHAR(100) NOT NULL, Tipo NVARCHAR(20) NOT NULL CHECK (Tipo IN ('Receita', 'Despesa')), Ativo BIT NOT NULL DEFAULT 1 );
CREATE TABLE Transacoes ( Id INT PRIMARY KEY IDENTITY, Descricao NVARCHAR(200) NOT NULL, Valor DECIMAL(18,2) NOT NULL CHECK (Valor > 0), Data DATE NOT NULL CHECK (Data <= GETDATE()), CategoriaId INT NOT NULL, Observacoes NVARCHAR(500), DataCriacao DATETIME NOT NULL DEFAULT GETDATE(), FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id) );
Como Executar o Projeto
Pré-requisitos

Visual Studio Code ou Visual Studio
.NET 7 SDK
SQL Server
Postman ou navegador para testar os endpoints
Clonar o repositório

git clone https://github.com/seu-usuario/sistema-financeiro.git cd sistema-financeiro
Configurar o Banco de Dados

Atualize a string de conexão no arquivo appsettings.json:
"ConnectionStrings": { "DefaultConnection": "Server=localhost;Database=FinanceiroDB;User Id=sa;Password=SuaSenha123;" }
Rodar migrations para criar as tabelas:
dotnet ef database update
Rodar o projeto

dotnet run
A API estará disponível em: https://localhost:5001/swagger
Endpoints da API

🔹 Transações
GET /api/transacoes → Listar todas (com filtros opcionais: período, categoria, tipo)
GET /api/transacoes/{id} → Buscar por ID
POST /api/transacoes → Criar nova transação
PUT /api/transacoes/{id} → Atualizar transação
DELETE /api/transacoes/{id} → Excluir transação
🔹 Categorias
GET /api/categorias → Listar todas
POST /api/categorias → Criar categoria
🔹 Relatórios
GET /api/relatorios/resumo?inicio=YYYY-MM-DD&fim=YYYY-MM-DD
GET /api/relatorios/por-categoria?inicio=YYYY-MM-DD&fim=YYYY-MM-DD
🔹 Validações de Negócio
Valor deve ser maior que zero
Data não pode ser futura
Categoria deve existir e estar ativa
Descrição é obrigatória
