@search
Feature: Search
  As a logged-in user
  I want to find and sort products
  So that I can quickly locate what I want to buy

  Background:
    Given the user is logged in as a valid user

  @smoke
  Scenario Outline: Find a product by name
    Then the product "<product>" should be listed

    Examples:
      | product                 |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Onesie       |

  Scenario: Sort products by price low to high
    When the user sorts products by "Price (low to high)"
    Then the first product should be "Sauce Labs Onesie"
