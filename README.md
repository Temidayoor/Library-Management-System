# Library Management System API

A RESTful ASP.NET Core Web API for managing library books with JWT-based authentication and authorization.

## Features

- **User Authentication**: Register and login with JWT token generation
- **Book Management**: Full CRUD operations (Create, Read, Update, Delete) for books
- **Search Functionality**: Filter books by title or author
- **Pagination**: Efficient data retrieval with page number and page size parameters
- **JWT Authentication**: All book endpoints are protected and require authentication
- **Swagger/OpenAPI**: Interactive API documentation with JWT authentication support
- **Database Seeding**: Sample books are automatically seeded on application startup

## Prerequisites

- .NET 8.0 SDK or later
- SQL Server (LocalDB, Express, or full SQL Server instance)
- Visual Studio 2022, VS Code, or any IDE that supports .NET development

## Setup Instructions

### 1. Clone or Download the Repository

```bash
git clone <repository-url>
cd "Library Management System"
```

### 2. Configure Database Connection

The application uses SQL Server LocalDB by default. You can modify the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

For a different SQL Server instance, update the connection string accordingly:
- **SQL Server Express**: `Server=localhost\\SQLEXPRESS;Database=LibraryManagementDb;Trusted_Connection=True;`
- **Full SQL Server**: `Server=YOUR_SERVER_NAME;Database=LibraryManagementDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;`

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Run the Application

```bash
cd src
dotnet run
```

The application will:
- Create the database automatically (if it doesn't exist)
- Seed the database with sample books
- Start the API server (typically at `https://localhost:5001` or `http://localhost:5000`)

### 5. Access Swagger UI

Once the application is running, navigate to:
- **Swagger UI**: `https://localhost:5001/swagger` (or `http://localhost:5000/swagger`)

## API Endpoints

### Standard API Response Shape

Most endpoints wrap results in a standard envelope:

```json
{
  "success": true,
  "message": "Optional human-readable message",
  "data": { },
  "errors": null
}
```

- **On success**: `success = true`, `data` contains the payload (or `null` for create actions where only the `Location` header matters).
- **On failure**: `success = false`, `message` explains the error and `errors` (if present) contains a list of validation or domain-level errors.

### Authentication Endpoints

#### Register a New User
```
POST /api/auth/register
Content-Type: application/json

{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "password123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expires": "2024-01-02T12:00:00Z"
}
```

#### Login
```
POST /api/auth/login
Content-Type: application/json

{
  "username": "john_doe",
  "password": "password123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expires": "2024-01-02T12:00:00Z"
}
```

### Book Endpoints (Require Authentication)

All book endpoints require a valid JWT token in the Authorization header:
```
Authorization: Bearer <your_jwt_token>
```

#### Get All Books
```
GET /api/books
GET /api/books?search=title
GET /api/books?pageNumber=1&pageSize=10
GET /api/books?search=title&pageNumber=1&pageSize=10
```

**Response:**
```json
{
  "data": [
    {
      "id": 1,
      "title": "The Great Gatsby",
      "author": "F. Scott Fitzgerald",
      "isbn": "978-0-7432-7356-5",
      "publishedDate": "1925-04-10T00:00:00"
    }
  ],
  "totalCount": 8,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

#### Get Book by ID
```
GET /api/books/{id}
```

#### Create a New Book
```
POST /api/books
Content-Type: application/json

{
  "title": "New Book Title",
  "author": "Author Name",
  "isbn": "978-0-1234-5678-9",
  "publishedDate": "2024-01-01T00:00:00"
}
```

**Successful Response (`201 Created`):**

```json
{
  "success": true,
  "message": "Book created successfully",
  "data": null,
  "errors": null
}
```

#### Update a Book
```
PUT /api/books/{id}
Content-Type: application/json

{
  "title": "Updated Book Title",
  "author": "Updated Author",
  "isbn": "978-0-1234-5678-9",
  "publishedDate": "2024-01-01T00:00:00"
}
```

> **Note (Partial Updates)**: All fields on the update DTO are optional.  
> Any property you **omit** (or send as `null`) will keep its existing value in the database.  
> For example, to update **only the ISBN**:

```json
PUT /api/books/10
Content-Type: application/json

{
  "isbn": "900-1-523-04617-2"
}
```

In this case, `title`, `author`, and `publishedDate` remain unchanged.

#### Delete a Book
```
DELETE /api/books/{id}
```

**Successful Response (`200 OK`):**

```json
{
  "success": true,
  "message": "Book deleted successfully",
  "data": null,
  "errors": null
}
```

**Not Found (`404 Not Found`):**

```json
{
  "success": false,
  "message": "Book with ID 10 not found",
  "data": null,
  "errors": null
}
```

## Testing the API

### Using Swagger UI

1. Start the application with `dotnet run`
2. Navigate to the Swagger UI at `/swagger`
3. First, register a new user using `POST /api/auth/register`
4. Copy the JWT token from the response
5. Click the "Authorize" button at the top of the Swagger page
6. Enter: `Bearer <your_jwt_token>` (include the word "Bearer" followed by a space)
7. Click "Authorize" and then "Close"
8. Now you can test all the protected book endpoints

### Using Postman or HTTP Client

1. **Register/Login** to get a JWT token:
   ```
   POST https://localhost:5001/api/auth/register
   Content-Type: application/json
   
   {
     "username": "testuser",
     "email": "test@example.com",
     "password": "password123"
   }
   ```

2. **Copy the token** from the response

3. **Use the token** in subsequent requests:
   ```
   GET https://localhost:5001/api/books
   Authorization: Bearer <your_jwt_token>
   ```

### Using cURL

```bash
# Register
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"testuser","email":"test@example.com","password":"password123"}'

