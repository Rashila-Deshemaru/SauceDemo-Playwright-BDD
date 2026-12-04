# SauceDemo Playwright BDD Automation Framework

UI test automation framework for [SauceDemo](https://www.saucedemo.com/) using C#, Microsoft Playwright, Reqnroll BDD and NUnit.

## Technology Stack

- C#
- .NET 10
- Microsoft Playwright
- Reqnroll (BDD)
- NUnit
- Page Object Model (POM)
- Gherkin feature files

## Project Structure

```text
SauceDemo.Tests/
├── Features/
│   ├── Login.feature
│   ├── Inventory.feature
│   ├── Cart.feature
│   ├── Checkout.feature
│   └── EndToEnd.feature
├── Pages/
│   ├── BasePage.cs
│   ├── LoginPage.cs
│   ├── InventoryPage.cs
│   ├── CartPage.cs
│   └── CheckoutPage.cs
├── StepDefinitions/
│   ├── LoginSteps.cs
│   ├── InventorySteps.cs
│   ├── CartSteps.cs
│   └── CheckoutSteps.cs
├── Support/
│   ├── Hooks.cs
│   └── PlaywrightContext.cs
├── .gitignore
├── reqnroll.json
├── README.md
└── SauceDemo.Tests.csproj
```

## Prerequisites

Install the following before running the tests:

1. Git
2. .NET 10 SDK
3. Visual Studio Code (recommended)
4. C# Dev Kit or C# extension for VS Code
5. PowerShell (required to run the generated Playwright installation script)

## Clone the Repository

```bash
git clone https://github.com/Rashila-Deshemaru/SauceDemo-Playwright-BDD.git
cd SauceDemo-Playwright-BDD
```

## Restore Dependencies

```bash
dotnet restore
```

## Build the Project

```bash
dotnet build
```

## Install Playwright Chromium

After building the project, install the Chromium browser.

### Linux

```bash
pwsh bin/Debug/net10.0/playwright.ps1 install chromium
```

### Windows PowerShell

```powershell
.\bin\Debug\net10.0\playwright.ps1 install chromium
```

## Run Tests

Run all tests:

```bash
dotnet test
```

Run tests by feature tag:

```bash
dotnet test --filter "TestCategory=login"
dotnet test --filter "TestCategory=inventory"
dotnet test --filter "TestCategory=cart"
dotnet test --filter "TestCategory=checkout"
dotnet test --filter "TestCategory=e2e"
```

Run positive and negative scenarios:

```bash
dotnet test --filter "TestCategory=positive"
dotnet test --filter "TestCategory=negative"
```

Run an individual test by name:

```bash
dotnet test --filter "Name~CompleteASuccessfulPurchase"
```

## Test Coverage

### Login
- Successful login
- Invalid credentials
- Required-field validation
- Login form validation

### Inventory
- Inventory page validation
- Validation of all product details, including names, descriptions, prices and images
- Product sorting (A–Z, Z–A, price low-to-high and high-to-low)
- Add and remove individual products
- Add and remove multiple products
- Product menu validation
- Direct inventory page access without authentication

### Cart
- Cart page validation
- Product details in cart
- Single and multiple product handling
- Remove products
- Continue shopping
- Checkout navigation

### Checkout
- Checkout information validation
- Order overview and product validation
- Order summary validation
- Item total, tax and final total calculation
- Empty-cart checkout behaviour
- Successful order completion
- Navigation and cancellation
- Order confirmation PDF download and validation

### End-to-End
- Successful purchase journey
- Invalid login recovery
- Empty-cart checkout
- Sorting before product selection
- Checkout validation and recovery
- Successful order confirmation
- Order confirmation PDF download

## Framework Design

The framework follows the Page Object Model (POM).

- **Features:** Gherkin scenarios describing application behaviour.
- **Pages:** Page classes containing locators and reusable UI actions.
- **StepDefinitions:** Connect Gherkin steps to page methods.
- **Support:** Browser setup, teardown and shared Playwright context.
- **reqnroll.json:** Configures Reqnroll test execution and HTML reporting.

Each scenario uses a fresh browser context through the Reqnroll hooks.

### HTML Test Reporting

The framework uses Reqnroll's HTML formatter to generate an execution report.

The report provides details of test execution, including scenario results and step-level outcomes.

The report output is configured in `reqnroll.json` and generated as:

```text
reqnroll-report.html
```

## Application Under Test

https://www.saucedemo.com/

Test account:

- Username: `standard_user`
- Password: `secret_sauce`

## Author

Rashila Deshemaru