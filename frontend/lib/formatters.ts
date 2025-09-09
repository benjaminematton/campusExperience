// Utility functions to format API data for frontend components

import { Experience as ApiExperience, Booking as ApiBooking } from '../types/api';

// Convert API Experience to component format
export function formatExperience(apiExp: ApiExperience) {
  return {
    id: apiExp.id,
    title: apiExp.title,
    business: apiExp.businessName,
    image: apiExp.imageUrls[0] || getDefaultImage(apiExp.category),
    rating: 4.8, // TODO: Add rating calculation to backend
    price: apiExp.hasStudentDiscount 
      ? apiExp.priceAmount * (1 - apiExp.studentDiscountPercentage / 100)
      : apiExp.priceAmount,
    originalPrice: apiExp.priceAmount,
    category: apiExp.category,
    capacity: apiExp.capacity,
    booked: apiExp.capacity - apiExp.availableSeats,
    time: formatTime(apiExp.startAt),
    location: apiExp.location,
    isVerified: true, // TODO: Add verification status to backend
    isStudentDeal: apiExp.hasStudentDiscount,
    startAt: apiExp.startAt,
    endAt: apiExp.endAt,
    description: apiExp.description,
    availableSeats: apiExp.availableSeats,
  };
}

// Convert API Booking to component format
export function formatBooking(apiBooking: ApiBooking) {
  return {
    id: apiBooking.id,
    title: apiBooking.experienceTitle,
    business: 'Experience Host', // TODO: Add business name to booking response
    date: formatDate(apiBooking.experienceStartAt),
    time: formatTime(apiBooking.experienceStartAt),
    status: mapBookingStatus(apiBooking.status),
    qrCode: apiBooking.qrCodeUrl,
    location: apiBooking.experienceLocation,
    quantity: apiBooking.quantity,
    totalAmount: apiBooking.totalCents / 100,
    currency: apiBooking.currency,
    isCheckedIn: apiBooking.isCheckedIn,
    confirmedAt: apiBooking.confirmedAt,
  };
}

// Format date for display
export function formatDate(isoString: string): string {
  const date = new Date(isoString);
  const today = new Date();
  const tomorrow = new Date(today);
  tomorrow.setDate(tomorrow.getDate() + 1);

  if (date.toDateString() === today.toDateString()) {
    return 'Today';
  } else if (date.toDateString() === tomorrow.toDateString()) {
    return 'Tomorrow';
  } else {
    return date.toLocaleDateString('en-US', {
      weekday: 'long',
      month: 'short',
      day: 'numeric'
    });
  }
}

// Format time for display
export function formatTime(isoString: string): string {
  return new Date(isoString).toLocaleTimeString('en-US', {
    hour: 'numeric',
    minute: '2-digit'
  });
}

// Map booking status
function mapBookingStatus(status: string): 'upcoming' | 'completed' | 'cancelled' {
  switch (status) {
    case 'Confirmed':
      return 'upcoming';
    case 'Cancelled':
      return 'cancelled';
    default:
      return 'completed';
  }
}

// Get default image based on category
function getDefaultImage(category: string): string {
  const defaultImages: Record<string, string> = {
    'Food & Drink': 'https://images.unsplash.com/photo-1751199199992-b32cefa81c72?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxjb2xsZWdlJTIwc3R1ZGVudHMlMjBjb2ZmZWUlMjBzaG9wfGVufDF8fHx8MTc1NzQ0NjY1MXww&ixlib=rb-4.1.0&q=80&w=1080',
    'Fitness': 'https://images.unsplash.com/photo-1609950868278-e3b94e11ffd5?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHx5b2dhJTIwY2xhc3MlMjBvdXRkb29yJTIwc3R1ZGVudHN8ZW58MXx8fHwxNzU3NDQ2NjU3fDA&ixlib=rb-4.1.0&q=80&w=1080',
    'Nightlife': 'https://images.unsplash.com/photo-1641199793748-34d6d5712789?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHx0cml2aWElMjBuaWdodCUyMGJhciUyMHN0dWRlbnRzfGVufDF8fHx8MTc1NzQ0Mjg2NXww&ixlib=rb-4.1.0&q=80&w=1080',
    'Arts': 'https://images.unsplash.com/photo-1751199199992-b32cefa81c72?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxjb2xsZWdlJTIwc3R1ZGVudHMlMjBjb2ZmZWUlMjBzaG9wfGVufDF8fHx8MTc1NzQ0NjY1MXww&ixlib=rb-4.1.0&q=80&w=1080',
  };
  
  return defaultImages[category] || defaultImages['Food & Drink'];
}

// Format price with currency
export function formatPrice(amount: number, currency: string = 'USD'): string {
  return new Intl.NumberFormat('en-US', {
    style: 'currency',
    currency,
    minimumFractionDigits: 0,
    maximumFractionDigits: 2,
  }).format(amount);
}

// Calculate student discount price
export function calculateStudentPrice(
  originalPrice: number, 
  hasDiscount: boolean, 
  discountPercentage: number
): number {
  if (!hasDiscount) return originalPrice;
  return originalPrice * (1 - discountPercentage / 100);
}
