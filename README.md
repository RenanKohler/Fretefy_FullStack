# Fretefy | FullStack Cadastro de Regiões

Implementação do desafio técnico: um CRUD de regiões composto por uma **API REST em ASP.NET Core 3.1**
(estruturada em DDD, com Entity Framework Core Code First + SQLite) e um **front-end em Angular 10**
com Reactive Forms, FormArray, RxJS e Angular Routes.

> O enunciado original do desafio está preservado em [`DESAFIO.md`](DESAFIO.md).

---

## Sumário

- [Como executar](#como-executar)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Back-end](#back-end)
- [Front-end](#front-end)
- [Regras de negócio](#regras-de-negócio)
- [Endpoints da API](#endpoints-da-api)
- [Testes](#testes)
- [Diferenciais implementados](#diferenciais-implementados)
- [Decisões técnicas](#decisões-técnicas)

---

## Como executar

Pré-requisitos:

| Ferramenta    | Versão                                                               |
| ------------- | -------------------------------------------------------------------- |
| .NET Core SDK | 3.1 ou superior (o projeto tem como alvo o `netcoreapp3.1`)          |
| Node.js       | **12 ou 14** (O Angular CLI 10 não roda em versões recentes do Node) |

### 1. Back-end

```bash
cd back-end
dotnet restore
dotnet run --project Fretefy.Test.WebApi
```

A API sobe em **http://localhost:5000**.

O banco SQLite (`Fretefy.Test.WebApi/Data/Test.db`) é **criado e migrado automaticamente na
inicialização**, não é preciso rodar `dotnet ef database update` nem criar a pasta manualmente.
O cadastro inicial das 27 capitais vem das migrations.

Com a API no ar, a documentação Swagger fica em **http://localhost:5000/swagger**.

### 2. Front-end

Em outro terminal:

```bash
cd front-end
npm install
npm start
```

A aplicação sobe em **http://localhost:4200** e já aponta para a API em `http://localhost:5000/api`
(configurado em `src/environments/environment.ts`).

> O CORS do back-end libera a origem `http://localhost:4200`. Se você servir o front em outra porta,
> ajuste `Cors:Origins` no `appsettings.json`.

---

## Estrutura do projeto

```
back-end/
├── Fretefy.Test.Domain/        # Entidades, regras de negócio, interfaces e domain services
├── Fretefy.Test.Application/   # AppServices (casos de uso), DTOs e mapeamentos
├── Fretefy.Test.Infra/         # EF Core (DbContext, mappings, migrations), repositórios, exportação
├── Fretefy.Test.WebApi/        # Controllers, injeção de dependência, middleware, Swagger
└── Fretefy.Test.Domain.Tests/  # Testes unitários do domínio (xUnit + Moq)

front-end/src/app/
├── components/
│   ├── cidade-seletor/         # Componente seletor de Cidade/UF (ControlValueAccessor)
│   └── toolbar/
├── modules/
│   ├── home/
│   └── regiao/
│       ├── regiao-lista/       # Listagem
│       ├── regiao-form/        # Cadastro e edição (mesmo componente)
│       ├── validators/         # Validators do FormArray de cidades
│       └── regiao.routing.ts
└── shared/
    ├── models/                 # Contratos da API
    ├── services/               # RegiaoService e CidadeService (HttpClient)
    └── utils/
```

---

## Back-end

O fluxo de uma requisição segue as camadas do DDD:

```
Controller → AppService → Domain Service → Repository → EF Core → SQLite
              (DTOs)       (regras)         (persistência)
```

- **Domain** : `Regiao` é a raiz do agregado e concentra as invariantes: o nome não pode ser vazio,
  a região precisa de ao menos uma cidade e não aceita cidades repetidas. Como as regras estão na
  entidade, ela nunca existe em estado inválido, independentemente de quem a criou.
  `RegiaoCidade` materializa o relacionamento `1..N` exigido pelas tabelas `Regiao` e `RegiaoCidade`.
- **Application** : `RegiaoAppService` orquestra os casos de uso, converte entidades em DTOs e isola
  o controller do domínio. É o `AppService` citado como diferencial no enunciado.
- **Infra** : repositórios sobre o `DbContext`, mapeamentos `IEntityTypeConfiguration`, migrations e
  o exportador de planilhas.
- **WebApi** : controllers finos, CORS, Swagger e um middleware que traduz as exceções de domínio em
  respostas HTTP padronizadas (`400` para regra de negócio, `404` para registro inexistente), sempre
  no formato `{ "mensagem": "..." }`.

Todos os services e repositórios são registrados por interface no contêiner de DI com lifetime
`Scoped`, acompanhando o ciclo de vida do `DbContext`.

### Persistência

Modelo Code First, com duas tabelas novas:

| Tabela         | Colunas                                                                         |
| -------------- | ------------------------------------------------------------------------------- |
| `Regiao`       | `Id`, `Nome` (único, `COLLATE NOCASE`), `Ativa`, `DataCriacao`, `DataAlteracao` |
| `RegiaoCidade` | `Id`, `RegiaoId` (FK cascade), `CidadeId` (FK restrict)                         |

A validação de registros repetidos também é garantida no banco: índice único em `Regiao.Nome` (case
insensitive) e índice único composto em `RegiaoCidade (RegiaoId, CidadeId)`.

---

## Front-end

- **Rotas** (Angular Routes): `/regiao` (listagem), `/regiao/novo` (cadastro) e `/regiao/:id`
  (edição). O módulo de região é carregado sob demanda (`loadChildren`).
- **Listagem**: tabela com nome, cidades, situação e ações. O `Observable` de regiões é consumido com
  o **pipe `async`** (sem `subscribe` manual) e combina o campo de busca, com `debounceTime` e
  `distinctUntilChanged`, a um `BehaviorSubject` que dispara o recarregamento após ativar/desativar.
  Cada linha exibe **apenas a ação que muda o estado atual** (`Ativar` **ou** `Desativar`), e as
  navegações de cadastro e edição são feitas por `routerLink`.
- **Cadastro e edição usam o mesmo componente**, variando apenas a rota: `FormGroup` para o
  formulário, `FormControl` para o nome e um **`FormArray`** para as cidades, com
  `Validators.required`/`maxLength` e dois validators próprios no array (`aoMenosUmaCidade` e
  `semCidadesDuplicadas`).
- **Seletor de cidade** (`app-cidade-seletor`): componente autônomo que busca a própria lista pelo
  `CidadeService` e implementa `ControlValueAccessor`, então funciona com `formControlName`,
  `formControl` ou `ngModel`. Ele também recebe os ids já usados nas outras linhas e desabilita essas
  opções, evitando a duplicidade já na interface.
- **Services**: toda comunicação com a API passa por `RegiaoService` e `CidadeService`. Nenhum
  componente usa `HttpClient` diretamente.

---

## Regras de negócio

| Regra                          | Onde é aplicada                                                     |
| ------------------------------ | ------------------------------------------------------------------- |
| Nome da região obrigatório     | Entidade `Regiao` · `Validators.required` no formulário             |
| Não permitir nomes duplicados  | `RegiaoService` (case insensitive) · índice único no banco          |
| Ao menos uma cidade por região | Entidade `Regiao` · validator `aoMenosUmaCidade`                    |
| Não repetir cidade na região   | Entidade `Regiao` · validator `semCidadesDuplicadas` · índice único |
| Ativar/desativar região        | `PATCH /api/regiao/{id}/situacao` · ação na listagem                |
| Cidade/UF por combobox         | Componente `app-cidade-seletor`                                     |
| Exportar a listagem            | `GET /api/regiao/exportar` (XLSX) · botão "Exportar Excel"          |

As validações são feitas nas duas pontas: o front evita idas desnecessárias à API e dá retorno
imediato ao usuário, e o back-end continua sendo a fonte da verdade.

---

## Endpoints da API

| Método   | Rota                                 | Descrição                                                                        |
| -------- | ------------------------------------ | -------------------------------------------------------------------------------- |
| `GET`    | `/api/regiao?terms=&ativa=`          | Lista as regiões, com filtro por termo (nome da região ou cidade) e por situação |
| `GET`    | `/api/regiao/{id}`                   | Obtém uma região                                                                 |
| `POST`   | `/api/regiao`                        | Cadastra uma região                                                              |
| `PUT`    | `/api/regiao/{id}`                   | Edita uma região                                                                 |
| `PATCH`  | `/api/regiao/{id}/situacao`          | Ativa ou desativa a região                                                       |
| `DELETE` | `/api/regiao/{id}`                   | Exclui uma região                                                                |
| `GET`    | `/api/regiao/exportar?terms=&ativa=` | Exporta a listagem em Excel (`.xlsx`)                                            |
| `GET`    | `/api/cidade?uf=&terms=`             | Lista as cidades do seletor                                                      |
| `GET`    | `/api/cidade/{id}`                   | Obtém uma cidade                                                                 |

Exemplo de cadastro:

```http
POST /api/regiao
Content-Type: application/json

{
  "nome": "Sudeste",
  "cidadeIds": [
    "c215fc2e-bcda-4404-8efb-4b23c4433c5b",
    "6756d8f6-3f78-4886-91dd-e4753f9e72bc"
  ]
}
```

Erro de regra de negócio:

```json
{ "mensagem": "Já existe uma região cadastrada com o nome Sudeste." }
```

A exportação gera um arquivo com duas abas: **Regiões** (uma linha por região, com as cidades
concatenadas) e **Regiões x Cidades** (uma linha por cidade, mais conveniente para filtros e tabelas
dinâmicas). Os filtros aplicados na listagem valem para a exportação.

---

## Testes

```bash
cd back-end
dotnet test
```

19 testes unitários (xUnit + Moq) cobrindo as invariantes da entidade `Regiao` e o `RegiaoService`:
nome obrigatório e com tamanho limitado, nome duplicado, região sem cidades, cidade repetida, cidade
inexistente, preservação dos vínculos existentes na edição e ativação/desativação.

O front-end mantém os testes do Angular CLI (`npm test`).

---

## Diferenciais implementados

- **Camada de aplicação (`AppService`)** separada do domain service, conforme sugerido no enunciado.
- **Testes unitários** do domínio.
- **Swagger/OpenAPI** em `/swagger` para explorar a API.
- **Middleware de tratamento de exceções**, com contrato de erro único e status HTTP adequado.
- **Exportação com duas abas** e filtros aplicáveis.
- **Endpoints extras**: `DELETE`, `PATCH` de situação e filtros por termo/situação na listagem.
- **Unicidade garantida também no banco**, além da validação em código.
- **Busca com `debounceTime`/`distinctUntilChanged`** e cache da lista de cidades com `shareReplay`,
  para não repetir a mesma requisição a cada seletor da tela.

### Correções na base recebida

- O seed de cidades usava `Guid.NewGuid()` dentro do `OnModelCreating`, o que gerava ids diferentes a
  cada execução e faria qualquer migration nova recriar as 27 cidades. Os ids passaram a ser fixos,
  reaproveitando exatamente os valores já gravados pela migration inicial.
- A UF de Fortaleza estava cadastrada como `" CE"` (com espaço à esquerda); há um `UpdateData` na nova
  migration corrigindo o registro.
- A connection string estava fixa no código e com separador de caminho do Windows (`Data\Test.db`),
  o que quebrava em Linux e macOS. Passou para o `appsettings.json`.
- A inicialização usava `EnsureCreated()`, que ignora as migrations. Passou a usar `Migrate()`.
- O arquivo `Test.db` era versionado; agora é gerado pelas migrations e está no `.gitignore`.
- `AddScoped<DbContext, TestDbContext>()` criava uma **segunda** instância de contexto por
  requisição, diferente da registrada por `AddDbContext`. O registro agora resolve a mesma instância.
- O `app.component.spec.ts` verificava um markup que não existe no template inicial do projeto.

---

## Decisões técnicas

- **Cidades trafegam por id** (`cidadeIds`), e não por nome/UF: a lista de cidades é um cadastro
  fechado servido pela própria API, então o id é a referência natural e evita ambiguidade.
- **`PATCH` para ativar/desativar** em vez de `PUT`: a mudança de situação não exige reenviar o
  cadastro inteiro e não deveria disparar as validações de nome e cidades.
- **`DefinirCidades` sincroniza os vínculos** em vez de apagar e recriar tudo: só há `INSERT`/`DELETE`
  para o que realmente mudou, preservando os registros de `RegiaoCidade` que continuam válidos.
- **`RegiaoCidade` não gera o próprio `Id` no construtor**: como o vínculo novo é descoberto pelo
  change tracker a partir da coleção de uma região já rastreada, um `Id` preenchido faria o EF Core
  interpretá-lo como registro existente e emitir `UPDATE` em vez de `INSERT`.
- **Larguras de coluna fixas na planilha** em vez de `AdjustToContents`: o cálculo automático do
  ClosedXML depende de `System.Drawing`/`libgdiplus`, que não está disponível em Linux e macOS.
- **Datas gravadas em UTC** e convertidas para o fuso local apenas na exportação.
