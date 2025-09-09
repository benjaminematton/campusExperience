import { useApi, useMutation } from './useApi';
import { apiClient } from '../lib/api-client';
import { 
  Experience, 
  ApiListResponse, 
  ApiSingleResponse, 
  ListExperiencesParams,
  CreateExperienceRequest 
} from '../types/api';

export function useExperiences(params: ListExperiencesParams = {}) {
  const queryString = new URLSearchParams();
  
  if (params.institutionId) queryString.set('institutionId', params.institutionId);
  if (params.q) queryString.set('q', params.q);
  if (params.date) queryString.set('date', params.date);
  if (params.category) queryString.set('category', params.category);
  if (params.skip !== undefined) queryString.set('skip', params.skip.toString());
  if (params.take !== undefined) queryString.set('take', params.take.toString());

  const query = queryString.toString();
  const endpoint = `/api/v1/experiences${query ? `?${query}` : ''}`;

  return useApi(
    () => apiClient.get<ApiListResponse<Experience>>(endpoint),
    [endpoint]
  );
}

export function useExperience(id: string, enabled: boolean = true) {
  return useApi(
    () => apiClient.get<ApiSingleResponse<Experience>>(`/api/v1/experiences/${id}`),
    [id],
    enabled && !!id
  );
}

export function useCreateExperience() {
  return useMutation<ApiSingleResponse<string>, CreateExperienceRequest>(
    (data) => apiClient.post('/api/v1/experiences', data)
  );
}

export function useUpdateExperience(id: string) {
  return useMutation<ApiSingleResponse<object>, CreateExperienceRequest>(
    (data) => apiClient.put(`/api/v1/experiences/${id}`, data)
  );
}
