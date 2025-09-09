# Frontend-Backend Integration Guide

This document explains how the React frontend connects to the .NET 8 backend API.

## 🔗 Integration Overview

The frontend and backend are now fully connected with:

- **Type-safe API client** with automatic error handling
- **React hooks** for all backend operations
- **Authentication context** with JWT token management
- **Real-time data synchronization** between frontend and backend
- **Graceful fallbacks** to mock data during development

## 🏗️ Architecture

```
Frontend (React)           Backend (.NET 8)
├── AuthContext           ↔ JWT Authentication
├── API Client            ↔ Minimal APIs
├── React Hooks           ↔ CQRS Commands/Queries
├── TypeScript Types      ↔ DTOs
└── Components            ↔ Domain Entities
```

## 📁 New Files Created

### API Integration Layer
- `frontend/lib/api-client.ts` - HTTP client with auth & error handling
- `frontend/lib/config.ts` - Environment configuration
- `frontend/lib/formatters.ts` - Data transformation utilities

### Type Definitions
- `frontend/types/api.ts` - TypeScript interfaces matching backend DTOs

### React Hooks
- `frontend/hooks/useApi.ts` - Generic API hooks
- `frontend/hooks/useExperiences.ts` - Experience CRUD operations
- `frontend/hooks/useBookings.ts` - Booking & payment operations
- `frontend/hooks/useBusinesses.ts` - Business management
- `frontend/hooks/useInstitutions.ts` - Institution data
- `frontend/hooks/useReviews.ts` - Review operations

### Authentication
- `frontend/contexts/AuthContext.tsx` - JWT auth management
- `frontend/components/login-form.tsx` - Login component

## 🔄 Data Flow Examples

### 1. Experience Discovery
```typescript
// Frontend Hook
const { data, loading, error } = useExperiences({
  institutionId: user?.institutionId,
  category: 'Food & Drink',
  take: 20
});

// Backend API
GET /api/v1/experiences?institutionId=123&category=Food%20%26%20Drink&take=20
```

### 2. Booking Creation
```typescript
// Frontend
const createBooking = useCreateBooking();
const result = await createBooking.mutate({
  experienceId: '123',
  quantity: 2,
  idempotencyKey: 'booking-456'
});

// Backend API
POST /api/v1/bookings
Headers: { "Idempotency-Key": "booking-456" }
Body: { "experienceId": "123", "quantity": 2 }
```

### 3. Payment Processing
```typescript
// Frontend
const createPaymentIntent = useCreatePaymentIntent();
const paymentResult = await createPaymentIntent.mutate({
  bookingId: '789'
});

// Backend API
POST /api/v1/payments/intent
Body: { "bookingId": "789" }
Response: { "clientSecret": "pi_xxx_secret_xxx" }
```

## 🔐 Authentication Flow

### Development Mode (Mock Auth)
1. User selects campus in onboarding
2. Auto-login with mock JWT token
3. Token stored in localStorage
4. All API calls include `Authorization: Bearer <token>`

### Production Mode
1. Replace mock auth with real OAuth/JWT provider
2. Update `AuthContext.tsx` login method
3. Configure JWT validation in backend

## 🛠️ Setup Instructions

### 1. Start Backend Services
```bash
cd backend
make dev-up  # Start PostgreSQL, Redis, OpenSearch
make run-local  # Start API on :8080
```

### 2. Configure Frontend
```bash
cd frontend

# Install dependencies (if not already done)
npm install

# Set environment variables
export NEXT_PUBLIC_API_URL=http://localhost:8080
export NEXT_PUBLIC_ENABLE_MOCK_AUTH=true

# Start frontend
npm run dev  # Runs on :3000
```

### 3. Test Integration
1. Open http://localhost:3000
2. Complete onboarding (auto-login happens)
3. Browse experiences (fetched from backend)
4. Create a booking (calls backend API)
5. View bookings (real data from backend)

## 🧪 Testing the Integration

### Quick Test Commands
```bash
# Test backend API directly
curl http://localhost:8080/api/v1/institutions

# Test with authentication
curl -H "Authorization: Bearer <token>" \
     http://localhost:8080/api/v1/bookings/me
```

