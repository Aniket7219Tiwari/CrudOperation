# WebApplication4 - Product CRUD API

A comprehensive ASP.NET Core 8 RESTful API with complete CRUD (Create, Read, Update, Delete) operations using Dependency Injection architecture.

## Features Implemented

? **Create** - Add new products  
? **Read** - Retrieve single or all products  
? **Update** - Edit existing products  
? **Delete** - Remove products  
? **Dependency Injection** - IoC container for services  
? **Error Handling** - Comprehensive exception handling with proper HTTP status codes  
? **Logging** - Built-in logging for all operations  
? **CORS Support** - Cross-origin requests enabled  
? **Swagger/OpenAPI** - Interactive API documentation  

## Project Structure

```
WebApplication4/
??? Controllers/
?   ??? ProductsController.cs     # CRUD API endpoints
?   ??? WeatherForecastController.cs
??? Models/
?   ??? Product.cs                # Product data model
?   ??? WeatherForecast.cs
??? Services/
?   ??? ProductService.cs         # Business logic layer
??? Program.cs                    # Application startup & DI configuration
??? WebApplication4.csproj
```

## API Endpoints

### Base URL: `api/products`

#### 1. Get All Products
```http
GET /api/products
```
**Response**: Returns array of all products
```json
[
  {
    "id": 1,
    "name": "Laptop",
    "description": "High-performance laptop",
    "price": 999.99,
    "quantity": 5,
    "createdAt": "2024-01-01T00:00:00Z",
    "updatedAt": "2024-01-01T00:00:00Z"
  }
]
```

#### 2. Get Product by ID
```http
GET /api/products/{id}
```
**Example**: `GET /api/products/1`  
**Response**: Single product object  
**Status**: 200 OK or 404 Not Found

#### 3. Create Product
```http
POST /api/products
Content-Type: application/json

{
  "name": "Monitor",
  "description": "4K Display Monitor",
  "price": 299.99,
  "quantity": 15
}
```
**Response**: Created product with assigned ID  
**Status**: 201 Created

#### 4. Update Product
```http
PUT /api/products/{id}
Content-Type: application/json

{
  "name": "Updated Laptop",
  "description": "Updated description",
  "price": 1099.99,
  "quantity": 8
}
```
**Status**: 204 No Content or 404 Not Found

#### 5. Delete Product
```http
DELETE /api/products/{id}
```
**Example**: `DELETE /api/products/1`  
**Status**: 204 No Content or 404 Not Found

## HTTP Status Codes

| Code | Description |
|------|-------------|
| 200 | OK - Request successful |
| 201 | Created - Resource created successfully |
| 204 | No Content - Successful update/delete |
| 400 | Bad Request - Invalid input or validation error |
| 404 | Not Found - Resource doesn't exist |
| 500 | Internal Server Error - Server-side error |

## Architecture

### Dependency Injection Flow

```
HTTP Request
    ?
ProductsController (Receives request)
    ?
IProductService (Injected interface)
    ?
ProductService (Business logic & validation)
    ?
In-Memory Product List (Data storage)
    ?
HTTP Response
```

### Layers

1. **Controller Layer** (`ProductsController`)
   - Handles HTTP requests and responses
   - Input validation
   - Error handling and logging

2. **Service Layer** (`ProductService`)
   - Business logic
   - Data validation
   - CRUD operations
   - In-memory data management

3. **Model Layer** (`Product`)
   - Data structure definition
   - Properties: Id, Name, Description, Price, Quantity, CreatedAt, UpdatedAt

## Running the Application

1. **Prerequisites**
   - .NET 8 SDK installed
   - Visual Studio 2022 or VS Code with C# extension

2. **Build**
   ```bash
   dotnet build
   ```

3. **Run**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI**
   - Navigate to: `https://localhost:5001/swagger` (HTTPS)
   - Or: `http://localhost:5000/swagger` (HTTP)

## Validation Rules

- **Product Name**: Required, non-empty string
- **Price**: Must be greater than zero
- **Quantity**: Can be zero or positive
- **Description**: Optional field

## Example cURL Commands

### Get All Products
```bash
curl -X GET "https://localhost:5001/api/products" -H "accept: application/json"
```

### Create Product
```bash
curl -X POST "https://localhost:5001/api/products" \
  -H "Content-Type: application/json" \
  -d '{"name":"Tablet","description":"iPad Pro","price":599.99,"quantity":10}'
```

### Get Product by ID
```bash
curl -X GET "https://localhost:5001/api/products/1" -H "accept: application/json"
```

### Update Product
```bash
curl -X PUT "https://localhost:5001/api/products/1" \
  -H "Content-Type: application/json" \
  -d '{"name":"Updated Tablet","description":"iPad Pro 2024","price":699.99,"quantity":12}'
```

### Delete Product
```bash
curl -X DELETE "https://localhost:5001/api/products/1"
```

## Logging

All operations are logged with appropriate levels:
- **Information**: Standard operations (GET, POST, PUT, DELETE)
- **Warning**: Not found errors
- **Error**: Exceptions and validation failures

## Sample Data

The application comes pre-populated with 3 sample products:

1. **Laptop** - $999.99 (5 in stock)
2. **Mouse** - $29.99 (50 in stock)
3. **Keyboard** - $79.99 (30 in stock)

## Notes

- Data is stored in-memory and will be reset on application restart
- For production, consider integrating a database (SQL Server, MongoDB, etc.)
- CORS is configured to allow all origins for development purposes
- Production deployment should restrict CORS to specific domains
