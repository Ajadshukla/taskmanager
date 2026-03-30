# Task Manager (Angular + ASP.NET Core)

This repository contains:

- frontend/task-manager-ui: Angular 21 frontend
- WebApplication1/WebApplication1: ASP.NET Core Web API + MVC backend (.NET 10)

## Prerequisites

- Node.js + npm
- .NET SDK 10
- MySQL server

## Configure backend connection string

Set the connection string using environment variables (recommended):

PowerShell:

$env:ConnectionStrings__DefaultConnection = "server=localhost;database=TaskManagerDB;user=root;password=YOUR_PASSWORD"

Or update WebApplication1/WebApplication1/appsettings.json for local development.

## Run backend

cd WebApplication1/WebApplication1
dotnet run

API default URL is shown by the runtime output.

## Run frontend

cd frontend/task-manager-ui
npm install
npm run start

Open http://localhost:4200.

## Quality checks

Frontend:

npm run test -- --watch=false
npm run build

Backend:

dotnet build

## Notes

- Swagger UI is enabled in Development environment only.
- Build artifacts and dependencies are excluded via root .gitignore.
