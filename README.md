# Campus Experiences - Full Stack Solution

A complete, production-ready full-stack application for managing campus experiences, bookings, and payments.

## 🎯 Full-Stack Architecture

This solution includes both a **React frontend** and **.NET 8 backend** that are fully integrated:

### Frontend (React + TypeScript)
- 🎨 Modern React app with TypeScript and Tailwind CSS
- 📱 Mobile-first responsive design with beautiful UI
- 🔐 JWT authentication with role-based access
- 🔄 Real-time API integration with type safety
- 💳 Stripe payment integration (client-side)
- ⚡ Optimistic updates and error handling

### Backend (.NET 8 Clean Architecture)
- 🏗️ Clean Architecture with CQRS and MediatR
- 🗄️ PostgreSQL with EF Core and migrations
- 🚀 Redis for caching and seat holds
- 💰 Stripe payments with destination charges
- 🔍 OpenSearch for experience discovery
- 📊 Structured logging and health checks

## 🚀 Quick Start

### Option 1: Start Everything (Recommended)
```bash
# Start both frontend and backend with one command
./scripts/start-dev.sh

# Access the applications
Frontend: http://localhost:3000
Backend:  http://localhost:8080
Swagger:  http://localhost:8080/swagger
```

### Option 2: Start Individually

#### Backend Only
```bash
cd backend
make dev-up      # Start PostgreSQL, Redis, OpenSearch
make db-migrate  # Run database migrations
make run-local   # Start API on :8080
```

#### Frontend Only (requires backend running)
```bash
cd frontend
npm install
npm run dev      # Start on :3000
```

## 🔗 Integration Features

### ✅ Fully Connected
- **Experience Discovery**: Frontend fetches real data from backend API
- **Booking Flow**: Complete booking creation with payment processing
- **Authentication**: JWT-based auth with automatic token management
- **Real-time Updates**: Data synchronization between frontend and backend
- **Error Handling**: Graceful fallbacks and user-friendly error messages
- **Type Safety**: TypeScript interfaces match backend DTOs exactly

### 🔄 Data Flow Example
1. **User browses experiences** → Frontend calls `GET /api/v1/experiences`
2. **User creates booking** → Frontend calls `POST /api/v1/bookings` with idempotency
3. **Payment processing** → Frontend calls `POST /api/v1/payments/intent`
4. **Stripe webhook** → Backend confirms payment and updates booking
5. **QR code generation** → Backend generates QR code for check-in

## 📚 Documentation

- **[Backend Documentation](backend/README.md)** - .NET 8 API details
- **[Integration Guide](INTEGRATION.md)** - Frontend-backend connection details
- **[API Documentation](http://localhost:8080/swagger)** - Interactive API docs (when running)

## 🛠️ Development

### Environment Variables

Create `frontend/.env.local`:
```env
NEXT_PUBLIC_API_URL=http://localhost:8080
NEXT_PUBLIC_ENABLE_MOCK_AUTH=true
NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY=pk_test_...
```

Backend environment variables are configured in `backend/src/Api/appsettings.Development.json`.

### Testing

```bash
# Backend tests
cd backend && dotnet test

# Frontend tests (when implemented)
cd frontend && npm test

# Integration testing
# 1. Start both frontend and backend
# 2. Complete onboarding flow
# 3. Create a booking
# 4. Verify data in both UIs
```

## 🚀 Production Deployment

### Frontend (Vercel/Netlify)
```bash
cd frontend
npm run build
npm start
```

### Backend (Docker)
```bash
cd backend
docker-compose up -d
```

## 📊 Tech Stack

### Frontend
- **React 18** with TypeScript
- **Tailwind CSS** for styling
- **Framer Motion** for animations
- **Radix UI** components
- **Custom API client** with React hooks

### Backend
- **.NET 8** with Clean Architecture
- **PostgreSQL** with EF Core
- **Redis** for caching
- **Stripe** for payments
- **OpenSearch** for search
- **Docker** containerization

## 🎨 Features

### Student Experience
- 🏫 Campus selection and onboarding
- 🔍 Search and filter experiences
- 📅 Real-time booking with seat holds
- 💳 Secure payment processing
- 📱 QR codes for check-in
- ⭐ Review and rating system

### Business Features
- 🏢 Business registration and approval
- 📋 Experience creation and management
- 💰 Revenue tracking with Stripe
- 📊 Analytics and reporting (planned)

### Admin Features
- ✅ Business approval workflow
- 🏛️ Institution management
- 📈 Platform analytics (planned)

## 🔒 Security

- **JWT Authentication** with role-based access control
- **Input Validation** on both frontend and backend
- **Rate Limiting** on critical endpoints
- **CORS Protection** with configurable origins
- **Idempotency** for booking operations
- **Secure Payment Processing** via Stripe

## 🆘 Support

### Common Issues
1. **Services not starting**: Check Docker is running
2. **API connection errors**: Verify backend is on port 8080
3. **Authentication issues**: Check JWT configuration
4. **Database errors**: Run migrations with `make db-migrate`

### Getting Help
1. Check the [Integration Guide](INTEGRATION.md)
2. View API docs at http://localhost:8080/swagger
3. Check application logs in `logs/` directory
4. Review test cases for usage examples

---

**Built with ❤️ using modern full-stack development practices** 🚀
