# 🛍️ MicroShop — Desafio Técnico de Microserviços (.NET 9)

Aplicação de e-commerce com arquitetura de microserviços, desenvolvida em **.NET 9**, composta por:

- **Sales API** → Gestão de pedidos e autenticação JWT  
- **Stock API** → Gestão de produtos e atualização de estoque  
- **API Gateway** → Roteamento entre os serviços  
- **RabbitMQ** → Comunicação assíncrona entre Sales e Stock  

---

## 🧩 Tecnologias Utilizadas
- .NET 9 / C#
- Entity Framework Core 9
- SQL Server Express
- RabbitMQ
- Swagger
- JWT Authentication
- Visual Studio Code

---

## ⚙️ Estrutura do Projeto
microshop/
┣ gateway/ → roteamento manual entre sales e stock
┣ sales/ → API de pedidos e autenticação
┣ stock/ → API de produtos e controle de estoque
┗ microshop.sln


---

## 🚀 Como Executar

### Pré-requisitos
- .NET 9 SDK instalado
- SQL Server Express
- Docker Desktop com RabbitMQ ativo

### Passos
1. Clonar o repositório:
   ```bash
   git clone https://github.com/<teu-usuario>/microshop.git
   cd microshop

2. Restaurar dependências:

dotnet restore


3. Executar cada microserviço:

cd sales
dotnet run

cd stock
dotnet run

cd gateway
dotnet run


4. Abrir os Swaggers:

Sales: http://localhost:5235/swagger/index.html

Stock: http://localhost:5241/swagger/index.html

Gateway: http://localhost:5239

🔑 Fluxo JWT

Login em /api/Auth/login na API de Sales

Copiar o token JWT retornado

Inserir o token no Swagger do Stock (Authorize → Bearer <token>)

Acessar /api/products pelo Gateway em
http://localhost:5239/stock/products

📨 Comunicação entre Microserviços

Ao criar um pedido em Sales, é publicada uma mensagem via RabbitMQ

O Stock consome essa mensagem e reduz o estoque automaticamente

🧰 Autor

Raquel Monteiro
Desenvolvido como desafio técnico — 2025