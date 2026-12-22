# Testing a Blazor application with Playwright

A small Blazor Web App (upcoming baseball games that need umpires) and end-to-end tests written with [Playwright for .NET](https://playwright.dev/dotnet/) and xUnit v3. The tests cover what bUnit doesn't: the login, the JavaScript, the CSS and the navigation between pages.

Companion code for the blog post [Testing a Blazor application with Playwright](https://gabrielmongeon.ca/en/2027/03/testing-blazor-application-playwright/) ([version française](https://gabrielmongeon.ca/2027/03/tester-application-blazor-playwright/)), published on March 23, 2027. For component tests, see [blazor-bunit-testing](../blazor-bunit-testing).

## Project Structure

```
blazor-playwright-testing/
  Arbitres.Web/                  # Blazor Web App (net11.0, interactive server components)
    Components/Games/            # Game list and card, with buttons disabled during prerendering
    Components/Pages/Login.razor # Cookie login with a demo password
    GameService.cs               # Games kept in memory
  Arbitres.Web.EndToEndTests/    # xUnit v3 + Playwright
    AppFixture.cs                # Starts the application on a free port with WebApplicationFactory
    AppTest.cs                   # Base class: base address and trace of failed tests
    GameTests.cs                 # Complete scenario with the login, and the copy-link button
    AccessibilityTests.cs        # axe-core in light and dark mode
```

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- [PowerShell](https://learn.microsoft.com/powershell/scripting/install/installing-powershell), to install the browser

## Running the tests

```bash
dotnet build
pwsh Arbitres.Web.EndToEndTests/bin/Debug/net11.0/playwright.ps1 install chromium
dotnet test --no-build
```

The browser is only installed once for each version of Playwright. To see it during the tests, set the `HEADED` environment variable to `1`.

When a test fails, its trace is saved in `Arbitres.Web.EndToEndTests/bin/Debug/net11.0/traces`. Open it with `playwright.ps1 show-trace <file>`.

To test a site that is already running, set the `BASE_URL` environment variable to its address. `Un_arbitre_se_connecte_et_se_propose` changes the data, so it only passes once for each start of the application.

## Running the app

```bash
dotnet run --project Arbitres.Web
```

Any name works with the password `demo`.

## GitHub Actions

[`blazor-playwright-testing.yml`](../../../.github/workflows/blazor-playwright-testing.yml) runs these tests on every pull request that changes this folder.
