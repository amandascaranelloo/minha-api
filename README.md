# API Clínicas de Estética

API para gestão de clínicas de estética, feita para ser vendida como **SaaS** (várias clínicas usando o mesmo sistema, cada uma vendo **só os próprios dados**).

Feita em **.NET 10** + **PostgreSQL** + **Entity Framework Core**, com login por **JWT** e documentação interativa no **Swagger**.

## O que o sistema faz

| Módulo | O que dá para fazer |
|---|---|
| **Clínicas** | Uma clínica nova se cadastra sozinha e já ganha um usuário Administrador |
| **Usuários** | Administrador cria logins para recepção e profissionais |
| **Clientes** | Cadastro, busca por nome/CPF/telefone, observações (alergias etc.) e histórico de atendimentos |
| **Profissionais** | Cadastro de quem atende (especialidade, registro no conselho) |
| **Procedimentos** | Serviços com duração e preço (ex.: Limpeza de pele, 60 min, R$ 180) |
| **Produtos / estoque** | Cadastro, entrada (compra), ajuste, alerta de estoque baixo e histórico de movimentações |
| **Agenda** | Marcar, reagendar, confirmar, cancelar, marcar falta e concluir. **Não deixa marcar dois atendimentos no mesmo horário** para o mesmo profissional ou cliente |
| **Concluir atendimento** | Registra os produtos usados (com lote) e **dá baixa no estoque automaticamente** |

## Como rodar no seu computador

### 1. Instale (só na primeira vez)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para o banco de dados)

### 2. Suba o banco de dados
Na pasta do projeto, abra o terminal e rode:
```bash
docker compose up -d
```

### 3. Rode a API
```bash
dotnet run --project src/ClinicaEstetica.Api
```
Na primeira vez, as tabelas são criadas sozinhas. O navegador abre no **Swagger** (se não abrir, veja o endereço que aparece no terminal e acrescente `/swagger`, ex.: `http://localhost:5003/swagger`).

### 4. Teste pelo Swagger
1. Em **POST /api/auth/registrar-clinica**, clique em *Try it out*, preencha e clique em *Execute*.
2. Copie o valor de `token` da resposta.
3. Clique no botão **Authorize** (cadeado, no topo), cole o token e confirme.
4. Pronto: agora você pode cadastrar clientes, profissionais, procedimentos, produtos e agendamentos.

### Rodar os testes automáticos
```bash
dotnet test
```
Os testes não precisam do Docker (usam um banco em memória).

## Como o projeto está organizado

```
src/
  ClinicaEstetica.Domain          -> as "coisas" do negócio: Cliente, Agendamento, Produto...
  ClinicaEstetica.Application     -> as regras: não deixar horário em conflito, baixar estoque...
  ClinicaEstetica.Infrastructure  -> banco de dados (EF Core/PostgreSQL), senha e token
  ClinicaEstetica.Api             -> os endpoints HTTP (controllers), login e Swagger
tests/
  ClinicaEstetica.Tests           -> testes automáticos
```

Cada camada só conhece a de baixo: a Api usa a Application, que usa o Domain. Assim as regras de negócio não ficam misturadas com detalhes de banco ou HTTP.

## Como funciona o "multi-clínica"

1. Toda tabela de dados tem uma coluna `ClinicaId`.
2. Quando a pessoa faz login, o token guarda a clínica dela.
3. O banco (`AppDbContext`) aplica um **filtro automático** em toda consulta: `WHERE ClinicaId = clínica do token`. Ninguém precisa lembrar de filtrar, e uma clínica nunca vê dados de outra.
4. Ao salvar, o `ClinicaId` é preenchido sozinho, e o sistema bloqueia qualquer tentativa de alterar registro de outra clínica.

Existem testes automáticos que garantem isso (`IsolamentoEntreClinicasTests`).

## Perfis de acesso

| Perfil | Pode |
|---|---|
| **Administrador** | Tudo, inclusive usuários, profissionais, procedimentos e ajuste de estoque |
| **Recepcao** | Clientes, produtos (cadastro e entrada), agenda |
| **Profissional** | Consultar cadastros e operar a agenda (confirmar, concluir...) |

## Configuração importante para produção

- **Chave do token (`Jwt:Chave`)**: em desenvolvimento já existe uma chave de teste. Em produção, defina a variável de ambiente `Jwt__Chave` com um texto aleatório de 32+ caracteres. **Nunca** coloque a chave real no GitHub.
- **Banco**: defina `ConnectionStrings__Padrao` com os dados do banco de produção.
- **Migrações**: em produção elas não rodam sozinhas. Para criar uma migração nova depois de mudar as entidades:
  ```bash
  dotnet tool restore
  dotnet ef migrations add NomeDaMudanca -p src/ClinicaEstetica.Infrastructure -s src/ClinicaEstetica.Infrastructure -o Persistencia/Migracoes
  ```
