// TypeScript interfaces matching the backend DTOs

// Institution types
export interface Institution {
  id: string;
  name: string;
  description: string;
  city: string;
  state: string;
  country: string;
  website?: string;
  logoUrl?: string;
}

// Business types
export interface Business {
  id: string;
  name: string;
  description: string;
  contactEmail: string;
  contactPhone: string;
  website?: string;
  logoUrl?: string;
  status: 'Pending' | 'Approved' | 'Rejected';
  stripeAccountId?: string;
  institutionId: string;
}

export interface CreateBusinessRequest {
  name: string;
  description: string;
  contactEmail: string;
  contactPhone: string;
  institutionId: string;
  website?: string;
  logoUrl?: string;
}

// Experience types
export interface Experience {
  id: string;
  title: string;
  description: string;
  category: string;
  capacity: number;
  availableSeats: number;
  priceAmount: number;
  currency: string;
  startAt: string; // ISO string
  endAt: string; // ISO string
  location: string;
  hasStudentDiscount: boolean;
  studentDiscountPercentage: number;
  businessName: string;
  imageUrls: string[];
}

export interface CreateExperienceRequest {
  title: string;
  description: string;
  category: string;
  capacity: number;
  priceAmount: number;
  currency: string;
  startAt: string; // ISO string
  endAt: string; // ISO string
  location: string;
  hasStudentDiscount?: boolean;
  studentDiscountPercentage?: number;
  instructions?: string;
}

export interface ListExperiencesParams {
  institutionId?: string;
  q?: string;
  date?: string;
  category?: string;
  skip?: number;
  take?: number;
}

// Booking types
export interface Booking {
  id: string;
  experienceId: string;
  experienceTitle: string;
  experienceStartAt: string; // ISO string
  experienceEndAt: string; // ISO string
  experienceLocation: string;
  quantity: number;
  totalCents: number;
  discountCents: number;
  currency: string;
  status: 'Pending' | 'Confirmed' | 'Cancelled';
  paymentIntentId?: string;
  qrCodeUrl?: string;
  confirmedAt?: string; // ISO string
  cancelledAt?: string; // ISO string
  cancellationReason?: string;
  isCheckedIn: boolean;
  checkedInAt?: string; // ISO string
  createdAt: string; // ISO string
}

export interface CreateBookingRequest {
  experienceId: string;
  quantity: number;
}

// Payment types
export interface CreatePaymentIntentRequest {
  bookingId: string;
}

export interface CreatePaymentIntentResponse {
  clientSecret: string;
}

// Review types
export interface Review {
  id: string;
  experienceId: string;
  studentId: string;
  bookingId: string;
  rating: number;
  comment: string;
  isAnonymous: boolean;
  isApproved: boolean;
  approvedAt?: string; // ISO string
  createdAt: string; // ISO string
}

export interface CreateReviewRequest {
  experienceId: string;
  bookingId: string;
  rating: number;
  comment: string;
  isAnonymous?: boolean;
}

// User/Student types (for frontend state management)
export interface User {
  id: string;
  email: string;
  firstName?: string;
  lastName?: string;
  role: 'Student' | 'Business' | 'Admin';
  institutionId?: string;
  businessId?: string;
}

export interface StudentProfile {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  studentId: string;
  graduationYear: number;
  major?: string;
  institutionId: string;
}

// Authentication types
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: User;
  expiresAt: string; // ISO string
}

export interface JwtPayload {
  sub: string; // User ID
  email: string;
  role: string;
  business_id?: string;
  institution_id?: string;
  exp: number;
  iat: number;
}

// API Response wrapper
export interface ApiListResponse<T> {
  success: boolean;
  data: T[];
  error?: string;
}

export interface ApiSingleResponse<T> {
  success: boolean;
  data: T;
  error?: string;
}

// Error types
export interface ValidationError {
  field: string;
  message: string;
}

export interface ApiErrorResponse {
  success: false;
  error: string;
  validationErrors?: Record<string, string[]>;
}
