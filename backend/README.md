# Campus Experiences

A complete, production-ready .NET 8 backend solution using Clean Architecture for managing campus experiences, bookings, and payments.

## 🏗️ Architecture

This solution follows Clean Architecture principles with clear separation of concerns:

```
/src
  /Api          - Web API layer (Minimal APIs, JWT auth, Swagger)
  /Application  - Business logic (CQRS with MediatR, FluentValidation)
  /Domain       - Core business entities and rules
  /Infrastructure - External concerns (EF Core, Redis, Stripe, S3)
/tests
  /Api.Tests    - Integration tests
  /Application.Tests - Unit tests for business logic
  /Infrastructure.Tests - Infrastructure service tests
```

## 🚀 Features

- **Clean Architecture** with proper dependency inversion
- **CQRS** pattern with MediatR for command/query separation
- **Domain-Driven Design** with rich domain models and events
- **JWT Authentication** with role-based authorization
- **Stripe Integration** for payments with destination charges
- **Redis** for caching and seat holds
- **PostgreSQL** with EF Core and migrations
- **S3** for image storage
- **OpenSearch** for experience search (placeholder implementation)
- **Rate limiting** and idempotency for critical endpoints
- **Structured logging** with Serilog
- **Health checks** for monitoring
- **Docker** containerization with multi-stage builds
- **Comprehensive testing** with unit and integration tests

## 🗄️ Domain Model

### Core Entities

- **Institution** - Universities/colleges
- **Business** - Companies offering experiences (with Stripe accounts)
- **Experience** - Events/activities with capacity, pricing, and scheduling
- **Student** - Users who can book experiences
- **Booking** - Reservations with payment processing
- **Review** - Student feedback on experiences
- **Promo** - Discount codes and promotions

### Value Objects

- **Money** - Amount with currency
- **ImageRef** - Image URLs with metadata
- **DateRange** - Start and end dates

### Domain Events

- **BookingConfirmed** - Triggered when payment succeeds
- **BookingCancelled** - Triggered when booking is cancelled
- **BusinessApproved** - Triggered when business is approved

## 🛠️ Prerequisites

- .NET 8 SDK
- Docker and Docker Compose
- PostgreSQL (via Docker)
- Redis (via Docker)
- Stripe account for payments
- AWS account for S3 (optional for development)

## 🚀 Quick Start

### 1. Environment Setup

Copy and configure environment variables:

```bash
# Required environment variables
export STRIPE_SECRET_KEY="sk_test_your_stripe_secret_key"
export STRIPE_WEBHOOK_SECRET="whsec_your_webhook_secret"
export JWT_ISSUER="https://your-auth-provider.com"
export JWT_AUDIENCE="campusexperiences"

# Optional (defaults provided)
export DB_CONNECTION="Host=localhost;Port=5432;Database=campusxp;Username=postgres;Password=postgres"
export REDIS_CONNECTION="localhost:6379"
export S3_BUCKET_MEDIA="campusxp-media"
export S3_BUCKET_TICKETS="campusxp-tickets"
export AWS_ACCESS_KEY_ID="your_aws_key"
export AWS_SECRET_ACCESS_KEY="your_aws_secret"
export CORS_ORIGINS="http://localhost:3000,http://localhost:3001"
```

### 2. Start Infrastructure Services

```bash
# Start PostgreSQL, Redis, and OpenSearch
make dev-up
# OR
docker-compose up postgres redis opensearch -d
```

### 3. Run Database Migrations

```bash
make db-migrate
# OR
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

### 4. Start the API

```bash
# Option 1: Run locally
make run-local
# OR
dotnet run --project src/Api

# Option 2: Run with Docker
make run
# OR
docker-compose up -d
```

### 5. Access the API

- **API**: http://localhost:8080
- **Swagger UI**: http://localhost:8080/swagger
- **Health Check**: http://localhost:8080/health/ready
- **OpenSearch Dashboards**: http://localhost:5601 (if using Docker)

## 📚 API Documentation

### Authentication

The API uses JWT Bearer tokens with role-based authorization:

- **Student**: Can create bookings and reviews
- **Business**: Can create and manage experiences
- **Admin**: Can approve businesses

### Key Endpoints

#### Institutions
- `GET /api/v1/institutions` - List all institutions

#### Businesses
- `POST /api/v1/businesses` - Create a business (public)
- `POST /api/v1/businesses/{id}/approve` - Approve business (Admin)

#### Experiences
- `GET /api/v1/experiences` - List experiences with filtering
- `GET /api/v1/experiences/{id}` - Get experience details
- `POST /api/v1/experiences` - Create experience (Business)
- `PUT /api/v1/experiences/{id}` - Update experience (Business)

#### Bookings
- `POST /api/v1/bookings` - Create booking (Student, requires Idempotency-Key)
- `GET /api/v1/bookings/{id}` - Get booking details
- `GET /api/v1/me/bookings` - Get user's bookings (Student)

#### Payments
- `POST /api/v1/payments/intent` - Create payment intent (Student)
- `POST /api/v1/webhooks/stripe` - Stripe webhook handler

#### Reviews
- `POST /api/v1/reviews` - Create review (Student)

## 🔄 Sample Flow: Booking and Payment

Here's a complete curl example for the booking and payment flow:

### 1. Create a Business

```bash
curl -X POST http://localhost:8080/api/v1/businesses \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Adventure Tours Co",
    "description": "Outdoor adventure experiences for students",
    "contactEmail": "info@adventuretours.com",
    "contactPhone": "+1-555-0123",
    "institutionId": "00000000-0000-0000-0000-000000000001",
    "website": "https://adventuretours.com"
  }'
