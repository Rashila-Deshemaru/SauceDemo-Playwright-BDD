
Feature: SauceDemo Login

  # 1. Page verification
  @login @positive @smoke
  Scenario: Verify login page is displayed
    Given I open the SauceDemo login page
    Then the page title should be "Swag Labs"
    And the login form should be displayed

  # 2. Successful login
  @login @positive @smoke
  Scenario: Login successfully with valid credentials
    Given I open the SauceDemo login page
    When I login with username "standard_user" and password "secret_sauce"
    Then I should be redirected to the inventory page
    And the inventory page should be displayed

  # 3. Negative login validation
  @login @negative @regression
  Scenario Outline: Verify login fails with invalid credentials
    Given I open the SauceDemo login page
    When I login with username "<username>" and password "<password>"
    Then the login error message should be "<expectedMessage>"

    Examples:
      | username        | password       | expectedMessage                                                        |
      | wrong_user      | secret_sauce   | Epic sadface: Username and password do not match any user in this service |
      | standard_user   | wrong_password | Epic sadface: Username and password do not match any user in this service |
      | locked_out_user | secret_sauce   | Epic sadface: Sorry, this user has been locked out.                    |
      |                 | secret_sauce   | Epic sadface: Username is required                                     |
      | standard_user   |                | Epic sadface: Password is required                                     |

@login @positive @regression
Scenario: Successfully log out of the application
    Given I am logged in as "standard_user" with password "secret_sauce"
    When I log out of the application
    Then the login form should be displayed