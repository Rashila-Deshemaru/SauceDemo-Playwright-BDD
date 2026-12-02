
Feature: SauceDemo Shopping Cart

  @cartpage
  Scenario: Verify cart page is displayed
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    Then the cart page should be displayed

  @cartpage
  Scenario: Verify added product is displayed in the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    Then the cart should contain "Sauce Labs Backpack"

  @cartpage
  Scenario: Verify product details in the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    Then the cart product should display its name, description, price and quantity

  @cartpage
  Scenario: Verify multiple products in the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add multiple products to the cart
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
    And I open the shopping cart
    Then the cart should contain the following products
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |

  @cartpage
  Scenario: Remove one product from the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I remove "Sauce Labs Backpack" from the shopping cart
    Then the cart should be empty

  @cartpage
  Scenario: Remove multiple products from the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add multiple products to the cart
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
    And I open the shopping cart
    And I remove multiple products from the shopping cart
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
    Then the cart should be empty

  @cartpage
  Scenario: Continue shopping from the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    And I continue shopping
    Then I should be redirected to the inventory page

  @cartpage
  Scenario: Verify checkout button is available
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    And I open the shopping cart
    Then the checkout button should be displayed and enabled