```

### 2. Approve the Business (Admin)

```bash
curl -X POST http://localhost:8080/api/v1/businesses/{business-id}/approve \
  -H "Authorization: Bearer {admin-jwt-token}" \
  -H "Content-Type: application/json"
```

### 3. Create an Experience (Business)

```bash
curl -X POST http://localhost:8080/api/v1/experiences \
  -H "Authorization: Bearer {business-jwt-token}" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Mountain Hiking Adventure",
    "description": "A guided hiking experience in the mountains",
    "category": "Outdoor",
    "capacity": 20,
    "priceAmount": 49.99,
    "currency": "USD",
    "startAt": "2024-06-15T09:00:00Z",
    "endAt": "2024-06-15T17:00:00Z",
    "location": "Blue Ridge Mountains",
    "hasStudentDiscount": true,
    "studentDiscountPercentage": 20,
    "instructions": "Meet at the campus parking lot at 8:30 AM"
  }'
```

### 4. Create a Booking (Student)

```bash
curl -X POST http://localhost:8080/api/v1/bookings \
  -H "Authorization: Bearer {student-jwt-token}" \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: booking-12345" \
  -d '{
    "experienceId": "{experience-id}",
    "quantity": 2
  }'
```

### 5. Create Payment Intent (Student)

```bash
curl -X POST http://localhost:8080/api/v1/payments/intent \
  -H "Authorization: Bearer {student-jwt-token}" \
  -H "Content-Type: application/json" \
  -d '{
    "bookingId": "{booking-id}"
  }'
```

### 6. Process Payment (Client-side with Stripe)

Use the returned `clientSecret` with Stripe's client-side SDK to process the payment.

### 7. Webhook Confirmation

Stripe will send a webhook to confirm the payment, which will:
- Update the booking status to "Confirmed"
- Generate a QR code for check-in
- Release the seat hold in Redis

## 🧪 Testing

### Run All Tests

```bash
make test
# OR
dotnet test CampusExperiences.sln
```

### Test Categories

- **Unit Tests**: Business logic validation in Application layer
- **Integration Tests**: End-to-end API testing with WebApplicationFactory
- **Infrastructure Tests**: Service implementations with mocking

## 🚀 Deployment

### Production Considerations

1. **Environment Variables**: Set all required environment variables
2. **Database**: Use managed PostgreSQL (AWS RDS, Azure Database, etc.)
3. **Redis**: Use managed Redis (AWS ElastiCache, Azure Cache, etc.)
4. **Monitoring**: Configure structured logging and health checks
5. **Security**: Enable HTTPS, configure CORS properly
6. **Scaling**: Consider using container orchestration (Kubernetes, ECS)

### Docker Production Build

```bash
# Build production image
docker build -f src/Api/Dockerfile -t campusexperiences:latest .

# Run with production configuration
docker run -d \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e DB_CONNECTION="your-production-db-connection" \
  -e STRIPE_SECRET_KEY="your-production-stripe-key" \
  campusexperiences:latest
```

## 🏗️ Development

### Adding New Features

1. **Domain**: Add entities, value objects, or domain events in `/src/Domain`
2. **Application**: Create commands/queries with handlers and validators in `/src/Application`
3. **Infrastructure**: Implement external service integrations in `/src/Infrastructure`
4. **API**: Add endpoints in `/src/Api/Extensions`
5. **Tests**: Add corresponding tests in `/tests`

### Database Migrations

```bash
# Add new migration
dotnet ef migrations add MigrationName --project src/Infrastructure --startup-project src/Api

# Update database
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

## 📋 TODO / Future Enhancements

- [ ] Implement actual OpenSearch integration
- [ ] Add email notifications for bookings
- [ ] Implement business analytics dashboard
- [ ] Add file upload endpoints for experience images
- [ ] Implement booking cancellation with refunds
- [ ] Add experience categories management
- [ ] Implement waitlist functionality
- [ ] Add bulk operations for businesses
- [ ] Implement audit logging
- [ ] Add API versioning strategy

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes with tests
4. Ensure all tests pass
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

For questions or issues:
1. Check the [API documentation](http://localhost:8080/swagger) when running locally
2. Review the test cases for usage examples
3. Open an issue for bugs or feature requests

---

Built with ❤️ using .NET 8, Clean Architecture, and modern development practices.
