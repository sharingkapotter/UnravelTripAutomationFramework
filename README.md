# UnravelTrip Automation Framework

Professional BDD test automation framework built with **C# .NET 10**, **Playwright**, **Reqnroll**, **NUnit** and **RestSharp**.

## Tech Stack
| Tool | Purpose |
|------|---------|
| C# .NET 10 | Language & runtime |
| Microsoft Playwright | Browser UI automation |
| Reqnroll | BDD / Gherkin scenarios |
| NUnit | Test assertions & runner |
| RestSharp | API testing HTTP client |
| Newtonsoft.Json | JSON serialisation |

## Test Coverage
- ✅ 20 UI Tests — Home, Destinations, About Me, Automation Forms
- ✅ 6 API Tests — GET, POST, PUT, DELETE
- ✅ 26 Total Tests — All Passing

## How to Run
```bash
# Install Playwright browsers (first time only)
dotnet exec bin/Debug/net10.0/Microsoft.Playwright.dll install

# Run all tests
dotnet test

# Run only API tests (no browser)
dotnet test --filter Category=api
```

## Project Structure
```
├── ApiClients/       # RestSharp HTTP clients
├── ApiModels/        # JSON request/response models  
├── ApiTests/         # API feature files & steps
├── Configuration/    # Settings management
├── Drivers/          # Playwright browser driver
├── Features/         # BDD Gherkin feature files
├── Hooks/            # Test lifecycle hooks
├── Pages/            # Page Object Model classes
├── Steps/            # Step definitions
└── appsettings.json  # Test configuration
```