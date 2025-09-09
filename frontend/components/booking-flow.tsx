import { useState } from 'react';
import { X, Calendar, Users, CreditCard, CheckCircle, QrCode, Plus, Minus } from 'lucide-react';
import { Button } from './ui/button';
import { Input } from './ui/input';
import { Badge } from './ui/badge';
import { Separator } from './ui/separator';
import { motion } from 'motion/react';
import { useCreateBooking, useCreatePaymentIntent, generateIdempotencyKey } from '../hooks/useBookings';
import { useExperience } from '../hooks/useExperiences';
import { useAuth } from '../contexts/AuthContext';

interface BookingFlowProps {
  experienceId: string;
  selectedTime: string;
  onClose: () => void;
  onSuccess: (bookingId: string) => void;
}

export function BookingFlow({ experienceId, selectedTime, onClose, onSuccess }: BookingFlowProps) {
  const { user } = useAuth();
  const [step, setStep] = useState(1);
  const [quantity, setQuantity] = useState(1);
  const [promoCode, setPromoCode] = useState('');
  const [isPromoApplied, setIsPromoApplied] = useState(false);
  const [isProcessing, setIsProcessing] = useState(false);
  const [bookingId, setBookingId] = useState<string>('');

  // Fetch experience details
  const { data: experienceResponse, loading: experienceLoading } = useExperience(experienceId);
  
  // API mutations
  const createBooking = useCreateBooking();
  const createPaymentIntent = useCreatePaymentIntent();

  const experience = experienceResponse?.data ? {
    title: experienceResponse.data.title,
    business: experienceResponse.data.businessName,
    date: new Date(experienceResponse.data.startAt).toLocaleDateString('en-US', {
      weekday: 'long',
      month: 'short',
      day: 'numeric'
    }),
    time: selectedTime,
    price: experienceResponse.data.hasStudentDiscount 
      ? experienceResponse.data.priceAmount * (1 - experienceResponse.data.studentDiscountPercentage / 100)
      : experienceResponse.data.priceAmount,
    originalPrice: experienceResponse.data.priceAmount,
  } : {
    title: 'Loading...',
    business: 'Loading...',
    date: 'Loading...',
    time: selectedTime,
    price: 0,
    originalPrice: 0,
  };

  const subtotal = experience.price * quantity;
  const discount = isPromoApplied ? 2 * quantity : 0;
  const serviceFee = Math.round(subtotal * 0.05 * 100) / 100;
  const total = subtotal - discount + serviceFee;

  const handlePromoCode = () => {
    if (promoCode.toLowerCase() === 'student10') {
      setIsPromoApplied(true);
    }
  };

  const handleCreateBooking = async () => {
    if (!user?.id) {
      console.error('User not authenticated');
      return;
    }

    try {
      setIsProcessing(true);
      
      // Step 1: Create booking
      const idempotencyKey = generateIdempotencyKey();
      const bookingResult = await createBooking.mutate({
        experienceId,
        quantity,
        idempotencyKey,
      });

      if (bookingResult.success && bookingResult.data) {
        setBookingId(bookingResult.data);
        setStep(3); // Move to confirmation step
      } else {
        throw new Error(bookingResult.error || 'Failed to create booking');
      }
    } catch (error) {
      console.error('Booking creation failed:', error);
      // Handle error - could show error message
    } finally {
      setIsProcessing(false);
    }
  };

  const handlePayment = async () => {
    if (!bookingId) {
      console.error('No booking ID available');
      return;
    }

    try {
      setIsProcessing(true);
      
      // Create payment intent
      const paymentResult = await createPaymentIntent.mutate({
        bookingId,
      });

      if (paymentResult.success && paymentResult.data) {
        // In a real app, you would integrate with Stripe here
        // For now, simulate successful payment
        await new Promise(resolve => setTimeout(resolve, 2000));
        setStep(4);
        
        // Trigger success after animation
        setTimeout(() => {
          onSuccess(bookingId);
        }, 1500);
      } else {
        throw new Error(paymentResult.error || 'Failed to create payment intent');
      }
    } catch (error) {
      console.error('Payment processing failed:', error);
      // Handle payment error
    } finally {
      setIsProcessing(false);
    }
  };

  const ConfettiEffect = () => (
    <div className="absolute inset-0 pointer-events-none overflow-hidden">
      {Array.from({ length: 50 }).map((_, i) => (
        <motion.div
          key={i}
          className="absolute w-2 h-2 bg-accent-end rounded-full"
          initial={{
            x: Math.random() * 400,
            y: -10,
            rotate: 0,
            scale: 0,
          }}
          animate={{
            y: 500,
            rotate: 360,
            scale: [0, 1, 0],
          }}
          transition={{
            duration: 2,
            delay: Math.random() * 0.5,
            ease: "easeOut",
          }}
        />
      ))}
    </div>
  );

  return (
    <div className="fixed inset-0 z-50 bg-black/50 backdrop-blur-sm">
      <motion.div
        initial={{ y: '100%' }}
        animate={{ y: 0 }}
        exit={{ y: '100%' }}
        transition={{ type: 'spring', damping: 30, stiffness: 300 }}
        className="absolute bottom-0 left-0 right-0 bg-background rounded-t-3xl max-h-[90vh] overflow-y-auto"
      >
        {step === 4 && <ConfettiEffect />}
        
        {/* Header */}
        <div className="sticky top-0 bg-background/95 backdrop-blur-md border-b border-border p-6 pb-4">
          <div className="flex items-center justify-between">
            <h2 className="text-xl font-bold">
              {step === 1 && 'Select Quantity'}
              {step === 2 && 'Payment Details'}
              {step === 3 && 'Confirm Booking'}
              {step === 4 && 'Booking Confirmed!'}
            </h2>
            <Button variant="ghost" size="sm" onClick={onClose} className="squircle">
              <X size={20} />
            </Button>
          </div>
          
          {/* Progress Bar */}
          <div className="flex gap-2 mt-4">
            {[1, 2, 3, 4].map((i) => (
              <div
                key={i}
                className={`h-1 flex-1 rounded-full transition-all duration-300 ${
                  i <= step ? 'bg-accent' : 'bg-muted'
                }`}
              />
            ))}
          </div>
        </div>

        <div className="p-6">
          {/* Experience Summary */}
          <div className="bg-muted/50 squircle p-4 mb-6">
            <h3 className="font-semibold mb-2">{experience.title}</h3>
            <div className="flex items-center justify-between text-sm text-muted-foreground">
              <div className="flex items-center gap-4">
                <div className="flex items-center gap-1">
                  <Calendar size={14} />
                  <span>{experience.date}</span>
                </div>
                <span>{experience.time}</span>
              </div>
              <Badge variant="secondary">
                Hosted by {experience.business}
              </Badge>
            </div>
          </div>

          {/* Step 1: Quantity Selection */}
          {step === 1 && (
            <div>
              <div className="mb-6">
                <h3 className="font-semibold mb-4">How many tickets?</h3>
                <div className="flex items-center justify-center gap-4 bg-muted/50 squircle p-6">
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setQuantity(Math.max(1, quantity - 1))}
                    disabled={quantity <= 1}
                    className="squircle"
                  >
                    <Minus size={16} />
                  </Button>
                  <div className="text-center">
                    <div className="text-2xl font-bold">{quantity}</div>
                    <div className="text-sm text-muted-foreground">
                      {quantity === 1 ? 'ticket' : 'tickets'}
                    </div>
                  </div>
                  <Button
                    variant="outline"
                    size="sm"
                    onClick={() => setQuantity(Math.min(5, quantity + 1))}
                    disabled={quantity >= 5}
                    className="squircle"
                  >
                    <Plus size={16} />
                  </Button>
                </div>
                <p className="text-center text-sm text-muted-foreground mt-2">
                  Maximum 5 tickets per booking
                </p>
              </div>

              {/* Promo Code */}
              <div className="mb-6">
                <h4 className="font-medium mb-3">Promo code (optional)</h4>
                <div className="flex gap-2">
                  <Input
                    placeholder="Enter promo code"
                    value={promoCode}
                    onChange={(e) => setPromoCode(e.target.value)}
                    className="squircle"
                  />
                  <Button
                    variant="outline"
                    onClick={handlePromoCode}
                    disabled={isPromoApplied}
                    className="squircle"
                  >
                    Apply
                  </Button>
                </div>
                {isPromoApplied && (
                  <p className="text-sm text-green-600 mt-2">
                    ✓ Student discount applied!
                  </p>
                )}
              </div>

              <Button
                onClick={handleCreateBooking}
                disabled={isProcessing || experienceLoading}
                className="w-full gradient-mesh text-white squircle"
              >
                {isProcessing ? (
                  <div className="flex items-center gap-2">
                    <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                    Creating Booking...
                  </div>
                ) : (
                  'Create Booking'
                )}
              </Button>
            </div>
          )}

          {/* Step 2: Payment */}
          {step === 2 && (
            <div>
              <div className="mb-6">
                <h3 className="font-semibold mb-4">Payment Method</h3>
                <div className="space-y-3">
                  <Button
                    variant="outline"
                    className="w-full justify-start p-4 h-auto squircle border-2 border-accent bg-accent/5"
                  >
                    <div className="flex items-center gap-3">
                      <div className="w-8 h-8 bg-black rounded-lg flex items-center justify-center">
                        <span className="text-white text-xs font-bold">Pay</span>
                      </div>
                      <div className="text-left">
                        <div className="font-medium">Apple Pay</div>
                        <div className="text-sm text-muted-foreground">Touch ID or Face ID</div>
                      </div>
                    </div>
                  </Button>
                  
                  <Button
                    variant="outline"
                    className="w-full justify-start p-4 h-auto squircle"
                  >
                    <div className="flex items-center gap-3">
                      <div className="w-8 h-8 bg-blue-500 rounded-lg flex items-center justify-center">
                        <span className="text-white text-xs font-bold">G</span>
                      </div>
                      <div className="text-left">
                        <div className="font-medium">Google Pay</div>
                        <div className="text-sm text-muted-foreground">Quick and secure</div>
                      </div>
                    </div>
                  </Button>
                </div>
              </div>

              <div className="flex gap-3">
                <Button
                  variant="outline"
                  onClick={() => setStep(2)}
                  className="flex-1 squircle"
                >
                  Back to Payment
                </Button>
                <Button
                  onClick={handlePayment}
                  disabled={isProcessing}
                  className="flex-1 gradient-mesh text-white squircle"
                >
                  Continue to Payment
                </Button>
              </div>
            </div>
          )}

          {/* Step 3: Confirmation */}
          {step === 3 && (
            <div>
              <div className="mb-6">
                <h3 className="font-semibold mb-4">Order Summary</h3>
                <div className="space-y-3 bg-muted/50 squircle p-4">
                  <div className="flex justify-between">
                    <span>{experience.title} × {quantity}</span>
                    <span>${subtotal}</span>
                  </div>
                  {discount > 0 && (
                    <div className="flex justify-between text-green-600">
                      <span>Student discount</span>
                      <span>-${discount}</span>
                    </div>
                  )}
                  <div className="flex justify-between text-sm text-muted-foreground">
                    <span>Service fee</span>
                    <span>${serviceFee}</span>
                  </div>
                  <Separator />
                  <div className="flex justify-between font-semibold">
                    <span>Total</span>
                    <span>${total}</span>
                  </div>
                </div>
              </div>

              <div className="flex gap-3">
                <Button
                  variant="outline"
                  onClick={() => setStep(2)}
                  className="flex-1 squircle"
                >
                  Back
                </Button>
                <Button
                  onClick={handlePayment}
                  disabled={isProcessing}
                  className="flex-1 gradient-mesh text-white squircle"
                >
                  {isProcessing ? (
                    <div className="flex items-center gap-2">
                      <div className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                      Processing...
                    </div>
                  ) : (
                    <>
                      <CreditCard size={16} className="mr-2" />
                      Pay ${total}
                    </>
                  )}
                </Button>
              </div>
            </div>
          )}

          {/* Step 4: Success */}
          {step === 4 && (
            <div className="text-center">
              <motion.div
                initial={{ scale: 0 }}
                animate={{ scale: 1 }}
                transition={{ type: 'spring', delay: 0.2 }}
                className="w-24 h-24 bg-green-500 rounded-full flex items-center justify-center mx-auto mb-6"
              >
                <CheckCircle size={48} className="text-white" />
              </motion.div>
              
              <motion.div
                initial={{ opacity: 0, y: 20 }}
                animate={{ opacity: 1, y: 0 }}
                transition={{ delay: 0.5 }}
              >
                <h3 className="text-2xl font-bold mb-2">Booking Confirmed!</h3>
                <p className="text-muted-foreground mb-6">
                  Your ticket has been sent to your email. Show your QR code at the venue.
                </p>
                
                <div className="bg-muted/50 squircle p-6 mb-6">
                  <QrCode size={64} className="mx-auto mb-4 text-accent" />
                  <p className="font-medium">Booking #12345</p>
                  <p className="text-sm text-muted-foreground">
                    {experience.date} at {experience.time}
                  </p>
                </div>

                <div className="flex gap-3">
                  <Button
                    variant="outline"
                    className="flex-1 squircle"
                  >
                    Add to Calendar
                  </Button>
                  <Button
                    variant="outline"
                    className="flex-1 squircle"
                  >
                    Add to Wallet
                  </Button>
                </div>
              </motion.div>
            </div>
          )}
        </div>
      </motion.div>
    </div>
  );
}