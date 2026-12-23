# Cotação de Moedas

Cotações em tempo real, em reais (BRL), com histórico em gráfico, cadastro de usuário e moedas favoritas. Os dados vêm da [AwesomeAPI](https://docs.awesomeapi.com.br/api-de-moedas).

Teste técnico Inatel, SWA, Fullstack Web Development: backend em .NET 10 e frontend em Angular 21.

![Tela de cotações](docs/images/quotes.png)

![Histórico de uma moeda](docs/images/history.png)

## Como executar

É preciso apenas do Docker com Compose. Não é necessário criar `.env` nem ter chave de API.

```
git clone https://github.com/gabrielladsc/currency-quotes.git
cd currency-quotes
docker compose up -d --build
```

| Endereço | O que é |
|---|---|
| http://localhost:8080 | Aplicação |
| http://localhost:8080/swagger | Documentação da API (Swagger) |

Conta de demonstração: `avaliador@teste.com`, senha `Teste@123`.

Na primeira subida, o worker carrega o histórico aos poucos, porque a AwesomeAPI recusa rajadas de chamadas sem chave. Os gráficos se completam em alguns minutos.

Sem chave, a AwesomeAPI também pode recusar as chamadas por um tempo (HTTP 429), principalmente depois de várias subidas seguidas. A tela avisa que as cotações estão indisponíveis e se atualiza sozinha quando o provedor volta a responder. Nos testes, isso já levou cerca de 13 minutos. Com uma [chave](#chave-da-awesomeapi), o limite não apareceu.

Para parar: `docker compose down`. Para apagar também os dados: `docker compose down -v`.

## Requisitos do teste

| Requisito | Onde está |
|---|---|
| Pelo menos 10 moedas em BRL, atualizadas em tempo real | 12 moedas (USD, EUR, GBP, JPY, CHF, CAD, AUD, CNY, ARS, MXN, BTC, ETH), enviadas por SignalR |
| Histórico em gráfico | Todas as moedas, em 24 horas, 7, 30 e 90 dias |
| AwesomeAPI | Só o worker a chama |
| Escalabilidade | API sem estado, com várias instâncias atrás do Nginx. Medido em [docs/LOAD_TEST.md](docs/LOAD_TEST.md) |
| .NET, Angular, banco relacional, documentação | .NET 10, Angular 21, PostgreSQL, Swagger |
| Cadastro de usuário (opcional) | E-mail e senha, com token JWT |
| Moedas favoritas (opcional) | Por usuário |
| Banco não relacional (opcional) | MongoDB, para o histórico |
| Última cotação em cache (opcional) | Redis |

## Arquitetura

```mermaid
flowchart LR
    Provider[AwesomeAPI] --> Worker
    Worker --> Mongo[(MongoDB<br/>histórico)]
    Worker --> Redis[(Redis<br/>última cotação + pub/sub)]
    Redis --> Api[API, N instâncias]
    Mongo --> Api
    Postgres[(PostgreSQL<br/>usuários e favoritas)] <--> Api
    Api <--> Nginx
    Nginx <--> Browser[Navegador]
```

- **Worker** (uma instância): busca todas as moedas em uma única chamada por ciclo, grava no MongoDB e no Redis e publica a atualização.
- **API** (N instâncias, sem estado): cada uma assina o canal do Redis e envia a atualização aos próprios clientes SignalR.
- **Nginx**: entrega o Angular, distribui as requisições entre as instâncias e limita tentativas de login.
- **Migrator**: prepara os bancos e cria a conta de demonstração antes de a API subir.

### Organização do código

```
backend/
  src/CurrencyQuotes.Domain/          entidades, objetos de valor, catálogo de moedas
  src/CurrencyQuotes.Application/     casos de uso, portas (interfaces), DTOs
  src/CurrencyQuotes.Infrastructure/  AwesomeAPI, Redis, MongoDB, EF Core, segurança
  src/CurrencyQuotes.Api/             endpoints, hub, composição
  src/CurrencyQuotes.Worker/          coleta e carga do histórico
  tests/                              testes unitários e de integração
frontend/src/app/
  core/       clientes da API, tempo real, autenticação
  features/   cotações, histórico, acesso
  shared/     componentes de apresentação, diretivas, formatação, modelos
load-tests/   script k6
docs/         plano técnico e resultados do teste de carga
```

As dependências apontam para dentro: `Domain` não referencia nada, `Application` referencia só `Domain`, e `Infrastructure` implementa as interfaces de `Application`. `Api` e `Worker` usam `Infrastructure` apenas para registrar os serviços.

## Principais decisões

| Decisão | Motivo |
|---|---|
| Só o worker chama a AwesomeAPI | O número de usuários não muda o número de chamadas externas, nem quando o cache está vazio |
| Coleta a cada 60 segundos | Sem chave, o provedor guarda as respostas em cache por pelo menos 1 minuto. A tela mostra o horário de cada cotação |
| Falha do provedor não derruba a tela | As últimas cotações continuam sendo servidas e são marcadas como desatualizadas após 3 minutos |
| SignalR só com WebSocket, sem sessão fixa | Qualquer instância atende qualquer cliente; o Redis pub/sub dispensa um backplane |
| `least_conn` no Nginx | No teste de carga, o rodízio simples concentrou quase todos os WebSockets em uma instância |
| PostgreSQL para usuários, MongoDB para histórico | Dados relacionais de um lado, séries temporais do outro |
| Token em `sessionStorage` | Simples e apagado ao fechar a aba. Em troca, um script injetado na página conseguiria lê-lo. Em produção, a alternativa é um cookie `HttpOnly` com proteção contra CSRF |
| Senhas guardadas só como hash | `PasswordHasher` do ASP.NET Core; a mensagem de erro no login não revela se o e-mail existe |

## Configuração

Todos os valores têm um padrão de desenvolvimento no `docker-compose.yml`. Para mudar algum, copie [.env.example](.env.example) para `.env`. O `.env` não vai para o Git.

### Chave da AwesomeAPI

A chave é opcional. Sem ela, a aplicação funciona, mas o provedor responde com dados em cache (1 minuto ou mais) e limita o número de chamadas. Com uma chave, defina no `.env`:

```
AWESOMEAPI_KEY=sua-chave
QUOTE_COLLECTION_INTERVAL_SECONDS=30
```

O intervalo mínimo é de 30 segundos, para não estourar a cota mensal.

### Fora da máquina de desenvolvimento

Troque `JWT_SIGNING_KEY` e `POSTGRES_PASSWORD`, defina `SEED_DEMO_USER=false` e coloque HTTPS na frente do Nginx. O projeto não configura certificado.

## Testes

Os testes automatizados não chamam a AwesomeAPI real.

Backend, com o SDK do .NET 10. Os testes de integração sobem PostgreSQL, MongoDB e Redis com Testcontainers, então o Docker precisa estar ligado:

```
dotnet test backend/CurrencyQuotes.slnx
```

Frontend, com Node 22 e npm 11:

```
cd frontend
npx -y npm@11.21.3 ci
npm test -- --watch=false
```

O GitHub Actions roda os dois, confere a formatação e constrói as imagens a cada envio.

### Teste de carga

```
docker compose up -d --build --scale api=3
docker compose --profile load-test run --rm load-test
```

No último resultado, 3.000 clientes simultâneos receberam as atualizações, sem falhas HTTP, com p95 de 4,56 ms em `GET /api/quotes`. Máquina, método e ressalvas estão em [docs/LOAD_TEST.md](docs/LOAD_TEST.md).

## Desenvolvimento sem contêiner para a aplicação

Os bancos continuam no Docker, publicados apenas na máquina local. Use o usuário e a senha padrão, que são os do `appsettings.Development.json`.

```
docker compose -f docker-compose.yml -f docker-compose.dev.yml up -d postgres mongo redis
dotnet run --project backend/src/CurrencyQuotes.Api -- --migrate
dotnet run --project backend/src/CurrencyQuotes.Api
```

Em outros dois terminais:

```
dotnet run --project backend/src/CurrencyQuotes.Worker
```

```
cd frontend
npx -y npm@11.21.3 ci
npm start
```

A aplicação fica em http://localhost:4200. A conta de demonstração não é criada neste modo; use o cadastro.

## Limites conhecidos

- O worker é único. Se ele parar, a tela continua com as últimas cotações, marcadas como desatualizadas, até ele voltar.
- Redis, PostgreSQL e MongoDB rodam com um nó cada.
- O Nginx é o único ponto de entrada.
- Não há recuperação de senha nem confirmação de e-mail.

## Documentação

- [Plano técnico](docs/PLAN.md): contratos, decisões e fases.
- [Resultado do teste de carga](docs/LOAD_TEST.md).
- [CLAUDE.md](CLAUDE.md): regras de código e de trabalho seguidas no desenvolvimento, feito com o apoio do Claude Code.
