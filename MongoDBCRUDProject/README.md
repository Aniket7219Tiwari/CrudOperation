# MongoDB CRUD Project

A comprehensive .NET 8 RESTful API with MongoDB integration, implementing CRUD operations with Dependency Injection architecture.

## Features

- **MongoDB Integration**: Full integration with MongoDB using the official .NET Driver
- **RESTful API**: Complete CRUD operations (Create, Read, Update, Delete)
- **Dependency Injection**: IoC container with service, repository, and context layers
- **Data Validation**: Input validation and error handling
- **Swagger Documentation**: Auto-generated API documentation
- **CORS Support**: Cross-Origin Resource Sharing enabled

## Project Structure

```
MongoDBCRUDProject/
??? Controllers/           # API endpoints
??? Data/                 # MongoDB context
??? Models/               # Data models
??? Repositories/         # Data access layer
??? Services/             # Business logic layer
??? Program.cs            # Application startup
??? appsettings.json      # Configuration
??? MongoDBCRUDProject.csproj
```

## Prerequisites

- .NET 8 SDK
- MongoDB 4.0 or higher (local or remote)

## Configuration

Update `appsettings.json` with your MongoDB connection details:

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "ProductDb"
  }
}
```

## Running the Project

1. Ensure MongoDB is running
2. Run the application:
   ```bash
   dotnet run
   ```
3. Access Swagger UI at `https://localhost:5001/swagger`

## API Endpoints

### Get All Products
```
GET /api/products
```

### Get Product by ID
```
GET /api/products/{id}
```

### Get Products by Category
```
GET /api/products/category/{category}
```

### Create Product
```
POST /api/products
Content-Type: application/json

{
  "name": "Product Name",
  "description": "Product Description",
  "price": 99.99,
  "stock": 10,
  "category": "Electronics"
}
```

### Update Product
```
PUT /api/products/{id}
Content-Type: application/json

{
  "name": "Updated Name",
  "description": "Updated Description",
  "price": 99.99,
  "stock": 10,
  "category": "Electronics"
}
```

### Delete Product
```
DELETE /api/products/{id}
```

## Architecture Layers

1. **Controller Layer**: Handles HTTP requests/responses
2. **Service Layer**: Implements business logic and validation
3. **Repository Layer**: Encapsulates data access logic
4. **Data Layer**: MongoDB context and connection management

## Error Handling

The API returns appropriate HTTP status codes:
- `200 OK`: Successful GET request
- `201 Created`: Successful POST request
- `204 No Content`: Successful PUT/DELETE request
- `400 Bad Request`: Validation errors
- `404 Not Found`: Resource not found
- `500 Internal Server Error`: Server errors
