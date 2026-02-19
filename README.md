# Test TCC Project

This project is a clean architecture application using .NET 9 for the backend and Angular for the frontend.

## Prerequisites

Ensure you have the following installed:

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for PostgreSQL)
- [.NET 9.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [Node.js](https://nodejs.org/) (v18 or later)

## Getting Started

### 1. Database Setup

The project uses PostgreSQL running in a Docker container.

1.  Open a terminal in the solution root (where `docker-compose.yml` is located).
2.  Run the database container:
    ```bash
    docker-compose up -d
    ```

### 2. Backend Setup (API)

1.  Navigate to the Web API project directory:
    ```bash
    cd src/Web
    ```
2.  Run the application:
    ```bash
    dotnet run
    ```
    The API will start (usually on `https://localhost:7120` or similar, check the terminal output).
    Swagger UI is available at `/swagger/index.html`.

### 3. Frontend Setup (SPA)

1.  Navigate to the Angular project directory:
    ```bash
    cd src/Web/spa
    ```
2.  Install dependencies:
    ```bash
    npm install
    ```
3.  Start the development server:
    ```bash
    npm start
    ```
4.  Open your browser and navigate to `http://localhost:4200`.

## Features

- **Clean Architecture**: Separation of concerns (Domain, Application, Infrastructure, Web).
- **CQRS**: Uses MediatR for Command Query Responsibility Segregation.
- **Auto-Refresh**: The list updates automatically after adding or deleting items.
