# ShiftWise

A full-stack application for tracking work shifts,
working hours, and estimated gross earnings.

## Tech Stack

- Frontend: React + TypeScript
- Backend: ASP.NET Core (C#)
- Database: PostgreSQL
- Containerization: Docker

## Project Status

In development.

## Local Development

### Requirements

- Node.js and npm
- .NET 10 SDK
- Docker Desktop
- Git

### 1. Start PostgreSQL

Create a local `.env` file in the project root containing
`POSTGRES_USER` and `POSTGRES_PASSWORD`.

Never commit credentials to Git.

From the project root:

```bash
docker compose up -d
```

### 2. Start the Backend

Navigate to the backend directory:

```bash
cd backend
```

Configure `ConnectionStrings:DefaultConnection`
through .NET User Secrets before starting.

```bash
dotnet run
```

Development API: https://localhost:5268

Database check: /api/Database/connection

Swagger UI: https://localhost:5268/swagger

### 3. Start the Frontend

In another terminal, from the project root:

```bash
cd frontend
npm install
npm run dev
```

Frontend: http://localhost:5173

### 4. Verify

Run these commands inside the frontend folder:

```bash
npm run lint
npm run build
```

For the backend, run this inside the backend folder:

```bash
dotnet build
```

## Git Workflow

- `main` is our primary branch.
- Use feature branches for development tasks.
- Use descriptive Conventional Commit messages.
- Open a pull request to merge completed features.
- Run relevant checks before merging.
- Never commit passwords or local secret files.