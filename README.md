# .NET 8 Microservices Demo with YARP API Gateway

A complete microservices solution demonstrating best practices for building distributed systems with .NET 8, YARP reverse proxy, JWT authentication, resilience patterns, distributed tracing, and comprehensive monitoring.

## Solution Structure

```
MicroservicesDemo.sln
├── MicroservicesDemo.Gateway          (Port 5000) - YARP API Gateway
├── MicroservicesDemo.AuthService     (Port 5001) - Authentication Service
├── MicroservicesDemo.OrderService    (Port 5002) - Order Management Service
└── MicroservicesDemo.Shared          - Shared DTOs, Contracts, Utilities
```

## Technology Stack

- **.NET 8** - Latest .NET framework
- **YARP** - Reverse proxy for API Gateway
- **SQL Server** - Database with separate schemas per service
- **Entity Framework Core** - ORM with Code-First migrations
- **Polly** - Resilience patterns (Retry, Circuit Breaker, Timeout, Bulkhead)
- **OpenTelemetry** - Distributed tracing and metrics
- **Serilog** - Structured logging
- **Health Checks UI** - Service monitoring dashboard
- **FastEndpoints** - High-performance API endpoints
- **FluentValidation** - Request validation
- **JWT Bearer** - Token-based authentication

## Features

### API Gateway (MicroservicesDemo.Gateway)
- YARP reverse proxy with route configuration
- JWT signature validation (pass-through to downstream services)
- Rate limiting (100 requests per minute per client)
- Request/response logging with correlation IDs
- Health Check UI at `/healthchecks-ui`
- Swagger aggregation
- Global exception handling
- CORS configuration
- OpenTelemetry distributed tracing

### AuthService (MicroservicesDemo.AuthService)
- User registration and login
- JWT token generation and validation
- Password hashing with BCrypt
- Database operations with Polly retry policies
- Health checks for database connectivity
- OpenTelemetry ActivitySource: `MicroservicesDemo.AuthService`
- Correlation ID propagation

**Endpoints:**
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token
- `GET /api/auth/validate` - Validate JWT token
- `GET /api/auth/user/{id}` - Get user details (requires auth)

### OrderService (MicroservicesDemo.OrderService)
- Order CRUD operations
- JWT token validation
- HTTP communication with AuthService
- Full resilience patterns:
  - **Retry**: 3 attempts with exponential backoff
  - **Circuit Breaker**: Break after 5 failures, 30s duration
  - **Timeout**: 10 seconds per request
  - **Bulkhead**: Maximum 10 concurrent calls
- Health checks for database and AuthService
- OpenTelemetry ActivitySource: `MicroservicesDemo.OrderService`

**Endpoints:**
- `GET /api/orders` - Get all orders (requires auth)
- `GET /api/orders/{id}` - Get order by ID (requires auth)
- `POST /api/orders` - Create new order (requires auth)
- `PUT /api/orders/{id}/status` - Update order status (requires auth)

## Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or SQL Server Express)
- Visual Studio 2022 or VS Code with C# extension

## Setup Instructions

### 1. Database Setup

Create a SQL Server database named `MicroservicesDemo`:

```sql
CREATE DATABASE MicroservicesDemo;
```

The services will automatically create the required schemas (`auth` and `orders`) and tables on first run.

### 2. Configuration

All services use the same connection string. Update `appsettings.json` in each service if needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MicroservicesDemo;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### 3. JWT Configuration

All services share the same JWT secret key. For production, use user-secrets or Azure Key Vault:

```bash
# Set user-secret for AuthService
dotnet user-secrets set "Jwt:Key" "YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32CharactersLong!" --project MicroservicesDemo.AuthService

# Set user-secret for OrderService
dotnet user-secrets set "Jwt:Key" "YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32CharactersLong!" --project MicroservicesDemo.OrderService

# Set user-secret for Gateway
dotnet user-secrets set "Jwt:Key" "YourSuperSecretKeyForJWTTokenGenerationMustBeAtLeast32CharactersLong!" --project MicroservicesDemo.Gateway
```

### 4. Run the Services

Open three terminal windows and run each service:

**Terminal 1 - Gateway:**
```bash
cd MicroservicesDemo.Gateway
dotnet run
```

**Terminal 2 - AuthService:**
```bash
cd MicroservicesDemo.AuthService
dotnet run
```

**Terminal 3 - OrderService:**
```bash
cd MicroservicesDemo.OrderService
dotnet run
```

Or use Visual Studio's multiple startup projects feature.

## Testing Scenarios

### 1. Register User and Login

```http
POST http://localhost:5000/api/auth/register
Content-Type: application/json

{
  "username": "testuser",
  "email": "test@example.com",
  "password": "Test1234!"
}
```

```http
POST http://localhost:5000/api/auth/login
Content-Type: application/json

{
  "username": "testuser",
  "password": "Test1234!"
}
```

