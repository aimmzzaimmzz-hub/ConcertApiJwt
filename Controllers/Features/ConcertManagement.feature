Feature: Concert Management
  As an Admin
  I want to create, update, and delete concerts
  So that I can manage the concert schedule

Scenario: Create a concert with valid data
  Given I am logged in as Admin
  When I send a POST request to /api/Concerts with valid concert details
  Then the system should create the concert
  And return a 200 OK response

Scenario: Update an existing concert
  Given I am logged in as Admin
  And a concert with ID 1 exists
  When I send a PUT request to /api/Concerts/1 with updated concert details
  Then the system should update the concert
  And return a 200 OK response

Scenario: Delete an existing concert
  Given I am logged in as Admin
  And a concert with ID 1 exists
  When I send a DELETE request to /api/Concerts/1
  Then the system should delete the concert
  And return a 200 OK response
