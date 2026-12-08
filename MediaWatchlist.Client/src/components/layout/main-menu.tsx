import { NavLink } from 'react-router';
import { ListVideo, Search } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { useAuth } from '@/components/auth-provider';

const navItems = [
    { to: '/', label: 'Watchlist', icon: ListVideo },
    { to: '/search', label: 'Search', icon: Search },
];

export function MainMenu() {
    const { user } = useAuth();

    if (!user) {
        return null;
    }

    return (
        <nav aria-label="Main" className="flex items-center gap-1">
            {navItems.map(({ to, label, icon: Icon }) => (
                <Button
                    key={to}
                    variant="ghost"
                    asChild
                    className="aria-[current=page]:bg-secondary aria-[current=page]:text-secondary-foreground"
                >
                    <NavLink to={to} end>
                        <Icon aria-hidden="true" className="sm:hidden" />
                        <span className="sr-only sm:not-sr-only">{label}</span>
                    </NavLink>
                </Button>
            ))}
        </nav>
    );
}
