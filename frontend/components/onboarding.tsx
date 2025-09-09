import { useState } from 'react';
import { ChevronRight, MapPin, Calendar, Star } from 'lucide-react';
import { Button } from './ui/button';
import { Input } from './ui/input';
import { Badge } from './ui/badge';
import { motion } from 'motion/react';
import { ImageWithFallback } from './figma/ImageWithFallback';
import { useInstitutions } from '../hooks/useInstitutions';
import { useAuth } from '../contexts/AuthContext';

interface OnboardingProps {
  onComplete: (campus: string) => void;
}

const onboardingSlides = [
  {
    title: 'Discover Campus Experiences',
    subtitle: 'Find amazing activities and events hosted by local businesses near your campus',
    illustration: '🎯',
    gradient: 'from-accent to-accent-end',
  },
  {
    title: 'Book with Student Pricing',
    subtitle: 'Get exclusive discounts and special rates designed just for students',
    illustration: '🎓',
    gradient: 'from-accent-end to-accent',
  },
  {
    title: 'Connect with Community',
    subtitle: 'Meet fellow students and discover new interests in your college town',
    illustration: '🤝',
    gradient: 'from-accent to-accent-end',
  },
];

const popularCampuses = [
  { name: 'University of Michigan - Ann Arbor', accent: '#5B8CFF', accentEnd: '#7CF2C8', students: '47K' },
  { name: 'University of Wisconsin - Madison', accent: '#FF7E8C', accentEnd: '#FFD66B', students: '45K' },
  { name: 'Ohio State University', accent: '#7CF2C8', accentEnd: '#5B8CFF', students: '61K' },
  { name: 'Michigan State University', accent: '#FFD66B', accentEnd: '#FF7E8C', students: '49K' },
];

