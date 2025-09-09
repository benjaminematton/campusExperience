-- Database initialization script for development
-- This script is run when the PostgreSQL container starts

-- Enable UUID extension
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Create additional development data if needed
-- This will be populated by EF Core migrations and seed data
