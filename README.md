# TodoApiDapper

A minimal **Todo API** built with **ASP.NET Core**, **Dapper**, and **PostgreSQL**.

## Features

- Full CRUD operations on Todos
- Uses Dapper for lightweight database access
- PostgreSQL as the backend
- Easy to test with Postman or Swagger

## Project Structure

- `Models/Todo.cs` - Todo entity
- `Repositories/ITodoRepository.cs` - Repository interface
- `Repositories/TodoRepository.cs` - Dapper implementation
- `Controllers/TodosController.cs` - API endpoints

## Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL server

### Setup

1. Create the database in PostgreSQL:

```sql
CREATE DATABASE tododb;
CREATE TABLE todo (
    id SERIAL PRIMARY KEY,
    name VARCHAR(255),
    iscompleted BOOLEAN
);