export function Onboarding({ onComplete }: OnboardingProps) {
  const { login } = useAuth();
  const [currentSlide, setCurrentSlide] = useState(0);
  const [showCampusSelection, setShowCampusSelection] = useState(false);
  const [selectedCampus, setSelectedCampus] = useState('');
  const [customCampus, setCustomCampus] = useState('');
  const [isLoggingIn, setIsLoggingIn] = useState(false);

  // Fetch institutions for campus selection
  const { data: institutionsResponse, loading: institutionsLoading } = useInstitutions();

  const nextSlide = () => {
    if (currentSlide < onboardingSlides.length - 1) {
      setCurrentSlide(currentSlide + 1);
    } else {
      setShowCampusSelection(true);
    }
  };

  const handleCampusSelect = (campus: string) => {
    setSelectedCampus(campus);
  };

  const handleContinue = async () => {
    const campus = selectedCampus || customCampus;
    if (campus) {
      try {
        setIsLoggingIn(true);
        // For development, auto-login with mock credentials
        await login({
          email: 'student@example.com',
          password: 'password123',
        });
        onComplete(campus);
      } catch (error) {
        console.error('Login failed:', error);
        // For development, continue anyway
        onComplete(campus);
      } finally {
        setIsLoggingIn(false);
      }
    }
  };

  if (showCampusSelection) {
    return (
      <div className="mobile-container bg-gradient-to-br from-bg via-bg to-accent/5 relative overflow-hidden">
        {/* Background Mesh */}
        <div className="absolute inset-0 opacity-30">
          <div className="absolute top-20 left-10 w-32 h-32 bg-accent/20 rounded-full blur-3xl" />
          <div className="absolute bottom-40 right-10 w-40 h-40 bg-accent-end/20 rounded-full blur-3xl" />
        </div>

        <div className="relative z-10 px-6 pt-20 pb-10 h-full flex flex-col">
          <motion.div
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            className="text-center mb-8"
          >
            <h1 className="text-3xl font-bold mb-3">Select Your Campus</h1>
            <p className="text-muted-foreground">
              We'll customize your experience with local businesses and student deals
            </p>
          </motion.div>

          <div className="flex-1">
            {/* Search */}
            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.2 }}
              className="mb-6"
            >
              <div className="relative">
                <MapPin className="absolute left-3 top-1/2 transform -translate-y-1/2 text-muted-foreground" size={16} />
                <Input
                  placeholder="Search for your campus..."
                  value={customCampus}
                  onChange={(e) => setCustomCampus(e.target.value)}
                  className="pl-10 squircle bg-card/50 backdrop-blur-md border-border/50"
                />
              </div>
            </motion.div>

            {/* Popular Campuses */}
            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.4 }}
              className="mb-8"
            >
              <h3 className="font-semibold mb-4">Popular Campuses</h3>
              <div className="space-y-3">
                {popularCampuses.map((campus, index) => (
                  <motion.button
                    key={campus.name}
                    initial={{ opacity: 0, x: -20 }}
                    animate={{ opacity: 1, x: 0 }}
                    transition={{ delay: 0.1 * index }}
                    onClick={() => handleCampusSelect(campus.name)}
                    className={`
                      w-full p-4 rounded-2xl border transition-all duration-200
                      flex items-center justify-between
                      ${selectedCampus === campus.name
                        ? 'border-accent bg-accent/10 shadow-lg'
                        : 'border-border bg-card/50 backdrop-blur-md hover:border-accent/50'
                      }
                    `}
                  >
                    <div className="text-left">
                      <div className="font-medium">{campus.name}</div>
                      <div className="text-sm text-muted-foreground flex items-center gap-2">
                        <span>{campus.students} students</span>
                        <Badge 
                          variant="secondary" 
                          className="text-xs"
                          style={{ 
                            background: `linear-gradient(135deg, ${campus.accent}20, ${campus.accentEnd}20)`,
                            color: campus.accent 
                          }}
                        >
                          Active
                        </Badge>
                      </div>
                    </div>
                    <div 
                      className="w-6 h-6 rounded-full flex items-center justify-center"
                      style={{ background: `linear-gradient(135deg, ${campus.accent}, ${campus.accentEnd})` }}
                    >
                      {selectedCampus === campus.name && (
                        <div className="w-2 h-2 bg-white rounded-full" />
                      )}
                    </div>
                  </motion.button>
                ))}
              </div>
            </motion.div>
          </div>

          {/* Continue Button */}
          <motion.div
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ delay: 0.8 }}
          >
            <Button
              onClick={handleContinue}
              disabled={(!selectedCampus && !customCampus) || isLoggingIn}
              className="w-full gradient-mesh text-white squircle py-4"
            >
              {isLoggingIn ? (
                <div className="flex items-center gap-2">
                  <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                  Setting up your account...
                </div>
              ) : (
                <>
                  Continue with {selectedCampus ? 'selected campus' : 'custom campus'}
                  <ChevronRight size={20} className="ml-2" />
                </>
              )}
            </Button>
            <p className="text-center text-xs text-muted-foreground mt-3">
              You can change this later in your profile settings
            </p>
          </motion.div>
        </div>
      </div>
    );
  }

  const slide = onboardingSlides[currentSlide];

  return (
    <div className="mobile-container bg-gradient-to-br from-bg via-bg to-accent/5 relative overflow-hidden">
      {/* Background Mesh */}
      <div className="absolute inset-0 opacity-40">
        <div className="absolute top-32 left-16 w-24 h-24 bg-accent/30 rounded-full blur-2xl" />
        <div className="absolute bottom-32 right-12 w-32 h-32 bg-accent-end/30 rounded-full blur-3xl" />
        <div className="absolute top-1/2 left-4 w-16 h-16 bg-accent/20 rounded-full blur-xl" />
      </div>

      <div className="relative z-10 px-6 py-16 h-full flex flex-col">
        {/* Progress Dots */}
        <div className="flex justify-center gap-2 mb-12">
          {onboardingSlides.map((_, index) => (
            <div
              key={index}
              className={`w-2 h-2 rounded-full transition-all duration-300 ${
                index === currentSlide ? 'bg-accent w-6' : 'bg-muted'
              }`}
            />
          ))}
        </div>

        {/* Content */}
        <div className="flex-1 flex flex-col justify-center text-center">
          <motion.div
            key={currentSlide}
            initial={{ opacity: 0, y: 30 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -30 }}
            transition={{ duration: 0.5 }}
          >
            {/* Illustration */}
            <div className="mb-8">
              <div className={`
                w-32 h-32 mx-auto rounded-3xl mb-6
                bg-gradient-to-br ${slide.gradient}
                flex items-center justify-center text-6xl
                shadow-xl
              `}>
                {slide.illustration}
              </div>
            </div>

            {/* Text */}
            <h1 className="text-3xl font-bold mb-4 leading-tight">
              {slide.title}
            </h1>
            <p className="text-lg text-muted-foreground leading-relaxed max-w-sm mx-auto">
              {slide.subtitle}
            </p>
          </motion.div>
        </div>

        {/* Navigation */}
        <div className="flex justify-between items-center pt-8">
          <div className="w-20">
            {currentSlide > 0 && (
              <Button
                variant="ghost"
                onClick={() => setCurrentSlide(currentSlide - 1)}
                className="text-muted-foreground"
              >
                Back
              </Button>
            )}
          </div>
          
          <Button
            onClick={nextSlide}
            className="gradient-mesh text-white squircle px-8 py-3"
          >
            {currentSlide === onboardingSlides.length - 1 ? 'Get Started' : 'Next'}
            <ChevronRight size={20} className="ml-2" />
          </Button>
        </div>

        {/* Skip Option */}
        <div className="text-center mt-4">
          <Button
            variant="ghost"
            onClick={() => setShowCampusSelection(true)}
            className="text-muted-foreground text-sm"
          >
            Skip introduction
          </Button>
        </div>
      </div>
    </div>
  );
}