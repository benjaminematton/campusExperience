import { useApi, useMutation } from './useApi';
import { apiClient } from '../lib/api-client';
import { 
  Booking, 
  ApiListResponse, 
  ApiSingleResponse, 
  CreateBookingRequest,
  CreatePaymentIntentRequest,
  CreatePaymentIntentResponse 
} from '../types/api';

export function useBooking(id: string, enabled: boolean = true) {
  return useApi(
    () => apiClient.get<ApiSingleResponse<Booking>>(`/api/v1/bookings/${id}`),
    [id],
    enabled && !!id
  );
}

export function useMyBookings(skip: number = 0, take: number = 20) {
  return useApi(
    () => apiClient.get<ApiListResponse<Booking>>(`/api/v1/bookings/me?skip=${skip}&take=${take}`),
    [skip, take]
  );
}

export function useCreateBooking() {
  return useMutation<ApiSingleResponse<string>, CreateBookingRequest & { idempotencyKey: string }>(
    ({ idempotencyKey, ...data }) => 
      apiClient.postIdempotent('/api/v1/bookings', data, idempotencyKey)
  );
}

export function useCreatePaymentIntent() {
  return useMutation<ApiSingleResponse<CreatePaymentIntentResponse>, CreatePaymentIntentRequest>(
    (data) => apiClient.post('/api/v1/payments/intent', data)
  );
}

// Utility function to generate idempotency key
export function generateIdempotencyKey(prefix: string = 'booking'): string {
  return `${prefix}-${Date.now()}-${Math.random().toString(36).substring(2)}`;
}
