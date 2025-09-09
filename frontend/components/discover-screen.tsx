import { Search, MapPin, Filter, Clock } from 'lucide-react';
import { Input } from './ui/input';
import { Badge } from './ui/badge';
import { Button } from './ui/button';
import { ExperienceCard } from './experience-card';
import { useState, useEffect } from 'react';
import { useExperiences } from '../hooks/useExperiences';
import { useAuth } from '../contexts/AuthContext';
import { Experience } from '../types/api';
import { formatExperience } from '../lib/formatters';

const mockExperiences = [
  {
    id: '1',
    title: 'Latte Art Workshop',
    business: 'Campus Café',
    image: 'https://images.unsplash.com/photo-1751199199992-b32cefa81c72?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxjb2xsZWdlJTIwc3R1ZGVudHMlMjBjb2ZmZWUlMjBzaG9wfGVufDF8fHx8MTc1NzQ0NjY1MXww&ixlib=rb-4.1.0&q=80&w=1080',
    rating: 4.8,
    price: 12,
    category: 'Food & Drink',
    capacity: 15,
    booked: 12,
    time: '2:00 PM',
    location: 'Campus Café',
    isVerified: true,
    isStudentDeal: true,
  },
  {
    id: '2',
    title: 'Trivia Night',
    business: 'The Blind Pig',
    image: 'https://images.unsplash.com/photo-1641199793748-34d6d5712789?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHx0cml2aWElMjBuaWdodCUyMGJhciUyMHN0dWRlbnRzfGVufDF8fHx8MTc1NzQ0Mjg2NXww&ixlib=rb-4.1.0&q=80&w=1080',
    rating: 4.6,
    price: 8,
    category: 'Nightlife',
    capacity: 40,
    booked: 23,
    time: '7:00 PM',
    location: 'The Blind Pig',
    isVerified: true,
    isStudentDeal: false,
  },
  {
    id: '3',
    title: 'Yoga on the Diag',
    business: 'MindBody Studio',
    image: 'https://images.unsplash.com/photo-1609950868278-e3b94e11ffd5?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHx5b2dhJTIwY2xhc3MlMjBvdXRkb29yJTIwc3R1ZGVudHN8ZW58MXx8fHwxNzU3NDQ2NjU3fDA&ixlib=rb-4.1.0&q=80&w=1080',
    rating: 4.9,
    price: 15,
    category: 'Fitness',
    capacity: 25,
    booked: 18,
    time: '6:00 AM',
    location: 'The Diag',
    isVerified: true,
    isStudentDeal: true,
  },
  {
    id: '4',
    title: 'Bouldering Class',
    business: 'The Crag',
    image: 'https://images.unsplash.com/photo-1608027179000-3a1d254a0f46?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxyb2NrJTIwY2xpbWJpbmclMjBneW0lMjBzdHVkZW50c3xlbnwxfHx8fDE3NTc0NDY2NTl8MA&ixlib=rb-4.1.0&q=80&w=1080',
    rating: 4.7,
    price: 25,
    category: 'Fitness',
    capacity: 12,
    booked: 9,
    time: '4:00 PM',
    location: 'The Crag',
    isVerified: true,
    isStudentDeal: false,
  },
];

const timeChips = ['Now', 'Tonight', 'This Weekend'];
const categories = ['Food & Drink', 'Fitness', 'Arts', 'Nightlife', 'Outdoors', 'Workshops'];

interface DiscoverScreenProps {
  onExperienceClick: (id: string) => void;
}

