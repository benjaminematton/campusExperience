import { useApi } from './useApi';
import { apiClient } from '../lib/api-client';
import { Institution, ApiListResponse } from '../types/api';

export function useInstitutions(skip: number = 0, take: number = 50) {
  return useApi(
    () => apiClient.get<ApiListResponse<Institution>>(`/api/v1/institutions?skip=${skip}&take=${take}`),
    [skip, take]
  );
}
