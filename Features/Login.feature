@login
Feature: Login
  As a registered user
  I want to log in to the application
  So that I can shop for products

  @smoke
  Scenario: Successful login with valid credentials
    Given the user is on the login page
    When the user logs in with "validUser" credentials from test data
    Then the products page should be displayed

  Scenario Outline: Unsuccessful login shows an error
    Given the user is on the login page
    When the user logs in with "<userKey>" credentials from test data
    Then the error message "<message>" should be displayed

    Examples:
      | userKey     | message                                                                   |
      | invalidUser | Epic sadface: Username and password do not match any user in this service |
      | lockedUser  | Epic sadface: Sorry, this user has been locked out.                       |
