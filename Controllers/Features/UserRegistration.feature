Feature: User Registration
  As a guest
  I want to register for an account
  So that I can access the Concert API

Scenario: Register with valid data
  Given I am a guest
  When I send a POST request to /api/Auth/register with valid name, email, password, and role
  Then the system should create a new user
  And return a 200 OK response