### Frontend Testing
1. **Experience Discovery**: Search and filter experiences
2. **Booking Flow**: Create booking → Payment → Confirmation
3. **My Bookings**: View booking history with QR codes
4. **Authentication**: Login/logout functionality

## 🔧 Configuration

### Environment Variables

#### Frontend (.env.local)
```env
NEXT_PUBLIC_API_URL=http://localhost:8080
NEXT_PUBLIC_ENABLE_MOCK_AUTH=true
NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY=pk_test_...
```

#### Backend (already configured)
```env
DB_CONNECTION=Host=localhost;Port=5432;Database=campusxp;Username=postgres;Password=postgres
REDIS_CONNECTION=localhost:6379
STRIPE_SECRET_KEY=sk_test_...
JWT_ISSUER=https://dev.issuer.example
```

## 🚀 Production Deployment

### 1. Frontend Build
```bash
cd frontend
npm run build
npm start
```

### 2. Backend Deployment
```bash
cd backend
docker-compose up -d
```

### 3. Environment Setup
- Set production API URL in frontend
- Configure real authentication provider
- Update CORS origins in backend
- Set production Stripe keys

## 📊 API Response Examples

### List Experiences
```json
{
  "success": true,
  "data": [
    {
      "id": "123e4567-e89b-12d3-a456-426614174000",
      "title": "Latte Art Workshop",
      "description": "Learn coffee art...",
      "category": "Food & Drink",
      "capacity": 15,
      "availableSeats": 3,
      "priceAmount": 18.00,
      "currency": "USD",
      "startAt": "2024-09-09T14:00:00Z",
      "endAt": "2024-09-09T15:30:00Z",
      "location": "Campus Café",
      "hasStudentDiscount": true,
      "studentDiscountPercentage": 33.33,
      "businessName": "Campus Café",
      "imageUrls": ["https://..."]
    }
  ]
}
```

### Create Booking
```json
{
  "success": true,
  "data": "456e7890-e89b-12d3-a456-426614174001"
}
```

## 🎯 Key Features Working

### ✅ Implemented
- [x] Real-time experience discovery
- [x] Type-safe API calls
- [x] Authentication with JWT
- [x] Booking creation with idempotency
- [x] Payment intent generation
- [x] Error handling with fallbacks
- [x] Loading states
- [x] Data formatting utilities

### 🔄 Integration Points
- [x] Experience listing from backend
- [x] Booking creation flow
- [x] User authentication
- [x] Payment processing setup
- [x] Error handling
- [x] Loading states

### 🚧 TODO for Production
- [ ] Real OAuth/OIDC integration
- [ ] Stripe Elements integration
- [ ] Push notifications
- [ ] Offline support
- [ ] Error boundary components
- [ ] Analytics integration

## 🐛 Troubleshooting

### Common Issues

1. **CORS Errors**
   - Ensure frontend URL is in backend CORS_ORIGINS
   - Check backend is running on correct port

2. **Authentication Errors**
   - Verify JWT configuration matches
   - Check token expiration
   - Ensure user has correct role claims

3. **API Connection Issues**
   - Verify backend is running: `curl http://localhost:8080/health/ready`
   - Check network connectivity
   - Verify API URL in frontend config

### Debug Tips
- Enable debug mode: `NEXT_PUBLIC_DEBUG_MODE=true`
- Check browser network tab for API calls
- View backend logs for request processing
- Use Swagger UI: http://localhost:8080/swagger

## 📈 Performance Considerations

- **API Caching**: React hooks cache responses automatically
- **Optimistic Updates**: UI updates immediately, syncs with backend
- **Error Boundaries**: Graceful degradation with mock data
- **Lazy Loading**: Components load data as needed
- **Debounced Search**: Search requests are debounced for performance

## 🔒 Security Features

- **JWT Authentication**: Secure token-based auth
- **HTTPS Only**: Production requires HTTPS
- **Input Validation**: Both frontend and backend validation
- **CORS Protection**: Restricted origins
- **Rate Limiting**: Backend rate limits API calls
- **Idempotency**: Booking creation is idempotent

---

The frontend and backend are now fully integrated and ready for development! 🎉
