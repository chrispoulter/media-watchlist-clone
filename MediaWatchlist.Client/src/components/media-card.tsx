import type { MediaType } from '@/lib/media-type';
import { Badge } from '@/components/ui/badge';

interface MediaCardProps {
    title: string;
    posterUrl?: string;
    overview?: string;
    releaseDate?: string;
    mediaType: MediaType;
    actions?: React.ReactNode;
}

export function MediaCard({
    title,
    posterUrl,
    overview,
    releaseDate,
    mediaType,
    actions,
}: MediaCardProps) {
    const year = releaseDate?.slice(0, 4);
    const fallback =
        mediaType === 'tv-show' ? '/default-tv-show.svg' : '/default-movie.svg';

    return (
        <div className="flex flex-row overflow-hidden rounded-xl border bg-card text-card-foreground shadow-sm">
            <img
                src={posterUrl || fallback}
                alt={title}
                loading="lazy"
                onError={(e) => {
                    e.currentTarget.src = fallback;
                }}
                className="h-60 w-40 shrink-0 object-cover"
            />
            <div className="flex min-w-0 flex-1 flex-col gap-3 p-4">
                <h2 className="line-clamp-1 font-semibold">{title}</h2>
                {year && <Badge variant="secondary">{year}</Badge>}
                <p className="line-clamp-3 text-sm text-muted-foreground">
                    {overview}
                </p>
                <div className="mt-auto">{actions}</div>
            </div>
        </div>
    );
}
