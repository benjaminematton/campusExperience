import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { apiClient } from '../lib/api-client';
import { User, LoginRequest, LoginResponse, JwtPayload } from '../types/api';

interface AuthContextType {
  user: User | null;
  token: string | null;
  loading: boolean;
  login: (credentials: LoginRequest) => Promise<void>;
  logout: () => void;
  isAuthenticated: boolean;
  hasRole: (role: string) => boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function useAuth(): AuthContextType {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}

interface AuthProviderProps {
  children: ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUser] = useState<User | null>(null);
  const [token, setToken] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  // Decode JWT payload
  const decodeToken = (token: string): JwtPayload | null => {
    try {
      const payload = token.split('.')[1];
      const decoded = JSON.parse(atob(payload));
      return decoded;
    } catch (error) {
      console.error('Failed to decode token:', error);
      return null;
    }
  };

  // Check if token is expired
  const isTokenExpired = (token: string): boolean => {
    const decoded = decodeToken(token);
    if (!decoded) return true;
    
    const currentTime = Math.floor(Date.now() / 1000);
    return decoded.exp < currentTime;
  };

  // Initialize auth state from localStorage
  useEffect(() => {
    const initializeAuth = async () => {
      try {
        const storedToken = localStorage.getItem('auth_token');
        
        if (storedToken && !isTokenExpired(storedToken)) {
          const decoded = decodeToken(storedToken);
          if (decoded) {
            setToken(storedToken);
            apiClient.setToken(storedToken);
            
            // Create user object from JWT payload
            const userData: User = {
              id: decoded.sub,
              email: decoded.email,
              role: decoded.role as 'Student' | 'Business' | 'Admin',
              institutionId: decoded.institution_id,
              businessId: decoded.business_id,
            };
            
            setUser(userData);
          }
        } else {
          // Clear expired token
          localStorage.removeItem('auth_token');
          apiClient.setToken(null);
        }
      } catch (error) {
        console.error('Auth initialization error:', error);
        localStorage.removeItem('auth_token');
        apiClient.setToken(null);
      } finally {
        setLoading(false);
      }
    };

    initializeAuth();
  }, []);

  const login = async (credentials: LoginRequest): Promise<void> => {
    try {
      setLoading(true);
      
      // For development, we'll simulate a login response
      // In production, this would call your auth service
      const mockResponse: LoginResponse = {
        token: generateMockJwt(credentials.email),
        user: {
          id: '123e4567-e89b-12d3-a456-426614174000',
          email: credentials.email,
          firstName: 'John',
          lastName: 'Doe',
          role: 'Student',
          institutionId: '456e7890-e89b-12d3-a456-426614174001',
        },
        expiresAt: new Date(Date.now() + 24 * 60 * 60 * 1000).toISOString(), // 24 hours
      };

      setToken(mockResponse.token);
      setUser(mockResponse.user);
      apiClient.setToken(mockResponse.token);
      
      localStorage.setItem('auth_token', mockResponse.token);
    } catch (error) {
      console.error('Login error:', error);
      throw error;
    } finally {
      setLoading(false);
    }
  };

  const logout = () => {
    setUser(null);
    setToken(null);
    apiClient.setToken(null);
    localStorage.removeItem('auth_token');
  };

  const hasRole = (role: string): boolean => {
    return user?.role === role;
  };

  const value: AuthContextType = {
    user,
    token,
    loading,
    login,
    logout,
    isAuthenticated: !!user && !!token,
    hasRole,
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}

// Mock JWT generator for development
function generateMockJwt(email: string): string {
  const header = {
    alg: 'HS256',
    typ: 'JWT',
  };

  const payload: JwtPayload = {
    sub: '123e4567-e89b-12d3-a456-426614174000',
    email,
    role: 'Student',
    institution_id: '456e7890-e89b-12d3-a456-426614174001',
    exp: Math.floor(Date.now() / 1000) + (24 * 60 * 60), // 24 hours
    iat: Math.floor(Date.now() / 1000),
  };

  // Simple base64 encoding for development (not secure!)
  const encodedHeader = btoa(JSON.stringify(header));
  const encodedPayload = btoa(JSON.stringify(payload));
  const signature = 'mock-signature-for-development';

  return `${encodedHeader}.${encodedPayload}.${signature}`;
}
