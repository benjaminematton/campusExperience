import { useMutation } from './useApi';
import { apiClient } from '../lib/api-client';
import { 
  CreateReviewRequest,
  ApiSingleResponse
} from '../types/api';

export function useCreateReview() {
  return useMutation<ApiSingleResponse<string>, CreateReviewRequest>(
    (data) => apiClient.post('/api/v1/reviews', data)
  );
}
