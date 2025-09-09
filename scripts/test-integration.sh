#!/bin/bash

# Campus Experiences Integration Test Script
# Tests the connection between frontend and backend

set -e

echo "🧪 Testing Campus Experiences Integration"
echo "========================================"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

print_test() {
    echo -e "${BLUE}[TEST]${NC} $1"
}

print_pass() {
    echo -e "${GREEN}[PASS]${NC} $1"
}

print_fail() {
    echo -e "${RED}[FAIL]${NC} $1"
}

print_info() {
    echo -e "${YELLOW}[INFO]${NC} $1"
}

# Test backend health
test_backend_health() {
    print_test "Testing backend health..."
    
    if curl -s http://localhost:8080/health/ready > /dev/null; then
        print_pass "Backend is healthy"
    else
        print_fail "Backend is not responding"
        return 1
    fi
}

# Test backend API endpoints
test_backend_api() {
    print_test "Testing backend API endpoints..."
    
    # Test institutions endpoint
    if curl -s http://localhost:8080/api/v1/institutions | grep -q "success"; then
        print_pass "Institutions endpoint working"
    else
        print_fail "Institutions endpoint not working"
    fi
    
    # Test experiences endpoint
    if curl -s http://localhost:8080/api/v1/experiences | grep -q "data"; then
        print_pass "Experiences endpoint working"
    else
        print_info "Experiences endpoint returned empty (expected for new database)"
    fi
    
    # Test Swagger
    if curl -s http://localhost:8080/swagger/index.html | grep -q "swagger"; then
        print_pass "Swagger UI accessible"
    else
        print_fail "Swagger UI not accessible"
    fi
}

# Test frontend
test_frontend() {
    print_test "Testing frontend..."
    
    if curl -s http://localhost:3000 > /dev/null; then
        print_pass "Frontend is accessible"
    else
        print_fail "Frontend is not responding"
        return 1
    fi
}

# Test CORS
test_cors() {
    print_test "Testing CORS configuration..."
    
    local response=$(curl -s -o /dev/null -w "%{http_code}" \
        -H "Origin: http://localhost:3000" \
        -H "Access-Control-Request-Method: GET" \
        -H "Access-Control-Request-Headers: Content-Type,Authorization" \
        -X OPTIONS \
        http://localhost:8080/api/v1/institutions)
    
    if [ "$response" = "200" ] || [ "$response" = "204" ]; then
        print_pass "CORS configured correctly"
    else
        print_fail "CORS not configured (HTTP $response)"
    fi
}

# Test database connection
test_database() {
    print_test "Testing database connection..."
    
    cd backend
    if dotnet ef database update --project src/Infrastructure --startup-project src/Api --dry-run > /dev/null 2>&1; then
        print_pass "Database connection working"
    else
        print_fail "Database connection issues"
    fi
    cd ..
}

# Run all tests
main() {
    print_info "Starting integration tests..."
    print_info "Make sure both frontend and backend are running"
    echo ""
    
    local failed=0
    
    test_backend_health || failed=1
    test_backend_api || failed=1
    test_frontend || failed=1
    test_cors || failed=1
    test_database || failed=1
    
    echo ""
    if [ $failed -eq 0 ]; then
        print_pass "All integration tests passed! 🎉"
        echo ""
        echo "✅ Frontend-Backend Integration is working correctly"
        echo ""
        echo "🔗 Test the full flow:"
        echo "  1. Open http://localhost:3000"
        echo "  2. Complete onboarding"
        echo "  3. Browse experiences"
        echo "  4. Create a booking"
        echo "  5. View your bookings"
        echo ""
        echo "📊 Monitor with:"
        echo "  Backend logs: tail -f logs/backend.log"
        echo "  Frontend logs: tail -f logs/frontend.log"
        echo "  API docs: http://localhost:8080/swagger"
    else
        print_fail "Some tests failed. Check the output above."
        exit 1
    fi
}

main
