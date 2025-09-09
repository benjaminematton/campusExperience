import { ArrowLeft, Star, Users, MapPin, Clock, Heart, Share, Calendar } from 'lucide-react';
import { Button } from './ui/button';
import { Badge } from './ui/badge';
import { ImageWithFallback } from './figma/ImageWithFallback';
import { Avatar } from './ui/avatar';
import { useState } from 'react';

interface ExperienceDetailsProps {
  experienceId: string;
  onBack: () => void;
  onBook: (experienceId: string) => void;
}

const mockExperienceDetails = {
  '1': {
    id: '1',
    title: 'Latte Art Workshop',
    business: 'Campus Café',
    images: [
      'https://images.unsplash.com/photo-1751199199992-b32cefa81c72?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxjb2xsZWdlJTIwc3R1ZGVudHMlMjBjb2ZmZWUlMjBzaG9wfGVufDF8fHx8MTc1NzQ0NjY1MXww&ixlib=rb-4.1.0&q=80&w=1080',
    ],
    rating: 4.8,
    reviewCount: 124,
    price: 12,
    originalPrice: 18,
    category: 'Food & Drink',
    capacity: 15,
    booked: 12,
    duration: '90 minutes',
    location: '123 State St, Campus Café',
    description: 'Learn the art of creating beautiful latte designs from our expert baristas. This hands-on workshop covers basic techniques and advanced patterns. Perfect for coffee lovers and aspiring baristas!',
    includes: ['Coffee beans and milk', 'Professional equipment use', 'Take-home guide', 'Instagram-worthy photos'],
    host: {
      name: 'Campus Café',
      logo: 'https://images.unsplash.com/photo-1751199199992-b32cefa81c72?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxjb2xsZWdlJTIwc3R1ZGVudHMlMjBjb2ZmZWUlMjBzaG9wfGVufDF8fHx8MTc1NzQ0NjY1MXww&ixlib=rb-4.1.0&q=80&w=1080',
      isVerified: true,
      rating: 4.9,
      experienceCount: 23,
    },
    availableTimes: [
      { time: '2:00 PM', available: true },
      { time: '4:00 PM', available: true },
      { time: '6:00 PM', available: false },
    ],
    reviews: [
      {
        id: '1',
        name: 'Sarah Chen',
        avatar: 'https://images.unsplash.com/photo-1751199199992-b32cefa81c72?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxjb2xsZWdlJTIwc3R1ZGVudHMlMjBjb2ZmZWUlMjBzaG9wfGVufDF8fHx8MTc1NzQ0NjY1MXww&ixlib=rb-4.1.0&q=80&w=1080',
        rating: 5,
        comment: 'Amazing workshop! The instructor was super patient and I actually made a decent heart shape by the end.',
        date: '2 days ago',
      },
      {
        id: '2',
        name: 'Mike Johnson',
        avatar: 'https://images.unsplash.com/photo-1751199199992-b32cefa81c72?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxfHxjb2xsZWdlJTIwc3R1ZGVudHMlMjBjb2ZmZWUlMjBzaG9wfGVufDF8fHx8MTc1NzQ0NjY1MXww&ixlib=rb-4.1.0&q=80&w=1080',
        rating: 5,
        comment: 'Perfect for a study break! Great coffee and learned something new.',
        date: '1 week ago',
      },
    ],
    isStudentDeal: true,
    isVerified: true,
  },
};

