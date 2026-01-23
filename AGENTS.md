# AGENTS.md

## Build/Lint/Test Commands

- **Build**: `dotnet build`
- **Run all tests**: `dotnet test` 
- **Run single test class**: `dotnet test --filter "FullyQualifiedName=Namespace.ClassName"`
- **Run specific test by trait**: `dotnet test --filter "Trait=SPEC0850"`
- **Run test with UAT filter**: `dotnet test --filter "Uat=01"`
- **Run tests in watch mode**: `dotnet watch test`
- **Linting**: Uses .NET's built-in analyzers and stylecop rules
- **Code formatting**: Follows Microsoft C# conventions, uses editorconfig

## Code Style Guidelines

### Imports
- Use global using directives for common namespaces (as seen in Usings.cs)
- Organize imports alphabetically
- Group related namespaces together

### Formatting
- Follow Microsoft's C# Coding Conventions
- 4 spaces for indentation (no tabs)
- Curly braces on new lines
- One statement per line
- Use var when type is obvious from right-hand side

### Types and Naming
- PascalCase for types, methods, properties
- camelCase for local variables and parameters
- Use descriptive names that explain intent
- Prefix interfaces with "I"
- Use async/await consistently for asynchronous operations

### Error Handling
- Use Guard Clauses (Ardalis.GuardClauses) for parameter validation
- Prefer specific exceptions over generic ones
- Handle errors gracefully with appropriate logging if available

### BDD Pattern
- Use `[Scenario]` attribute to annotate test classes
- Follow Given/When/Then pattern in tests
- Use `[Given]`, `[When]`, `[Then]` attributes for structured testing
- Apply traits using `SPEC`, `US`, `SC`, and `UAC` identifiers as per .cursorrules

### Testing Approach
- Tests follow the structure defined by Cursor rules:
  - Feature files in `USXX.{StoryName}/` folders with Gherkin syntax
  - Test files named `SCXX.{ScenarioName}.cs`
  - Each UAC has corresponding test methods with matching trait tags
- Use `[Fact]` and `[Theory]` attributes for tests
- Include proper `[Trait]` annotations to support filtering

### Additional Notes
- The framework supports filtering by specification identifiers using dotnet test --filter
- All tests must be fully implemented according to the feature files (1:1 mapping)
- Follow the folder structure defined in .cursorrules exactly