#!/bin/bash

# Campus Experiences Development Stop Script
# This script stops all development services

set -e

echo "🛑 Stopping Campus Experiences Development Environment"
echo "===================================================="

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

print_status() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

# Stop frontend
if [ -f logs/frontend.pid ]; then
    print_status "Stopping frontend..."
    kill $(cat logs/frontend.pid) 2>/dev/null || true
    rm logs/frontend.pid
    print_success "Frontend stopped"
else
    print_status "Frontend not running"
fi

# Stop backend API
if [ -f logs/backend.pid ]; then
    print_status "Stopping backend API..."
    kill $(cat logs/backend.pid) 2>/dev/null || true
    rm logs/backend.pid
    print_success "Backend API stopped"
else
    print_status "Backend API not running"
fi

# Stop Docker services
print_status "Stopping backend infrastructure..."
cd backend
make dev-down
print_success "Backend infrastructure stopped"

# Clean up any remaining processes
print_status "Cleaning up..."
pkill -f "dotnet.*CampusExperiences.Api" 2>/dev/null || true
pkill -f "next-server" 2>/dev/null || true

print_success "All services stopped successfully"
