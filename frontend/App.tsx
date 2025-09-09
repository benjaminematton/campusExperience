import { useState, useEffect } from 'react';
import { Navigation } from './components/navigation';
import { Onboarding } from './components/onboarding';
import { DiscoverScreen } from './components/discover-screen';
import { ExperienceDetails } from './components/experience-details';
import { BookingFlow } from './components/booking-flow';
import { Button } from './components/ui/button';
import { Sun, Moon, Calendar, Heart, User, Settings, CreditCard, QrCode } from 'lucide-react';
import { Badge } from './components/ui/badge';
import { ImageWithFallback } from './components/figma/ImageWithFallback';
import { Avatar } from './components/ui/avatar';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import { useMyBookings } from './hooks/useBookings';
import { Booking as ApiBooking } from './types/api';

type Screen = 'onboarding' | 'home' | 'bookings' | 'favorites' | 'profile' | 'experience-details';

interface Booking {
  id: string;
  title: string;
  business: string;
  date: string;
  time: string;
  status: 'upcoming' | 'completed';
  qrCode?: string;
}

function AppContent() {
  const { user, isAuthenticated, loading: authLoading } = useAuth();
  const [currentScreen, setCurrentScreen] = useState<Screen>('onboarding');
  const [activeTab, setActiveTab] = useState('home');
  const [selectedExperience, setSelectedExperience] = useState<string | null>(null);
  const [showBookingFlow, setShowBookingFlow] = useState(false);
  const [selectedTime, setSelectedTime] = useState('');
  const [campus, setCampus] = useState('');
  const [isDarkMode, setIsDarkMode] = useState(false);
  
  // Fetch real bookings data
  const { data: bookingsResponse, loading: bookingsLoading, refetch: refetchBookings } = useMyBookings();

  // Convert API bookings to local format
  const bookings: Booking[] = bookingsResponse?.data?.map((apiBooking: ApiBooking) => ({
    id: apiBooking.id,
    title: apiBooking.experienceTitle,
    business: 'Experience Host', // We'd need to include business name in the API response
    date: new Date(apiBooking.experienceStartAt).toLocaleDateString('en-US', {
      weekday: 'long',
      month: 'short',
      day: 'numeric'
    }),
    time: new Date(apiBooking.experienceStartAt).toLocaleTimeString('en-US', {
      hour: 'numeric',
      minute: '2-digit'
    }),
    status: apiBooking.status === 'Confirmed' ? 'upcoming' : 'completed',
    qrCode: apiBooking.qrCodeUrl,
  })) || [];

  // Initialize dark mode based on system preference
  useEffect(() => {
    const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
    setIsDarkMode(prefersDark);
    if (prefersDark) {
      document.documentElement.classList.add('dark');
    }
  }, []);

  // Handle authentication state
  useEffect(() => {
    if (isAuthenticated && currentScreen === 'onboarding') {
      setCurrentScreen('home');
    } else if (!isAuthenticated && !authLoading && currentScreen !== 'onboarding') {
      setCurrentScreen('onboarding');
    }
  }, [isAuthenticated, authLoading, currentScreen]);

  const toggleDarkMode = () => {
    setIsDarkMode(!isDarkMode);
    document.documentElement.classList.toggle('dark');
  };

  const handleOnboardingComplete = (selectedCampus: string) => {
    setCampus(selectedCampus);
    setCurrentScreen('home');
  };

  const handleTabChange = (tab: string) => {
    setActiveTab(tab);
    setCurrentScreen(tab as Screen);
    setSelectedExperience(null);
  };

  const handleExperienceClick = (id: string) => {
    setSelectedExperience(id);
    setCurrentScreen('experience-details');
  };

  const handleBookClick = (experienceId: string) => {
    setSelectedTime('2:00 PM'); // This would come from the experience details
    setShowBookingFlow(true);
  };

  const handleBookingSuccess = (bookingId: string) => {
    // Refetch bookings to get the latest data
    refetchBookings();
    setShowBookingFlow(false);
    setCurrentScreen('bookings');
    setActiveTab('bookings');
  };

  const BookingsScreen = () => {
    const upcomingBookings = bookings.filter(b => b.status === 'upcoming');
    const pastBookings = bookings.filter(b => b.status === 'completed');
    const [selectedTab, setSelectedTab] = useState<'upcoming' | 'past'>('upcoming');

    const currentBookings = selectedTab === 'upcoming' ? upcomingBookings : pastBookings;

    return (
      <div className="pb-24 pt-6">
        <div className="px-6 mb-6">
          <h1 className="text-2xl font-bold mb-2">My Bookings</h1>
          <p className="text-muted-foreground">Your upcoming and past experiences</p>
        </div>

        {/* Tab Switcher */}
        <div className="px-6 mb-6">
          <div className="bg-muted/50 p-1 rounded-2xl flex">
            <button
              onClick={() => setSelectedTab('upcoming')}
              className={`flex-1 py-2 px-4 rounded-xl transition-all duration-200 ${
                selectedTab === 'upcoming'
                  ? 'bg-background shadow-sm font-medium'
                  : 'text-muted-foreground'
              }`}
            >
              Upcoming ({upcomingBookings.length})
            </button>
            <button
              onClick={() => setSelectedTab('past')}
              className={`flex-1 py-2 px-4 rounded-xl transition-all duration-200 ${
                selectedTab === 'past'
                  ? 'bg-background shadow-sm font-medium'
                  : 'text-muted-foreground'
              }`}
            >
              Past ({pastBookings.length})
            </button>
          </div>
        </div>

        {/* Bookings List */}
        <div className="px-6">
          {currentBookings.length === 0 ? (
            <div className="text-center py-12">
              <Calendar size={48} className="mx-auto mb-4 text-muted-foreground" />
              <h3 className="font-semibold mb-2">
                {selectedTab === 'upcoming' ? 'No upcoming bookings' : 'No past bookings'}
              </h3>
              <p className="text-muted-foreground mb-6">
                {selectedTab === 'upcoming'
                  ? 'Book your first experience to get started'
                  : 'Your completed experiences will appear here'
                }
              </p>
              {selectedTab === 'upcoming' && (
                <Button
                  onClick={() => handleTabChange('home')}
                  className="gradient-mesh text-white squircle"
                >
                  Discover Experiences
                </Button>
              )}
            </div>
          ) : (
            <div className="space-y-4">
              {currentBookings.map((booking) => (
                <div key={booking.id} className="bg-card squircle p-4 bento-shadow">
                  <div className="flex items-start justify-between mb-3">
                    <div className="flex-1">
                      <h3 className="font-semibold mb-1">{booking.title}</h3>
                      <p className="text-sm text-muted-foreground mb-2">
                        Hosted by {booking.business}
                      </p>
                      <div className="flex items-center gap-4 text-sm text-muted-foreground">
                        <span>{booking.date}</span>
                        <span>{booking.time}</span>
                      </div>
                    </div>
                    {booking.status === 'upcoming' && (
                      <QrCode size={24} className="text-accent" />
                    )}
                  </div>
                  
                  {booking.status === 'upcoming' ? (
                    <div className="flex gap-2">
                      <Button variant="outline" size="sm" className="flex-1 squircle">
                        View QR Code
                      </Button>
                      <Button variant="outline" size="sm" className="flex-1 squircle">
                        Add to Calendar
                      </Button>
                    </div>
                  ) : (
                    <div className="flex gap-2">
                      <Button variant="outline" size="sm" className="flex-1 squircle">
                        Leave Review
                      </Button>
                      <Button variant="outline" size="sm" className="flex-1 squircle">
                        Book Again
                      </Button>
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    );
  };

  const FavoritesScreen = () => {
    return (
      <div className="pb-24 pt-6">
        <div className="px-6 mb-6">
          <h1 className="text-2xl font-bold mb-2">Favorites</h1>
          <p className="text-muted-foreground">Your saved experiences</p>
        </div>

        <div className="px-6">
          <div className="text-center py-12">
            <Heart size={48} className="mx-auto mb-4 text-muted-foreground" />
            <h3 className="font-semibold mb-2">No favorites yet</h3>
            <p className="text-muted-foreground mb-6">
              Heart experiences you love to save them here
            </p>
            <Button
              onClick={() => handleTabChange('home')}
              className="gradient-mesh text-white squircle"
            >
              Discover Experiences
            </Button>
          </div>
        </div>
      </div>
    );
  };

  const ProfileScreen = () => {
    const { user, logout } = useAuth();
    
    const handleLogout = () => {
      logout();
      setCurrentScreen('onboarding');
      setActiveTab('home');
    };

    return (
      <div className="pb-24 pt-6">
        <div className="px-6 mb-8">
          <div className="flex items-center gap-4 mb-6">
            <Avatar className="w-16 h-16">
              <div className="w-full h-full bg-gradient-to-br from-accent to-accent-end flex items-center justify-center text-white font-bold text-xl">
                {user?.firstName?.[0] || user?.email?.[0]?.toUpperCase() || 'U'}
              </div>
            </Avatar>
            <div className="flex-1">
              <h2 className="text-xl font-bold">
                {user?.firstName && user?.lastName 
                  ? `${user.firstName} ${user.lastName}` 
                  : user?.email || 'User'}
              </h2>
              <p className="text-muted-foreground">{user?.role || 'Student'}</p>
              <Badge variant="secondary" className="mt-1">
                {campus.split(' - ')[0] || 'University Student'}
              </Badge>
            </div>
            <Button variant="ghost" size="sm" onClick={toggleDarkMode} className="squircle">
              {isDarkMode ? <Sun size={20} /> : <Moon size={20} />}
            </Button>
          </div>
        </div>

        <div className="px-6 space-y-4">
          {/* Settings Items */}
          <div className="bg-card squircle p-4 space-y-3">
            <h3 className="font-semibold mb-3">Account Settings</h3>
            
            <button className="w-full flex items-center justify-between p-3 rounded-xl hover:bg-muted/50 transition-colors">
              <div className="flex items-center gap-3">
                <CreditCard size={20} className="text-muted-foreground" />
                <span>Payment Methods</span>
              </div>
              <span className="text-muted-foreground">→</span>
            </button>

            <button className="w-full flex items-center justify-between p-3 rounded-xl hover:bg-muted/50 transition-colors">
              <div className="flex items-center gap-3">
                <Settings size={20} className="text-muted-foreground" />
                <span>Notifications</span>
              </div>
              <span className="text-muted-foreground">→</span>
            </button>

            <button className="w-full flex items-center justify-between p-3 rounded-xl hover:bg-muted/50 transition-colors">
              <div className="flex items-center gap-3">
                <User size={20} className="text-muted-foreground" />
                <span>Edit Profile</span>
              </div>
              <span className="text-muted-foreground">→</span>
            </button>
          </div>

          {/* Campus */}
          <div className="bg-card squircle p-4">
            <h3 className="font-semibold mb-3">Campus</h3>
            <div className="flex items-center justify-between">
              <div>
                <p className="font-medium">{campus}</p>
                <p className="text-sm text-muted-foreground">Current campus</p>
              </div>
              <Button variant="outline" size="sm" className="squircle">
                Change
              </Button>
            </div>
          </div>

          {/* Sign Out */}
          <div className="pt-4">
            <Button 
              variant="outline" 
              onClick={handleLogout}
              className="w-full squircle text-destructive border-destructive/20"
            >
              Sign Out
            </Button>
          </div>
        </div>
      </div>
    );
  };

  const renderScreen = () => {
    switch (currentScreen) {
      case 'onboarding':
        return <Onboarding onComplete={handleOnboardingComplete} />;
      case 'home':
        return <DiscoverScreen onExperienceClick={handleExperienceClick} />;
      case 'bookings':
        return <BookingsScreen />;
      case 'favorites':
        return <FavoritesScreen />;
      case 'profile':
        return <ProfileScreen />;
      case 'experience-details':
        return selectedExperience ? (
          <ExperienceDetails
            experienceId={selectedExperience}
            onBack={() => setCurrentScreen('home')}
            onBook={handleBookClick}
          />
        ) : null;
      default:
        return <DiscoverScreen onExperienceClick={handleExperienceClick} />;
    }
  };

  // Show loading screen during auth initialization
  if (authLoading) {
    return (
      <div className="mobile-container bg-bg text-text min-h-screen flex items-center justify-center">
        <div className="text-center">
          <div className="w-12 h-12 border-4 border-accent border-t-transparent rounded-full animate-spin mx-auto mb-4" />
          <p className="text-muted-foreground">Loading...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="mobile-container bg-bg text-text min-h-screen relative">
      {renderScreen()}
      
      {currentScreen !== 'onboarding' && currentScreen !== 'experience-details' && (
        <Navigation activeTab={activeTab} onTabChange={handleTabChange} />
      )}

      {showBookingFlow && selectedExperience && (
        <BookingFlow
          experienceId={selectedExperience}
          selectedTime={selectedTime}
          onClose={() => setShowBookingFlow(false)}
          onSuccess={handleBookingSuccess}
        />
      )}
    </div>
  );
}

// Main App component with AuthProvider
export default function App() {
  return (
    <AuthProvider>
      <AppContent />
    </AuthProvider>
  );
}