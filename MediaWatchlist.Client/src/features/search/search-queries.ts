import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/lib/api-client';
import type { MediaType } from '@/lib/media-type';

export interface SearchResult {
    providerId: string;
    mediaType: MediaType;
    title: string;
    posterUrl?: string;
    overview?: string;
    releaseDate?: string;
    watchlistItemId?: number;
}

export const searchKeys = {
    all: ['search'] as const,
    results: (query: string) => ['search', query] as const,
};

export function useSearch(query: string, enabled = true) {
    return useQuery({
        queryKey: searchKeys.results(query),
        queryFn: ({ signal }) =>
            apiClient
                .get('search', {
                    searchParams: { query },
                    signal,
                })
                .json<SearchResult[]>(),
        enabled,
    });
}
