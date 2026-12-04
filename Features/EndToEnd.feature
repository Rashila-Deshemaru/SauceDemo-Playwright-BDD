
Feature: SauceDemo End-to-End Purchase Flow

  # 1. Successful end-to-end purchase
  @e2e @positive @smoke
  Scenario: Complete a successful purchase from login to order confirmation and PDF download
    Given I open the SauceDemo login page
    When I login with username "standard_user" and password "secret_sauce"
    Then the inventory page should be displayed
    When I sort products by "Price (low to high)"
    Then the products should be sorted by "Price (low to high)"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    Then the cart should contain "Sauce Labs Backpack"
    When I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    Then the order overview page should be displayed
    And the order overview should contain "Sauce Labs Backpack"
    When I finish the checkout
    Then the order confirmation should be displayed
    When I download the order confirmation PDF
    Then the order confirmation PDF should be downloaded successfully

  # 2. Negative and recovery end-to-end purchase
  @e2e @negative @regression
  Scenario: Recover from invalid login and checkout attempts and complete purchase
    Given I open the SauceDemo login page
    When I login with username "invalid_user" and password "wrong_password"
    Then the login error message should be "Epic sadface: Username and password do not match any user in this service"
    When I login with username "standard_user" and password "secret_sauce"
    Then the inventory page should be displayed

    # Verify checkout with an empty cart
    When I open the shopping cart
    Then the cart should be empty
    When I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    Then the order overview should contain 0 products
    When I cancel the order overview
    Then I should be redirected to the inventory page

    # Sort, add product and recover from checkout validation errors
    When I sort products by "Name (Z to A)"
    Then the products should be sorted by "Name (Z to A)"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    Then the cart should contain "Sauce Labs Backpack"
    When I proceed to checkout
    And I enter checkout information "" "" ""
    And I continue to the order overview
    Then the checkout error message should be "Error: First Name is required"
    When I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    Then the order overview page should be displayed
    And the order overview should contain "Sauce Labs Backpack"
    When I finish the checkout
    Then the order confirmation should be displayed
    When I download the order confirmation PDF
    Then the order confirmation PDF should be downloaded successfully
