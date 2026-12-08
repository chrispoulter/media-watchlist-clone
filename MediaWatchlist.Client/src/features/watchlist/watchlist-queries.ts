import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
    searchKeys,
    type SearchResult,
} from '@/features/search/search-queries';
import { apiClient } from '@/lib/api-client';
import type { MediaType } from '@/lib/media-type';

export interface WatchlistItem {
    id: number;
    providerId: string;
    mediaType: MediaType;
    title: string;
    posterUrl?: string;
    overview?: string;
    releaseDate?: string;
    addedAt: string;
}

export interface AddToWatchlistRequest {
    providerId: string;
    mediaType: MediaType;
    title: string;
    posterUrl?: string;
    overview?: string;
    releaseDate?: string;
}

const watchlistKeys = {
    all: ['watchlist'] as const,
};

export function useWatchlist() {
    return useQuery({
        queryKey: watchlistKeys.all,
        queryFn: ({ signal }) =>
            apiClient.get('watchlist', { signal }).json<WatchlistItem[]>(),
    });
}

export function useAddToWatchlist() {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: (item: AddToWatchlistRequest) =>
            apiClient.post('watchlist', { json: item }).json<WatchlistItem>(),
        onSuccess: (data, variables) => {
            queryClient.setQueryData<WatchlistItem[]>(
                watchlistKeys.all,
                (old) => (old ? [...old, data] : old)
            );

            queryClient.setQueriesData<SearchResult[]>(
                { queryKey: searchKeys.all },
                (old) =>
                    old?.map((r) =>
                        r.providerId === variables.providerId &&
                        r.mediaType === variables.mediaType
                            ? { ...r, watchlistItemId: data.id }
                            : r
                    )
            );
        },
    });
}

export function useReorderWatchlist() {
    const queryClient = useQueryClient();

    return useMutation({
        // Run reorders one at a time so the last drop is always the last write
        scope: { id: 'watchlist-reorder' },
        mutationFn: (items: WatchlistItem[]) =>
            apiClient.put('watchlist/order', {
                json: { ids: items.map((item) => item.id) },
            }),
        onMutate: (items) => {
            queryClient.setQueryData<WatchlistItem[]>(watchlistKeys.all, items);
        },
        onError: () =>
            queryClient.invalidateQueries({ queryKey: watchlistKeys.all }),
    });
}

export function useRemoveFromWatchlist() {
    const queryClient = useQueryClient();

    return useMutation({
        mutationFn: (id: number) => apiClient.delete(`watchlist/${id}`),
        onSuccess: (_, id) => {
            queryClient.setQueryData<WatchlistItem[]>(
                watchlistKeys.all,
                (old) => old?.filter((item) => item.id !== id)
            );

            queryClient.setQueriesData<SearchResult[]>(
                { queryKey: searchKeys.all },
                (old) =>
                    old?.map((r) =>
                        r.watchlistItemId === id
                            ? { ...r, watchlistItemId: undefined }
                            : r
                    )
            );
        },
    });
}
