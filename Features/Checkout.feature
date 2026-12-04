
Feature: SauceDemo Checkout

  # 1. Checkout page verification
  @checkout @positive @smoke
  Scenario: Verify checkout information page is displayed
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I proceed to checkout
    Then the checkout information page should be displayed

  # 2. Order overview and UI verification
  @checkout @positive @regression
  Scenario: Proceed to order overview with valid customer information
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    Then the order overview page should be displayed

  @checkout @positive @regression
  Scenario: Verify product details and order summary
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    Then the order overview should contain "Sauce Labs Backpack"
    And the order summary should display item total, tax and total

  # 3. Order calculations
  @checkout @positive @regression
  Scenario: Verify order calculations with multiple products
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add multiple products to the cart
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
    And I open the shopping cart
    And I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    Then the order overview should contain 3 products
    And the order calculations should be correct

  # 4. Successful checkout actions
  @checkout @positive @regression
  Scenario: Complete checkout successfully
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    When I finish the checkout
    Then the order confirmation should be displayed

  @checkout @positive @regression
  Scenario: Complete checkout with multiple products
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add multiple products to the cart
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
    And I open the shopping cart
    And I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    Then the order overview should contain 3 products
    When I finish the checkout
    Then the order confirmation should be displayed

  @checkout @positive @regression
  Scenario: Download order confirmation PDF successfully
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    And I finish the checkout
    Then the order confirmation should be displayed
    When I download the order confirmation PDF
    Then the order confirmation PDF should be downloaded successfully

  # 5. Navigation actions
  @checkout @positive @regression
  Scenario: Cancel checkout information and return to cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I proceed to checkout
    And I cancel checkout information
    Then I should be redirected to the cart page

  @checkout @positive @regression
  Scenario: Cancel order overview and return to inventory
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    And I cancel the order overview
    Then I should be redirected to the inventory page

  # 6. Negative checkout validation
  @checkout @negative @regression
  Scenario Outline: Validate required checkout information
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I proceed to checkout
    And I enter checkout information "<firstName>" "<lastName>" "<postalCode>"
    And I continue to the order overview
    Then the checkout error message should be "<expectedError>"

    Examples:
      | firstName | lastName | postalCode | expectedError                  |
      |           |          |            | Error: First Name is required  |
      |           | Smith    | 44600      | Error: First Name is required  |
      | John      |          | 44600      | Error: Last Name is required   |
      | John      | Smith    |            | Error: Postal Code is required |

  @checkout @negative @regression
  Scenario: Verify checkout overview with an empty cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I open the shopping cart
    Then the cart should be empty
    When I proceed to checkout
    And I enter checkout information "John" "Smith" "44600"
    And I continue to the order overview
    Then the order overview should contain 0 products
    And the order summary should display zero amounts
    And the finish checkout button should be enabled