Save the `token` from the response.

### 2. Create Order with Valid Token

```http
POST http://localhost:5000/api/orders
Authorization: Bearer {your-token}
Content-Type: application/json

{
  "items": [
    {
      "productName": "Laptop",
      "quantity": 1,
      "price": 999.99
    },
    {
      "productName": "Mouse",
      "quantity": 2,
      "price": 29.99
    }
  ]
}
```

### 3. Access Protected Endpoint Without Token

```http
GET http://localhost:5000/api/orders
```

Should return `401 Unauthorized`.

### 4. Health Checks

- Gateway Health Check UI: `http://localhost:5000/healthchecks-ui`
- AuthService Health: `http://localhost:5001/health`
- OrderService Health: `http://localhost:5002/health`

### 5. Swagger Documentation

- Gateway Swagger: `http://localhost:5000/swagger`
- AuthService Swagger: `http://localhost:5001/swagger`
- OrderService Swagger: `http://localhost:5002/swagger`

## Architecture Decisions

### Authentication Flow
1. User registers/logs in via AuthService → receives JWT token
2. Gateway validates JWT signature (doesn't decode claims)
3. Gateway forwards request with Authorization header to downstream service
4. Downstream service validates JWT and extracts claims (userId, username)
5. Service processes request with authenticated user context

### Database Strategy
- Single database (`MicroservicesDemo`) with separate schemas:
  - `auth` schema for AuthService
  - `orders` schema for OrderService
- Code-First migrations per service
- Each service manages its own migrations

### Resilience Patterns
- **Retry**: Exponential backoff (2^attempt seconds) for transient failures
- **Circuit Breaker**: Prevents cascading failures by breaking circuit after 5 consecutive failures
- **Timeout**: Prevents hanging requests (10 seconds)
- **Bulkhead**: Limits concurrent calls to prevent resource exhaustion (10 max)

### Distributed Tracing
- OpenTelemetry with Console exporter (for local development)
- Correlation IDs propagated across all services via HTTP headers
- ActivitySource per service for custom spans
- Trace context propagation via W3C Trace Context headers

## Project Structure

```
MicroservicesDemo.AuthService/
├── Data/
│   └── AuthDbContext.cs
├── Entities/
│   └── User.cs
├── Services/
│   ├── IAuthService.cs
│   ├── AuthService.cs
│   ├── IJwtService.cs
│   └── JwtService.cs
├── Endpoints/
│   └── Auth/
│       ├── RegisterEndpoint.cs
│       ├── LoginEndpoint.cs
│       ├── ValidateEndpoint.cs
│       └── GetUserEndpoint.cs
├── Middleware/
│   ├── CorrelationIdMiddleware.cs
│   └── GlobalExceptionHandler.cs
├── Validators/
│   ├── RegisterRequestValidator.cs
│   └── LoginRequestValidator.cs
└── Program.cs

MicroservicesDemo.OrderService/
├── Data/
│   └── OrderDbContext.cs
├── Entities/
│   ├── Order.cs
│   └── OrderItem.cs
├── Services/
│   ├── IOrderService.cs
│   ├── OrderService.cs
│   ├── IAuthServiceClient.cs
│   └── AuthServiceClient.cs
├── Endpoints/
│   └── Orders/
│       ├── GetAllOrdersEndpoint.cs
│       ├── GetOrderByIdEndpoint.cs
│       ├── CreateOrderEndpoint.cs
│       └── UpdateOrderStatusEndpoint.cs
├── Policies/
│   └── PollyPolicies.cs
└── Program.cs

MicroservicesDemo.Gateway/
├── Middleware/
│   ├── CorrelationIdMiddleware.cs
│   ├── RequestResponseLoggingMiddleware.cs
│   ├── GlobalExceptionHandler.cs
│   └── JwtValidationMiddleware.cs
└── Program.cs
```

## Best Practices Implemented

- ✅ Async/await consistently used
- ✅ Proper exception handling with global middleware
- ✅ Dependency injection for all services
- ✅ RESTful API conventions
- ✅ Input validation with FluentValidation
- ✅ DTOs for API contracts
- ✅ Proper HTTP status codes
- ✅ Configuration options pattern
- ✅ Structured logging with Serilog
- ✅ Health checks for monitoring
- ✅ Distributed tracing with OpenTelemetry
- ✅ Resilience patterns with Polly
- ✅ Correlation IDs for request tracking

## Next Steps

- Add unit tests and integration tests
- Implement API versioning
- Add caching (Redis)
- Implement message queue (RabbitMQ/Azure Service Bus)
- Add API documentation with XML comments
- Deploy to Azure/AWS
- Add containerization (Docker)
- Implement service discovery
- Add metrics dashboard (Prometheus + Grafana)

## License

This is a demo project for educational purposes.
