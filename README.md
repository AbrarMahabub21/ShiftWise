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

From the project root:

```bash
docker compose up -d
```

Create a local `.env` file containing
`POSTGRES_USER` and `POSTGRES_PASSWORD`.
Never commit credentials to Git.

### 2. Start the Backend

```bash
cd backend
dotnet run
```

Configure `ConnectionStrings:DefaultConnection`
through .NET User Secrets before starting.

Development API: http://localhost:5268

Database check: /api/health/database

### 3. Start the Frontend

In another terminal:

```bash
cd frontend
npm install
npm run dev
```

Frontend: http://localhost:5173

### 4. Verify

```bash
npm run lint
npm run build
```

Run these commands inside the frontend folder.

For the backend:

```bash
dotnet build
```

Run this inside the backend folder.

## Git Workflow

- `main` is our primary branch.
- Use feature branches for development tasks.
- Use descriptive Conventional Commit messages.
- Open a pull request to merge completed features.
- Run relevant checks before merging.
- Never commit passwords or local secret files.
