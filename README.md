# Package Tracking — Full-Stack Demo

Implements the internship task:

- ASP.NET Core 8 + EF Core InMemory (server/)
- React + Vite + TypeScript + Tailwind (client/)

## Run

### 1) Server
```bash
cd server
dotnet restore
dotnet run
# default URL: http://localhost:5214
# Swagger:     http://localhost:5214/swagger
```

### 2) Client
```bash
cd client
npm i
npm run dev
# opens http://localhost:5173
```
The client is configured to call the API at `http://localhost:5214/api` and CORS is enabled for `http://localhost:5173`.

## Features mapped to requirements
- Package List with filters, quick open, status badge
- Package Details with full info, status timeline, available transitions, and confirmation
- Create Package modal (defaults to `Created`, auto tracking number)
- Status transitions enforced in the backend with history + timestamps
- Success/error messages shown in UI
- All calculations/business rules live server-side
- No auth

Optional niceties:
- Validation (FluentValidation)
- Clean layering via service
- Swagger enabled
```