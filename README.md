# Weather App - Aplicação de Meteorologia

Uma aplicação moderna de meteorologia construída com tecnologias enterprise.

## 🏗️ Arquitetura

### Backend
- **Framework**: .NET 10 com ASP.NET Core
- **Banco de Dados**: PostgreSQL
- **ORM**: Entity Framework Core
- **API**: REST com Swagger/OpenAPI
- **Mapeamento**: AutoMapper

### Frontend
- **Framework**: Angular 19
- **Linguagem**: TypeScript
- **Estilos**: SCSS
- **HTTP Client**: HttpClientModule

## 📋 Pré-requisitos

- .NET 10 SDK ([Download](https://dotnet.microsoft.com/download))
- Node.js 20+ ([Download](https://nodejs.org/))
- PostgreSQL 15+ ([Download](https://www.postgresql.org/download/))
- Angular CLI: `npm install -g @angular/cli`

## 🚀 Instalação e Execução

### 1. Setup do Banco de Dados PostgreSQL

#### Opção A: Usando Docker (Recomendado)

```bash
# Na raiz do projeto
docker-compose up -d
```

#### Opção B: Instalação Manual

```sql
-- Conecte ao PostgreSQL
psql -U postgres

-- Crie o banco de dados
CREATE DATABASE "WeatherDb";

-- Crie o usuário
CREATE USER weather_user WITH PASSWORD 'weather_password';

-- Conceda permissões
ALTER ROLE weather_user SET client_encoding TO 'utf8';
ALTER ROLE weather_user SET default_transaction_isolation TO 'read committed';
ALTER ROLE weather_user SET default_transaction_deferrable TO on;
ALTER ROLE weather_user SET default_transaction_read_only TO off;
GRANT ALL PRIVILEGES ON DATABASE "WeatherDb" TO weather_user;
```

### 2. Setup do Backend (.NET 10)

```bash
cd backend

# Restaurar dependências
dotnet restore

# Executar migrations
dotnet ef database update

# Iniciar a aplicação
dotnet run
```

A API estará disponível em `https://localhost:5001` e o Swagger em `https://localhost:5001/swagger`

### 3. Setup do Frontend (Angular)

```bash
cd frontend

# Instalar dependências
npm install

# Iniciar o servidor de desenvolvimento
npm start
# ou
ng serve
```

A aplicação estará disponível em `http://localhost:4200`

## 🔑 Configuração de API Key OpenWeatherMap

1. Acesse [OpenWeatherMap](https://openweathermap.org/api)
2. Crie uma conta e obtenha uma chave API gratuita
3. No arquivo `backend/appsettings.json`, atualize:

```json
"WeatherApi": {
  "BaseUrl": "https://api.openweathermap.org/data/2.5",
  "ApiKey": "YOUR_OPENWEATHERMAP_API_KEY"
}
```

## 📱 Endpoints da API

### Cidades
- `GET /api/cities` - Listar todas as cidades
- `GET /api/cities/{id}` - Obter cidade por ID
- `POST /api/cities` - Criar nova cidade
- `PUT /api/cities/{id}` - Atualizar cidade
- `DELETE /api/cities/{id}` - Deletar cidade

### Meteorologia
- `GET /api/weather/city/{cityId}/latest` - Obter clima atual
- `GET /api/weather/city/{cityId}/history?days=7` - Histórico de clima
- `POST /api/weather/city/{cityId}/refresh` - Atualizar dados

## 📊 Estrutura do Projeto

```
SiteMetos/
├── backend/
│   ├── Models/                 # Modelos de dados
│   ├── Controllers/            # Controllers da API
│   ├── Services/               # Lógica de negócio
│   ├── Data/                   # DbContext e configurações
│   ├── DTOs/                   # Data Transfer Objects
│   ├── Mappings/               # AutoMapper profiles
│   ├── Program.cs              # Configuração da app
│   ├── appsettings.json        # Configurações
│   └── WeatherApi.csproj       # Arquivo de projeto
│
└── frontend/
    ├── src/
    │   ├── app/
    │   │   ├── components/     # Componentes Angular
    │   │   ├── services/       # Serviços Angular
    │   │   ├── models/         # Interfaces TypeScript
    │   │   └── app.module.ts   # Módulo principal
    │   ├── index.html          # HTML raiz
    │   ├── main.ts             # Entrada da aplicação
    │   └── styles.scss         # Estilos globais
    ├── angular.json            # Configuração Angular
    ├── tsconfig.json           # Configuração TypeScript
    └── package.json            # Dependências npm
```

## 🔧 Desenvolvimento

### Backend
- Verificar dados com Swagger: `https://localhost:5001/swagger`
- Logs de debug no console

### Frontend
- Hot reload automático em `http://localhost:4200`
- DevTools do Angular disponível

## 📦 Build para Produção

### Backend
```bash
cd backend
dotnet build -c Release
dotnet publish -c Release -o ./publish
```

### Frontend
```bash
cd frontend
ng build --configuration production
```

## 🤝 Fluxo de Dados

```
Frontend (Angular)
    ↓
HttpClient → API REST (.NET)
    ↓
Controllers → Services
    ↓
Entity Framework → PostgreSQL
    ↓
OpenWeatherMap API
```

## 📝 Notas Importantes

1. **CORS**: O backend está configurado para aceitar requisições de `http://localhost:4200`
2. **Migrations**: Executadas automaticamente na inicialização
3. **Autenticação**: Não implementada - recomenda-se adicionar JWT em produção
4. **Rate Limiting**: Implemente em produção

## 🐛 Troubleshooting

### Erro de conexão com PostgreSQL
- Verifique se o PostgreSQL está rodando
- Confirme a string de conexão em `appsettings.json`

### CORS Error
- Certifique-se que o frontend está em `http://localhost:4200`
- Verifique a política CORS no `Program.cs`

### Swagger não carrega
- Certifique-se que está usando HTTPS em localhost
- Aceite o certificado de desenvolvimento

## 📄 Licença

MIT

## 👨‍💼 Autor

Arquitetura Senior - Projeto de Demonstração
