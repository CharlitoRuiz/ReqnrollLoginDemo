Feature: Login

  Scenario Outline: User attempts to login
    Given I am on the login page
    When I login with username "<username>" and password "<password>"
    Then I should see "<message>"

    Examples:
      | username   | password              | message                             |
      | tomsmith   | SuperSecretPassword!  | You logged into a secure area!      |
      | carlos     | wrongpass             | Your username is invalid!           |