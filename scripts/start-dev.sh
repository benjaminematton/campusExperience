#!/bin/bash

# Campus Experiences Development Startup Script
# This script starts both backend and frontend in development mode

set -e

echo "🚀 Starting Campus Experiences Development Environment"
echo "=================================================="

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Function to print colored output
print_status() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Check if required tools are installed
check_requirements() {
    print_status "Checking requirements..."
    
    if ! command -v docker &> /dev/null; then
        print_error "Docker is required but not installed"
        exit 1
    fi
    
    if ! command -v docker-compose &> /dev/null; then
        print_error "Docker Compose is required but not installed"
        exit 1
    fi
    
    if ! command -v dotnet &> /dev/null; then
        print_error ".NET 8 SDK is required but not installed"
        exit 1
    fi
    
    if ! command -v node &> /dev/null; then
        print_error "Node.js is required but not installed"
        exit 1
    fi
    
    print_success "All requirements satisfied"
}

# Start backend infrastructure
start_backend_infrastructure() {
    print_status "Starting backend infrastructure (PostgreSQL, Redis, OpenSearch)..."
    
    cd backend
    make dev-up
    
    print_success "Backend infrastructure started"
    
    # Wait for services to be ready
    print_status "Waiting for services to be ready..."
    sleep 10
}

# Run database migrations
run_migrations() {
    print_status "Running database migrations..."
    
    cd backend
    if make db-migrate; then
        print_success "Database migrations completed"
    else
        print_warning "Database migrations failed or no migrations needed"
    fi
}

# Start backend API
start_backend_api() {
    print_status "Starting backend API..."
    
    cd backend
    
    # Start API in background
    nohup make run-local > ../logs/backend.log 2>&1 &
    BACKEND_PID=$!
    echo $BACKEND_PID > ../logs/backend.pid
    
    print_success "Backend API starting (PID: $BACKEND_PID)"
    print_status "Backend logs: tail -f logs/backend.log"
}

# Start frontend
start_frontend() {
    print_status "Starting frontend..."
    
    cd frontend
    
    # Install dependencies if needed
    if [ ! -d "node_modules" ]; then
        print_status "Installing frontend dependencies..."
        npm install
    fi
    
    # Set environment variables
    export NEXT_PUBLIC_API_URL=http://localhost:8080
    export NEXT_PUBLIC_ENABLE_MOCK_AUTH=true
    
    # Start frontend in background
    nohup npm run dev > ../logs/frontend.log 2>&1 &
    FRONTEND_PID=$!
    echo $FRONTEND_PID > ../logs/frontend.pid
    
    print_success "Frontend starting (PID: $FRONTEND_PID)"
    print_status "Frontend logs: tail -f logs/frontend.log"
}

# Wait for services to be ready
wait_for_services() {
    print_status "Waiting for services to be ready..."
    
    # Wait for backend API
    for i in {1..30}; do
        if curl -s http://localhost:8080/health/ready > /dev/null; then
            print_success "Backend API is ready"
            break
        fi
        if [ $i -eq 30 ]; then
            print_error "Backend API failed to start"
            exit 1
        fi
        sleep 2
    done
    
    # Wait for frontend
    for i in {1..30}; do
        if curl -s http://localhost:3000 > /dev/null; then
            print_success "Frontend is ready"
            break
        fi
        if [ $i -eq 30 ]; then
            print_error "Frontend failed to start"
            exit 1
        fi
        sleep 2
    done
}

# Create logs directory
mkdir -p logs

# Main execution
main() {
    check_requirements
    start_backend_infrastructure
    run_migrations
    start_backend_api
    start_frontend
    wait_for_services
    
    echo ""
    echo "🎉 Campus Experiences is now running!"
    echo "=================================================="
    echo "Frontend:  http://localhost:3000"
    echo "Backend:   http://localhost:8080"
    echo "Swagger:   http://localhost:8080/swagger"
    echo "Health:    http://localhost:8080/health/ready"
    echo ""
    echo "📋 Useful Commands:"
    echo "  Stop services: ./scripts/stop-dev.sh"
    echo "  View backend logs: tail -f logs/backend.log"
    echo "  View frontend logs: tail -f logs/frontend.log"
    echo "  Backend tests: cd backend && dotnet test"
    echo ""
    echo "🔧 Development URLs:"
    echo "  PostgreSQL: localhost:5432 (user: postgres, db: campusxp_dev)"
    echo "  Redis: localhost:6379"
    echo "  OpenSearch: http://localhost:9200"
    echo "  OpenSearch Dashboards: http://localhost:5601"
    echo ""
    echo "Press Ctrl+C to stop all services"
}

# Cleanup function
cleanup() {
    print_status "Stopping services..."
    
    # Kill frontend
    if [ -f logs/frontend.pid ]; then
        kill $(cat logs/frontend.pid) 2>/dev/null || true
        rm logs/frontend.pid
    fi
    
    # Kill backend
    if [ -f logs/backend.pid ]; then
        kill $(cat logs/backend.pid) 2>/dev/null || true
        rm logs/backend.pid
    fi
    
    # Stop Docker services
    cd backend && make dev-down
    
    print_success "All services stopped"
}

# Set trap for cleanup
trap cleanup EXIT INT TERM

# Run main function
main

# Keep script running
while true; do
    sleep 1
done