# Login
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"testuser","password":"password123"}'

# Get all books (replace TOKEN with actual token)
curl -X GET https://localhost:5001/api/books \
  -H "Authorization: Bearer TOKEN"
```

## Project Structure

```
Library Management System/
├── Controllers/          # API Controllers (AuthController, BooksController)
├── Models/              # Domain Entities (Book, User)
├── Data/                # DbContext and Database Seeding
├── DTOs/                # Data Transfer Objects
├── Services/            # Business Logic Layer
├── Repositories/        # Data Access Layer
├── Helpers/             # Exception Handling and Utilities
├── Program.cs           # Application Startup Configuration
└── appsettings.json     # Configuration Settings
```

## Technologies Used

- **ASP.NET Core 8.0**: Web API framework
- **Entity Framework Core 8.0**: ORM for database operations
- **SQL Server**: Database
- **JWT Bearer Authentication**: Token-based authentication
- **BCrypt.Net**: Password hashing
- **Swagger/OpenAPI**: API documentation
- **AutoMapper** (optional): Object mapping

## Configuration

### JWT Settings

JWT configuration is stored in `appsettings.json`:

```json
{
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyForJWTTokenGenerationThatShouldBeAtLeast32CharactersLong",
    "Issuer": "LibraryManagementSystem",
    "Audience": "LibraryManagementSystem",
    "ExpirationInMinutes": 20
  }
}
```

**Important**: In production, store the JWT secret in a secure location (e.g., Azure Key Vault, environment variables, or secrets manager).

## Error Handling

The API returns appropriate HTTP status codes:
- `200 OK`: Successful GET, PUT, DELETE requests
- `201 Created`: Successful POST requests
- `400 Bad Request`: Invalid input data
- `401 Unauthorized`: Missing or invalid JWT token
- `404 Not Found`: Resource not found
- `500 Internal Server Error`: Server errors

## Sample Data

The application automatically seeds the database with 8 sample books on startup, including:
- The Great Gatsby
- To Kill a Mockingbird
- 1984
- Pride and Prejudice
- And more...

## Troubleshooting

### Database Connection Issues

If you encounter database connection errors:
1. Ensure SQL Server is running
2. Verify the connection string in `appsettings.json`
3. Check that the database server allows trusted connections (for Windows Authentication)

### JWT Token Issues

If authentication fails:
1. Ensure you're including "Bearer " prefix before the token
2. Check that the token hasn't expired (default: 20 minutes)
3. Verify JWT settings in `appsettings.json`

### Port Conflicts

If the default ports are in use:
- Modify `launchSettings.json` in the `Properties` folder
- Or use the `--urls` parameter: `dotnet run --urls "http://localhost:5002"`

## License

This project is created for assessment purposes.

## Author

Created as part of a C# recruitment exercise.
