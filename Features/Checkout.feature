@checkout
Feature: Checkout
  As a logged-in user
  I want to buy a product
  So that I receive my order

  Background:
    Given the user is logged in as a valid user

  @smoke @regression
  Scenario: Complete an order for a single product
    When the user adds "Sauce Labs Backpack" to the cart
    And the user proceeds to checkout with first name "Jane", last name "Doe" and postal code "600043"
    And the user finishes the order
    Then the order confirmation "Thank you for your order!" should be displayed
