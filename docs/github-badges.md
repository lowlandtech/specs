# GitHub Actions Status Badges

Add these to your README.md to show workflow status:

## For Main README.md

Add at the top of your README.md:

```markdown
# LowlandTech.Specs

[![CI/CD Pipeline](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml)
[![Playwright E2E Tests](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/playwright-tests.yml/badge.svg)](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/playwright-tests.yml)
[![NuGet](https://img.shields.io/nuget/v/LowlandTech.TinyTools.svg)](https://www.nuget.org/packages/LowlandTech.TinyTools/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

> A BDD (Behavior-Driven Development) testing framework with executable specifications integrated with xUnit v3.
```

**Don't forget to replace `YOUR_USERNAME` with your GitHub username!**

---

## Compact Version

```markdown
[![Build](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml) [![E2E](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/playwright-tests.yml/badge.svg)](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/playwright-tests.yml) [![NuGet](https://img.shields.io/nuget/v/LowlandTech.TinyTools.svg)](https://www.nuget.org/packages/LowlandTech.TinyTools/)
```

---

## With Branch-Specific Badges

Show status for specific branches:

```markdown
### Main Branch
![Main](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml/badge.svg?branch=main)

### Develop Branch
![Develop](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml/badge.svg?branch=develop)
```

---

## Custom Styling

### Flat Style
```markdown
[![CI/CD](https://img.shields.io/github/actions/workflow/status/YOUR_USERNAME/lowlandtech.specs/ci-cd.yml?style=flat&label=CI%2FCD)](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml)
```

### Flat-Square Style
```markdown
[![CI/CD](https://img.shields.io/github/actions/workflow/status/YOUR_USERNAME/lowlandtech.specs/ci-cd.yml?style=flat-square&label=CI%2FCD)](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml)
```

### For the Badge Style
```markdown
[![CI/CD](https://img.shields.io/github/actions/workflow/status/YOUR_USERNAME/lowlandtech.specs/ci-cd.yml?style=for-the-badge&label=CI%2FCD)](https://github.com/YOUR_USERNAME/lowlandtech.specs/actions/workflows/ci-cd.yml)
```

---

## Additional Useful Badges

### Code Coverage
```markdown
[![codecov](https://codecov.io/gh/YOUR_USERNAME/lowlandtech.specs/branch/main/graph/badge.svg)](https://codecov.io/gh/YOUR_USERNAME/lowlandtech.specs)
```

### .NET Version
```markdown
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010-512BD4)](https://dotnet.microsoft.com/)
```

### Last Commit
```markdown
[![Last Commit](https://img.shields.io/github/last-commit/YOUR_USERNAME/lowlandtech.specs)](https://github.com/YOUR_USERNAME/lowlandtech.specs/commits/main)
```

### Issues
```markdown
[![Issues](https://img.shields.io/github/issues/YOUR_USERNAME/lowlandtech.specs)](https://github.com/YOUR_USERNAME/lowlandtech.specs/issues)
```

### Pull Requests
```markdown
[![PRs](https://img.shields.io/github/issues-pr/YOUR_USERNAME/lowlandtech.specs)](https://github.com/YOUR_USERNAME/lowlandtech.specs/pulls)
```

---

## Complete Example README Header

```markdown
# LowlandTech.Specs

[![CI/CD Pipeline](https://github.com/lowlandtech/specs/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/lowlandtech/specs/actions/workflows/ci-cd.yml)
[![Playwright E2E](https://github.com/lowlandtech/specs/actions/workflows/playwright-tests.yml/badge.svg)](https://github.com/lowlandtech/specs/actions/workflows/playwright-tests.yml)
[![NuGet](https://img.shields.io/nuget/v/LowlandTech.TinyTools.svg)](https://www.nuget.org/packages/LowlandTech.TinyTools/)
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![codecov](https://codecov.io/gh/lowlandtech/specs/branch/main/graph/badge.svg)](https://codecov.io/gh/lowlandtech/specs)

> A modern BDD (Behavior-Driven Development) testing framework with executable specifications, auto-execution capabilities, and seamless xUnit v3 integration.

## Features

- ? **Gherkin-style Scenarios**: Write tests using Given/When/Then patterns
- ? **Auto-Execution**: Optional auto-apply for preconditions and validations  
- ? **xUnit v3 Integration**: Seamlessly runs with `dotnet test`
- ? **Trait Support**: Filter tests by UAT identifiers
- ? **Valid Gherkin Output**: `ToString()` produces readable specifications
- ? **Blazor UI**: Visual specification browser with live test execution

## Quick Start

\```bash
dotnet add package LowlandTech.TinyTools
\```

[... rest of your README ...]
```

---

## Shields.io Custom Badges

Create custom badges at https://shields.io/

Example:
```markdown
![Tests](https://img.shields.io/badge/tests-51%20passing-brightgreen)
![Coverage](https://img.shields.io/badge/coverage-95%25-brightgreen)
```

---

## Dynamic Badges

These update automatically based on your repository:

```markdown
<!-- Download count -->
![Downloads](https://img.shields.io/nuget/dt/LowlandTech.TinyTools)

<!-- Contributors -->
![Contributors](https://img.shields.io/github/contributors/YOUR_USERNAME/lowlandtech.specs)

<!-- Stars -->
![Stars](https://img.shields.io/github/stars/YOUR_USERNAME/lowlandtech.specs?style=social)

<!-- Forks -->
![Forks](https://img.shields.io/github/forks/YOUR_USERNAME/lowlandtech.specs?style=social)
```
