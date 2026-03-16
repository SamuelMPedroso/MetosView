# Setup Rápido - Weather App

## 1. Inicie o PostgreSQL com Docker
```bash
docker-compose up -d
```

## 2. Backend (.NET 10)
```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```
✅ http://localhost:5000 (HTTP) ou https://localhost:5001 (HTTPS)
📖 Swagger: https://localhost:5001/swagger

## 3. Frontend (Angular)
```bash
cd frontend
npm install
npm start
```
✅ http://localhost:4200

## Próximas Etapas

1. Atualize a API Key do OpenWeatherMap em `backend/appsettings.json`
2. Crie suas primeiras cidades via API ou via interface
3. Consulte http://localhost:4200 no navegador

## Dados de Acesso

### PgAdmin (Gerenciador PostgreSQL)
- URL: http://localhost:5050
- Email: admin@example.com
- Senha: admin

### Banco de Dados
- Host: localhost (ou postgres se usar Docker)
- Port: 5432
- Database: WeatherDb
- User: weather_user
- Password: weather_password

## Estrutura de Pastas Criada

```
SiteMetos/
├── backend/                    # API .NET 10
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Data/
│   ├── DTOs/
│   └── Mappings/
├── frontend/                   # Aplicação Angular
│   └── src/
│       ├── app/
│       ├── assets/
│       └── index.html
├── docker-compose.yml
├── README.md
└── CONNECTION_STRINGS.md
```

## Próximos Passos Recomendados

1. **Autenticação**: Adicionar JWT
2. **Validações**: Implementar Fluent Validation
3. **Logging**: Configurar Serilog
4. **Testes**: Adicionar xUnit e testes de integração
5. **CI/CD**: GitHub Actions ou Azure DevOps
6. **Frontend**: Adicionar ngx-bootstrap ou Material Design
7. **Cache**: Redis para cache de dados meteorológicos
