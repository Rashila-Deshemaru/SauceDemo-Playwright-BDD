
Feature: SauceDemo Inventory

  # 1. Page verification
  @inventory @positive @smoke
  Scenario: Verify inventory page is displayed
    Given I am logged in as "standard_user" with password "secret_sauce"
    Then the inventory page should be displayed

  # 2. UI verification
  @inventory @positive @regression
  Scenario: Verify all products are displayed
    Given I am logged in as "standard_user" with password "secret_sauce"
    Then the inventory should display 6 products

  @inventory @positive @regression
  Scenario: Verify details of all inventory products
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I retrieve all inventory product details
    Then all products should have a name, description, price and image

  @inventory @positive @regression
  Scenario: Verify inventory menu options and close functionality
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I open the inventory menu
    Then the inventory menu should display the standard options
    When I close the inventory menu
    Then the inventory menu should be closed

  @inventory @regression
  Scenario: Navigate to Spinner page and verify heading and URL
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I select the Spinner page
    Then the page heading should be "Dynamic Catalog - Spinner"
    And the current URL should contain "dynamic-catalog-spinner.html"

  # 3. Sorting
  @inventory @positive @regression
  Scenario Outline: Sort products by different criteria
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I sort products by "<sortOption>"
    Then the products should be sorted by "<sortOption>"

    Examples:
      | sortOption          |
      | Name (A to Z)       |
      | Name (Z to A)       |
      | Price (low to high) |
      | Price (high to low) |

  # 4. Individual product actions
  @inventory @positive @regression
  Scenario Outline: Add individual products to the cart
    Given I am logged in as "<username>" with password "<password>"
    When I add "<productName>" to the cart
    Then the cart badge should display "<expectedCartCount>"

    Examples:
      | username      | password     | productName             | expectedCartCount |
      | standard_user | secret_sauce | Sauce Labs Backpack     | 1                 |
      | standard_user | secret_sauce | Sauce Labs Bike Light   | 1                 |
      | standard_user | secret_sauce | Sauce Labs Bolt T-Shirt | 1                 |

  @inventory @positive @regression
  Scenario Outline: Remove individual products from the cart
    Given I am logged in as "<username>" with password "<password>"
    When I add "<productName>" to the cart
    And I remove "<productName>" from the cart
    Then the cart badge should not be displayed

    Examples:
      | username      | password     | productName             |
      | standard_user | secret_sauce | Sauce Labs Backpack     |
      | standard_user | secret_sauce | Sauce Labs Bike Light   |
      | standard_user | secret_sauce | Sauce Labs Bolt T-Shirt |

  @inventory @positive @regression
  Scenario: Add multiple products to the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add multiple products to the cart
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
    Then the cart badge should display "3"

  @inventory @positive @regression
  Scenario: Remove multiple products from the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add multiple products to the cart
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
    And I remove multiple products from the cart
      | ProductName             |
      | Sauce Labs Backpack     |
      | Sauce Labs Bike Light   |
      | Sauce Labs Bolt T-Shirt |
    Then the cart badge should not be displayed

  @inventory @positive @regression
  Scenario: Add and remove a single product from the cart
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I add "Sauce Labs Backpack" to the cart
    Then the cart badge should display "1"
    When I remove "Sauce Labs Backpack" from the cart
    Then the cart badge should not be displayed

  # 5. Negative access validation
  @inventory @negative @regression
  Scenario: Prevent unauthenticated access to inventory page
    Given I am not logged in
    When I navigate directly to the inventory page
    Then I should be redirected to the login page
    And the login page should be displayed
