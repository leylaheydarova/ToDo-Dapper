# ToDo - ASP.NET Core MVC + Dapper

A minimal **Todo web application** built with **ASP.NET Core MVC**, **Dapper**, and **PostgreSQL**. The application is containerized with **Docker** and deployed to the cloud.

This project was my **first practical experience with Dapper, Docker, and application deployment**, taking the application from local development to a publicly accessible production environment.

## Features

* Full CRUD operations on Todos
* MVC-based web application
* Lightweight database access with Dapper
* PostgreSQL database
* Dockerized ASP.NET Core application
* Cloud-hosted PostgreSQL database
* Cloud deployment

## Tech Stack

* **ASP.NET Core 8 MVC**
* **Dapper**
* **PostgreSQL**
* **Npgsql**
* **Docker**
* **Docker Hub**
* **Render**
* **Aiven**

## Project Structure

* `Models/Todo.cs` — Todo entity
* `Repositories/ITodoRepository.cs` — Repository interface
* `Repositories/TodoRepository.cs` — Dapper repository implementation
* `Controllers/HomeController.cs` — MVC controller
* `Views/` — Razor views for the web interface

## Database

The application uses PostgreSQL as its database.

The `todo` table contains:

```sql
CREATE TABLE todo (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255),
    iscompleted BOOLEAN
);
```

The database is hosted on **Aiven** in the deployed version of the application.

## Docker

The application is containerized using Docker with a multi-stage Dockerfile.

The Docker image is published to Docker Hub and used as the deployment artifact for the production application.

## Deployment

The application was deployed using the following workflow:

```text
ASP.NET Core MVC
       ↓
     Dapper
       ↓
   PostgreSQL
       ↓
     Docker
       ↓
  Docker Hub
       ↓
    Render
       ↓
 Aiven PostgreSQL
       ↓
 Public Web Application
```

The production application is hosted on **Render**, while PostgreSQL is hosted on **Aiven**.

## Getting Started

### Prerequisites

* .NET 8 SDK
* PostgreSQL
* Docker (optional)

### Run Locally

Clone the repository:

```bash
git clone https://github.com/leylabadalzada/ToDo-Dapper.git
```

Navigate to the project:

```bash
cd ToDo-Dapper
```

Configure the PostgreSQL connection string in `appsettings.json` or through environment variables.

Then run:

```bash
dotnet restore
dotnet run
```

## Running with Docker

Build the Docker image:

```bash
docker build -t todo-app .
```

Run the container:

```bash
docker run -p 8080:8080 todo-app
```

## Live Demo

The application is publicly deployed and available here:

**Live Demo:** https://to-do-app-1hgy.onrender.com/

## Future Improvements

* Google OAuth authentication
* User-specific Todo lists
* Authorization
* Improved validation
* Additional UI improvements

## What I Learned

This project was an important practical milestone in my backend development journey.

It was my first project where I worked practically with:

* **Dapper** for database access
* **Docker** for containerization
* **Docker Hub** for image distribution
* **Aiven** for cloud PostgreSQL
* **Render** for application deployment

The application was successfully moved from a local development environment to a publicly accessible cloud deployment.