export function DiscoverScreen({ onExperienceClick }: DiscoverScreenProps) {
  const { user } = useAuth();
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedTime, setSelectedTime] = useState('');
  const [selectedCategory, setSelectedCategory] = useState('');
  const [favorites, setFavorites] = useState<string[]>([]);

  // Fetch experiences from API
  const { data: experiencesResponse, loading, error, refetch } = useExperiences({
    institutionId: user?.institutionId,
    q: searchQuery || undefined,
    category: selectedCategory || undefined,
    take: 50,
  });

  const handleFavorite = (id: string) => {
    setFavorites(prev => 
      prev.includes(id) 
        ? prev.filter(fav => fav !== id)
        : [...prev, id]
    );
  };

  // Convert API experiences to component format
  const experiences = experiencesResponse?.data?.map(formatExperience) || [];

  // Fallback to mock data if no API data or error
  const displayExperiences = experiences.length > 0 ? experiences : mockExperiences;

  const filteredExperiences = displayExperiences.filter(exp => {
    const matchesSearch = exp.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
                         exp.business.toLowerCase().includes(searchQuery.toLowerCase());
    const matchesCategory = !selectedCategory || exp.category === selectedCategory;
    return matchesSearch && matchesCategory;
  });

  // Refetch when search params change
  useEffect(() => {
    if (user?.institutionId) {
      refetch();
    }
  }, [searchQuery, selectedCategory, user?.institutionId]);

  return (
    <div className="pb-24 pt-6">
      {/* Header */}
      <div className="px-6 mb-6">
        <div className="flex items-center justify-between mb-4">
          <div>
            <h1 className="text-2xl font-bold">Discover</h1>
            <p className="text-muted-foreground">Find experiences near campus</p>
          </div>
          <div className="flex items-center gap-2">
            <Button variant="ghost" size="sm" className="squircle">
              <MapPin size={16} />
            </Button>
            <Button variant="ghost" size="sm" className="squircle">
              <Filter size={16} />
            </Button>
          </div>
        </div>

        {/* Search */}
        <div className="relative mb-4">
          <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-muted-foreground" size={16} />
          <Input
            placeholder="Find something tonight..."
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
            className="pl-10 squircle bg-muted/50 border-0"
          />
        </div>

        {/* Time Chips */}
        <div className="flex gap-2 mb-4">
          {timeChips.map((time) => (
            <Badge
              key={time}
              variant={selectedTime === time ? "default" : "secondary"}
              className={`
                cursor-pointer px-4 py-2 squircle transition-all duration-200
                ${selectedTime === time ? 'gradient-mesh text-white' : 'bg-muted/50 hover:bg-muted'}
              `}
              onClick={() => setSelectedTime(selectedTime === time ? '' : time)}
            >
              <Clock size={12} className="mr-1" />
              {time}
            </Badge>
          ))}
        </div>
      </div>

      {/* Trending Section */}
      <div className="mb-8">
        <div className="px-6 mb-4">
          <h2 className="text-lg font-semibold">Trending Today</h2>
          <p className="text-sm text-muted-foreground">Popular with students right now</p>
        </div>
        <div className="px-6">
          <div className="grid grid-cols-2 gap-4">
            {filteredExperiences.slice(0, 2).map((experience) => (
              <ExperienceCard
                key={experience.id}
                {...experience}
                isFavorited={favorites.includes(experience.id)}
                onFavorite={handleFavorite}
                onClick={onExperienceClick}
                size="medium"
              />
            ))}
          </div>
        </div>
      </div>

      {/* Categories */}
      <div className="mb-8">
        <div className="px-6 mb-4">
          <h2 className="text-lg font-semibold">Browse Categories</h2>
        </div>
        <div className="px-6">
          <div className="flex gap-2 overflow-x-auto pb-2">
            {categories.map((category) => (
              <Badge
                key={category}
                variant={selectedCategory === category ? "default" : "outline"}
                className={`
                  cursor-pointer px-4 py-2 squircle whitespace-nowrap transition-all duration-200
                  ${selectedCategory === category 
                    ? 'gradient-mesh text-white border-0' 
                    : 'hover:bg-muted border-border'
                  }
                `}
                onClick={() => setSelectedCategory(selectedCategory === category ? '' : category)}
              >
                {category}
              </Badge>
            ))}
          </div>
        </div>
      </div>

      {/* Student Deals */}
      <div className="mb-8">
        <div className="px-6 mb-4">
          <div className="flex items-center gap-2">
            <h2 className="text-lg font-semibold">Student Deals</h2>
            <Badge variant="secondary" className="bg-accent-end text-accent-foreground">
              Special Pricing
            </Badge>
          </div>
          <p className="text-sm text-muted-foreground">Exclusive discounts for students</p>
        </div>
        <div className="px-6">
          <div className="grid grid-cols-1 gap-4">
            {filteredExperiences
              .filter(exp => exp.isStudentDeal)
              .map((experience) => (
                <ExperienceCard
                  key={experience.id}
                  {...experience}
                  isFavorited={favorites.includes(experience.id)}
                  onFavorite={handleFavorite}
                  onClick={onExperienceClick}
                  size="small"
                />
              ))}
          </div>
        </div>
      </div>

      {/* All Experiences */}
      <div>
        <div className="px-6 mb-4">
          <h2 className="text-lg font-semibold">All Experiences</h2>
          <p className="text-sm text-muted-foreground">
            {loading ? 'Loading...' : `${filteredExperiences.length} experiences available`}
          </p>
          {error && (
            <p className="text-sm text-destructive mt-1">
              Failed to load experiences. Using cached data.
            </p>
          )}
        </div>
        <div className="px-6">
          {loading ? (
            <div className="grid grid-cols-1 gap-4">
              {Array.from({ length: 3 }).map((_, i) => (
                <div key={i} className="bg-card squircle h-56 animate-pulse" />
              ))}
            </div>
          ) : (
            <div className="grid grid-cols-1 gap-4">
              {filteredExperiences.map((experience) => (
                <ExperienceCard
                  key={experience.id}
                  {...experience}
                  isFavorited={favorites.includes(experience.id)}
                  onFavorite={handleFavorite}
                  onClick={onExperienceClick}
                  size="medium"
                />
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
}