Feature: Band Management
  As an Admin
  I want to create new bands
  So that they can be associated with concerts

Scenario: Create a band with valid data
  Given I am logged in as Admin
  When I send a POST request to /api/Bands with name and genre
  Then the system should create the band
  And return a 200 OK response
