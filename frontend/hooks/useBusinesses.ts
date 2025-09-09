import { useMutation } from './useApi';
import { apiClient } from '../lib/api-client';
import { 
  CreateBusinessRequest,
  ApiSingleResponse
} from '../types/api';

export function useCreateBusiness() {
  return useMutation<ApiSingleResponse<string>, CreateBusinessRequest>(
    (data) => apiClient.post('/api/v1/businesses', data)
  );
}

export function useApproveBusiness() {
  return useMutation<ApiSingleResponse<object>, string>(
    (businessId) => apiClient.post(`/api/v1/businesses/${businessId}/approve`)
  );
}