export function ExperienceDetails({ experienceId, onBack, onBook }: ExperienceDetailsProps) {
  const [selectedTime, setSelectedTime] = useState('');
  const [isFavorited, setIsFavorited] = useState(false);
  const [currentImageIndex, setCurrentImageIndex] = useState(0);

  const experience = mockExperienceDetails[experienceId as keyof typeof mockExperienceDetails];
  
  if (!experience) {
    return (
      <div className="flex items-center justify-center h-full">
        <p>Experience not found</p>
      </div>
    );
  }

  const remainingSpots = experience.capacity - experience.booked;

  return (
    <div className="pb-24">
      {/* Header */}
      <div className="relative">
        {/* Image Carousel */}
        <div className="relative h-80 overflow-hidden">
          <ImageWithFallback
            src={experience.images[currentImageIndex]}
            alt={experience.title}
            className="w-full h-full object-cover"
          />
          <div className="absolute inset-0 bg-gradient-to-t from-black/50 via-transparent to-black/20" />
          
          {/* Top Controls */}
          <div className="absolute top-6 left-6 right-6 flex justify-between items-center">
            <Button
              variant="ghost"
              size="sm"
              onClick={onBack}
              className="glass-light text-white hover:bg-white/20 squircle"
            >
              <ArrowLeft size={20} />
            </Button>
            <div className="flex gap-2">
              <Button
                variant="ghost"
                size="sm"
                className="glass-light text-white hover:bg-white/20 squircle"
              >
                <Share size={20} />
              </Button>
              <Button
                variant="ghost"
                size="sm"
                onClick={() => setIsFavorited(!isFavorited)}
                className={`glass-light squircle ${
                  isFavorited ? 'text-red-500' : 'text-white hover:bg-white/20'
                }`}
              >
                <Heart size={20} fill={isFavorited ? 'currentColor' : 'none'} />
              </Button>
            </div>
          </div>

          {/* Student Deal Badge */}
          {experience.isStudentDeal && (
            <div className="absolute top-6 left-1/2 transform -translate-x-1/2">
              <Badge className="bg-accent-end text-accent-foreground">
                Student Discount
              </Badge>
            </div>
          )}
        </div>
      </div>

      {/* Content */}
      <div className="px-6 pt-6">
        {/* Title & Rating */}
        <div className="mb-6">
          <div className="flex items-start justify-between mb-2">
            <div className="flex-1">
              <h1 className="text-2xl font-bold mb-1">{experience.title}</h1>
              <div className="flex items-center gap-2 text-muted-foreground">
                <MapPin size={14} />
                <span className="text-sm">{experience.location}</span>
              </div>
            </div>
            <div className="text-right">
              <div className="flex items-center gap-1 mb-1">
                <Star size={16} className="fill-yellow-400 text-yellow-400" />
                <span className="font-semibold">{experience.rating}</span>
                <span className="text-sm text-muted-foreground">({experience.reviewCount})</span>
              </div>
              <Badge variant="outline" className="text-xs">
                {experience.category}
              </Badge>
            </div>
          </div>

          {/* Quick Stats */}
          <div className="flex items-center gap-4 text-sm text-muted-foreground">
            <div className="flex items-center gap-1">
              <Clock size={14} />
              <span>{experience.duration}</span>
            </div>
            <div className="flex items-center gap-1">
              <Users size={14} />
              <span>{remainingSpots} spots left</span>
            </div>
          </div>
        </div>

        {/* Host */}
        <div className="bg-muted/50 squircle p-4 mb-6">
          <div className="flex items-center gap-3">
            <Avatar className="w-12 h-12">
              <ImageWithFallback
                src={experience.host.logo}
                alt={experience.host.name}
                className="w-full h-full object-cover"
              />
            </Avatar>
            <div className="flex-1">
              <div className="flex items-center gap-2">
                <h3 className="font-semibold">{experience.host.name}</h3>
                {experience.host.isVerified && (
                  <div className="w-4 h-4 bg-accent rounded-full flex items-center justify-center">
                    <div className="w-2 h-2 bg-white rounded-full" />
                  </div>
                )}
              </div>
              <div className="flex items-center gap-4 text-sm text-muted-foreground">
                <span>⭐ {experience.host.rating} rating</span>
                <span>{experience.host.experienceCount} experiences</span>
              </div>
            </div>
          </div>
        </div>

        {/* Description */}
        <div className="mb-6">
          <h3 className="font-semibold mb-3">About this experience</h3>
          <p className="text-muted-foreground leading-relaxed mb-4">
            {experience.description}
          </p>
          
          <h4 className="font-medium mb-2">What's included:</h4>
          <ul className="space-y-1">
            {experience.includes.map((item, index) => (
              <li key={index} className="flex items-center gap-2 text-sm text-muted-foreground">
                <div className="w-1.5 h-1.5 bg-accent rounded-full" />
                {item}
              </li>
            ))}
          </ul>
        </div>

        {/* Time Selection */}
        <div className="mb-6">
          <h3 className="font-semibold mb-3">Select a time</h3>
          <div className="grid grid-cols-3 gap-2">
            {experience.availableTimes.map((timeSlot) => (
              <Button
                key={timeSlot.time}
                variant={selectedTime === timeSlot.time ? "default" : "outline"}
                disabled={!timeSlot.available}
                onClick={() => setSelectedTime(timeSlot.time)}
                className={`squircle ${
                  selectedTime === timeSlot.time ? 'gradient-mesh text-white' : ''
                } ${!timeSlot.available ? 'opacity-50' : ''}`}
              >
                <Clock size={14} className="mr-1" />
                {timeSlot.time}
              </Button>
            ))}
          </div>
        </div>

        {/* Map Preview */}
        <div className="mb-6">
          <h3 className="font-semibold mb-3">Location</h3>
          <div className="bg-muted/50 squircle h-32 flex items-center justify-center">
            <div className="text-center text-muted-foreground">
              <MapPin size={24} className="mx-auto mb-2" />
              <p className="text-sm">Map preview</p>
              <p className="text-xs">{experience.location}</p>
            </div>
          </div>
        </div>

        {/* Reviews */}
        <div className="mb-6">
          <div className="flex items-center justify-between mb-4">
            <h3 className="font-semibold">Reviews ({experience.reviewCount})</h3>
            <Button variant="ghost" size="sm">View all</Button>
          </div>
          <div className="space-y-4">
            {experience.reviews.map((review) => (
              <div key={review.id} className="flex gap-3">
                <Avatar className="w-8 h-8">
                  <ImageWithFallback
                    src={review.avatar}
                    alt={review.name}
                    className="w-full h-full object-cover"
                  />
                </Avatar>
                <div className="flex-1">
                  <div className="flex items-center gap-2 mb-1">
                    <span className="font-medium text-sm">{review.name}</span>
                    <div className="flex">
                      {Array.from({ length: review.rating }).map((_, i) => (
                        <Star key={i} size={12} className="fill-yellow-400 text-yellow-400" />
                      ))}
                    </div>
                    <span className="text-xs text-muted-foreground">{review.date}</span>
                  </div>
                  <p className="text-sm text-muted-foreground">{review.comment}</p>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>

      {/* Sticky Booking Bar */}
      <div className="fixed bottom-6 left-1/2 transform -translate-x-1/2 w-full max-w-sm px-6">
        <div className="glass squircle p-4 bento-shadow">
          <div className="flex items-center justify-between mb-3">
            <div>
              <div className="flex items-center gap-2">
                <span className="text-xl font-bold">${experience.price}</span>
                {experience.originalPrice && (
                  <span className="text-sm text-muted-foreground line-through">
                    ${experience.originalPrice}
                  </span>
                )}
              </div>
              <span className="text-sm text-muted-foreground">per student</span>
            </div>
            <Badge variant="outline" className="text-xs">
              {remainingSpots} spots left
            </Badge>
          </div>
          <Button
            onClick={() => onBook(experience.id)}
            disabled={!selectedTime}
            className="w-full gradient-mesh text-white squircle"
          >
            <Calendar size={16} className="mr-2" />
            {selectedTime ? `Book for ${selectedTime}` : 'Select a time'}
          </Button>
        </div>
      </div>
    </div>
  );
}