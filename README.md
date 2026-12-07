# SeleniumBDDFramework

C# · .NET 8 · Selenium 4 · Reqnroll (BDD) · NUnit · ExtentReports · Serilog

## Run
```
dotnet restore
dotnet test                              # all tests
dotnet test --filter "Category=smoke"    # by tag
HEADLESS=true BROWSER=firefox dotnet test
```
In Visual Studio: open the .csproj/.sln, then Test > Test Explorer > Run All.
Install the **Reqnroll for Visual Studio** extension for Gherkin colouring and "Go to step definition".

Reports -> `Reports/`, screenshots -> `Reports/Screenshots/`, logs -> `Logs/`.
