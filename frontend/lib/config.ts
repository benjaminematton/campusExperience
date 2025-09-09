// Configuration for Campus Experiences Frontend

export const config = {
  // API Configuration
  api: {
    baseUrl: process.env.NEXT_PUBLIC_API_URL || 'http://localhost:8080',
    version: process.env.NEXT_PUBLIC_API_VERSION || 'v1',
    timeout: 30000, // 30 seconds
  },

  // Authentication
  auth: {
    issuer: process.env.NEXT_PUBLIC_AUTH_ISSUER || 'https://dev.issuer.example',
    audience: process.env.NEXT_PUBLIC_AUTH_AUDIENCE || 'campusexperiences',
    enableMockAuth: process.env.NEXT_PUBLIC_ENABLE_MOCK_AUTH === 'true',
  },

  // Stripe
  stripe: {
    publishableKey: process.env.NEXT_PUBLIC_STRIPE_PUBLISHABLE_KEY || '',
  },

  // Feature flags
  features: {
    enableAnalytics: process.env.NEXT_PUBLIC_ENABLE_ANALYTICS === 'true',
    debugMode: process.env.NEXT_PUBLIC_DEBUG_MODE === 'true',
  },

  // App settings
  app: {
    name: 'Campus Experiences',
    version: '1.0.0',
    maxBookingQuantity: 10,
    seatHoldDuration: 10 * 60 * 1000, // 10 minutes in milliseconds
  },
} as const;

export default config;
