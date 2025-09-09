import { Home, Calendar, Heart, User } from 'lucide-react';

interface NavigationProps {
  activeTab: string;
  onTabChange: (tab: string) => void;
}

export function Navigation({ activeTab, onTabChange }: NavigationProps) {
  const tabs = [
    { id: 'home', icon: Home, label: 'Home' },
    { id: 'bookings', icon: Calendar, label: 'Bookings' },
    { id: 'favorites', icon: Heart, label: 'Favorites' },
    { id: 'profile', icon: User, label: 'Profile' },
  ];

  return (
    <div className="fixed bottom-6 left-1/2 transform -translate-x-1/2 z-50">
      <div className="glass squircle px-2 py-3 bento-shadow">
        <div className="flex items-center gap-2">
          {tabs.map((tab) => {
            const Icon = tab.icon;
            const isActive = activeTab === tab.id;
            
            return (
              <button
                key={tab.id}
                onClick={() => onTabChange(tab.id)}
                className={`
                  relative flex flex-col items-center justify-center 
                  min-w-[48px] min-h-[48px] px-3 py-2 
                  rounded-2xl transition-all duration-200 ease-out
                  ${isActive 
                    ? 'bg-accent text-accent-foreground shadow-lg scale-105' 
                    : 'text-muted-foreground hover:text-text hover:bg-muted'
                  }
                `}
              >
                <Icon size={20} strokeWidth={2} />
                <span className="text-xs mt-1 font-medium">{tab.label}</span>
                {isActive && (
                  <div className="absolute -top-1 -right-1 w-2 h-2 bg-accent-end rounded-full" />
                )}
              </button>
            );
          })}
        </div>
      </div>
    </div>
  );
}