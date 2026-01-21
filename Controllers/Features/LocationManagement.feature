Feature: Location Management
  As an Admin
  I want to create, update, and delete locations
  So that I can manage concert venues

Scenario: Create a location with valid data
  Given I am logged in as Admin
  When I send a POST request to /api/Locations with valid location details
  Then the system should create the location
  And return a 200 OK response

Scenario: Update an existing location
  Given I am logged in as Admin
  And a location with ID 1 exists
  When I send a PUT request to /api/Locations/1 with updated location details
  Then the system should update the location
  And return a 200 OK response

Scenario: Delete an existing location
  Given I am logged in as Admin
  And a location with ID 1 exists
  When I send a DELETE request to /api/Locations/1
  Then the system should delete the location
  And return a 200 OK response
