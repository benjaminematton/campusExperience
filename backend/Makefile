.PHONY: help build run stop clean db-migrate db-seed test

# Default target
help:
	@echo "Available commands:"
	@echo "  build      - Build the solution"
	@echo "  run        - Start the application with docker-compose"
	@echo "  stop       - Stop the application"
	@echo "  clean      - Clean build artifacts and containers"
	@echo "  db-migrate - Run EF Core migrations"
	@echo "  db-seed    - Seed the database with sample data"
	@echo "  test       - Run all tests"

# Build the solution
build:
	dotnet build CampusExperiences.sln

# Start the application
run:
	docker-compose up -d

# Stop the application
stop:
	docker-compose down

# Clean everything
clean:
	docker-compose down -v
	docker system prune -f
	dotnet clean CampusExperiences.sln

# Run EF Core migrations
db-migrate:
	dotnet ef database update --project src/Infrastructure --startup-project src/Api

# Seed the database (placeholder - would need to implement seeding)
db-seed:
	@echo "Database seeding not yet implemented"

# Run tests
test:
	dotnet test CampusExperiences.sln --logger "console;verbosity=detailed"

# Development commands
dev-up:
	docker-compose up postgres redis opensearch -d
	
dev-down:
	docker-compose down

# Build and run locally (without Docker)
run-local: dev-up
	dotnet run --project src/Api
