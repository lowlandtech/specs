# Infrastructure Scripts

This folder contains setup and configuration scripts for the LowlandTech.Specs project.

## Scripts

### setup-ncrunch.ps1
Configures NCrunch for running E2E tests locally.

**Usage:**
```powershell
.\infra\setup-ncrunch.ps1
```

**What it does:**
- Sets the `REPOSITORY_ROOT` environment variable
- Updates NCrunch project configuration
- Verifies the setup

**Documentation:** See [docs/ncrunch-setup.md](../docs/ncrunch-setup.md)

---

### setup-github-actions.ps1
Verifies GitHub Actions workflow configuration.

**Usage:**
```powershell
.\infra\setup-github-actions.ps1
```

**What it does:**
- Checks for workflow files in `.github/workflows/`
- Verifies git repository status
- Provides next steps for deployment

**Documentation:** See [docs/github-actions-setup.md](../docs/github-actions-setup.md)

---

## Related Configuration

- **NCrunch Configuration:**
  - `.ncrunch` (solution level)
  - `src/e2e/LowlandTech.Specs.ETE.Tests.ncrunchproject` (project level)

- **GitHub Actions:**
  - `.github/workflows/ci-cd.yml` (full CI/CD pipeline)
  - `.github/workflows/playwright-tests.yml` (E2E tests)

---

## Quick Start

After cloning the repository:

1. **For NCrunch users:**
   ```powershell
   .\infra\setup-ncrunch.ps1
   ```

2. **For GitHub Actions:**
   - Scripts run automatically on push/PR
   - To verify locally: `.\infra\setup-github-actions.ps1`

3. **For Playwright:**
   ```bash
   playwright install
   ```

---

## Troubleshooting

See the documentation in the `docs/` folder:
- [NCrunch Setup](../docs/ncrunch-setup.md)
- [Playwright Setup](../docs/playwright-setup.md)
- [GitHub Actions Setup](../docs/github-actions-setup.md)
