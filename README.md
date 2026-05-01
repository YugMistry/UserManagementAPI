# User Management API

A simple RESTful API built with ASP.NET Core for managing users.

## Features
- Full CRUD operations (GET, POST, PUT, DELETE)
- Input validation on all endpoints
- Logging middleware (logs every request and response)
- Authentication middleware (API Key based)
- Swagger UI for easy testing

## How to Run

### Option 1: Visual Studio
1. Open `UserManagementAPI.csproj` in Visual Studio
2. Press `F5` or click the green Run button
3. Swagger UI opens automatically in your browser

### Option 2: Terminal
```bash
dotnet run
```
Then open: `https://localhost:5001/swagger`

## API Endpoints

| Method | URL | Description |
|--------|-----|-------------|
| GET | /api/users | Get all users |
| GET | /api/users/{id} | Get user by ID |
| POST | /api/users | Create a new user |
| PUT | /api/users/{id} | Update a user |
| DELETE | /api/users/{id} | Delete a user |

## Authentication
All API calls (except Swagger) require this header:
```
X-Api-Key: my-secret-api-key-123
```

## Example Request Body (POST/PUT)
```json
{
  "name": "John Doe",
  "email": "john@example.com",
  "age": 25
}
```

## Validation Rules
- Name: required, cannot be empty
- Email: required, must contain @ and .
- Age: required, must be between 1 and 120
- Email must be unique per user
