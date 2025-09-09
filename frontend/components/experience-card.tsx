import { Star, Users, MapPin, Clock, Heart } from 'lucide-react';
import { ImageWithFallback } from './figma/ImageWithFallback';
import { Badge } from './ui/badge';

interface ExperienceCardProps {
  id: string;
  title: string;
  business: string;
  image: string;
  rating: number;
  price: number;
  category: string;
  capacity: number;
  booked: number;
  time: string;
  location: string;
  isVerified?: boolean;
  isStudentDeal?: boolean;
  isFavorited?: boolean;
  size?: 'small' | 'medium' | 'large';
  onFavorite?: (id: string) => void;
  onClick?: (id: string) => void;
}

export function ExperienceCard({
  id,
  title,
  business,
  image,
  rating,
  price,
  category,
  capacity,
  booked,
  time,
  location,
  isVerified = false,
  isStudentDeal = false,
  isFavorited = false,
  size = 'medium',
  onFavorite,
  onClick,
}: ExperienceCardProps) {
  const sizeClasses = {
    small: 'h-40',
    medium: 'h-56',
    large: 'h-72',
  };

  const remainingSpots = capacity - booked;
  const isLowCapacity = remainingSpots <= 5;

  return (
    <div
      className={`
        relative bg-card squircle overflow-hidden bento-shadow
        transition-all duration-200 ease-out
        hover:scale-[0.98] hover:shadow-xl active:scale-[0.96]
        cursor-pointer ${sizeClasses[size]}
      `}
      onClick={() => onClick?.(id)}
    >
      {/* Hero Image */}
      <div className="relative h-2/3 overflow-hidden">
        <ImageWithFallback
          src={image}
          alt={title}
          className="w-full h-full object-cover"
        />
        
        {/* Gradient Overlay */}
        <div className="absolute inset-0 bg-gradient-to-t from-black/50 via-transparent to-transparent" />
        
        {/* Top Right Controls */}
        <div className="absolute top-3 right-3 flex gap-2">
          {isStudentDeal && (
            <Badge variant="secondary" className="bg-accent-end text-accent-foreground">
              Student Deal
            </Badge>
          )}
          <button
            onClick={(e) => {
              e.stopPropagation();
              onFavorite?.(id);
            }}
            className={`
              p-2 rounded-full glass-light transition-all duration-200
              ${isFavorited ? 'text-red-500' : 'text-white'}
            `}
          >
            <Heart size={16} fill={isFavorited ? 'currentColor' : 'none'} />
          </button>
        </div>

        {/* Time Badge */}
        <div className="absolute top-3 left-3">
          <Badge variant="secondary" className="glass-light text-white border-white/20">
            <Clock size={12} className="mr-1" />
            {time}
          </Badge>
        </div>

        {/* Low Capacity Warning */}
        {isLowCapacity && (
          <div className="absolute bottom-3 left-3">
            <Badge variant="destructive" className="animate-pulse">
              Only {remainingSpots} spots left!
            </Badge>
          </div>
        )}
      </div>

      {/* Content */}
      <div className="p-4 h-1/3 flex flex-col justify-between">
        <div>
          <div className="flex items-start justify-between mb-2">
            <div className="flex-1 min-w-0">
              <h3 className="font-semibold text-sm leading-tight line-clamp-2 mb-1">
                {title}
              </h3>
              <div className="flex items-center gap-1 text-xs text-muted-foreground">
                <span>Hosted by {business}</span>
                {isVerified && (
                  <div className="w-3 h-3 bg-accent rounded-full flex items-center justify-center">
                    <div className="w-1.5 h-1.5 bg-white rounded-full" />
                  </div>
                )}
              </div>
            </div>
            <div className="flex items-center gap-1 text-xs">
              <Star size={12} className="fill-yellow-400 text-yellow-400" />
              <span className="font-medium">{rating}</span>
            </div>
          </div>
        </div>

        <div className="flex items-center justify-between">
          <div className="flex items-center gap-3 text-xs text-muted-foreground">
            <div className="flex items-center gap-1">
              <MapPin size={10} />
              <span>{location}</span>
            </div>
            <div className="flex items-center gap-1">
              <Users size={10} />
              <span>{booked} booked</span>
            </div>
          </div>
          <div className="text-right">
            <div className="font-semibold text-sm">${price}</div>
            <div className="text-xs text-muted-foreground">per student</div>
          </div>
        </div>
      </div>
    </div>
  );
}