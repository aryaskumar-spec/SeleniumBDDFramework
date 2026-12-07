# Copilot instructions for SeleniumBDDFramework

- Language/stack: C# 12, .NET 8, Selenium WebDriver 4, Reqnroll (Gherkin BDD) with NUnit.
- Architecture: Page Object Model. Locators live ONLY in `Pages/`. Step definitions in `StepDefinitions/` must call page methods and never use `By` locators directly.
- Never use `Thread.Sleep` or implicit waits. Use `WaitHelper` (explicit waits).
- Read configuration through `ConfigurationReader.Settings`; never hard-code URLs, browsers or credentials.
- Test data comes from `TestData/*.json` through `TestDataReader`.
- Step definitions: one class per feature, constructor-inject `IWebDriver`, use Reqnroll `{string}` / `{int}` parameters and NUnit `Assert.That(...)`.
- Locator preference: Id > data-test attribute > CSS selector > XPath (last resort).
- Page classes: private `static readonly By` fields, public methods named for user intent (e.g. `Login`, `AddToCart`).
- Feature files: declarative Gherkin, use Background for repeated Givens and Scenario Outline for data-driven cases.
