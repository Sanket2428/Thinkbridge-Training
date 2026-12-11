# Day 4 - Quotes Platform CI

This folder contains the submission materials for the GitHub Actions CI assignment.

## Contents

- `.github/workflows/ci.yml` - Submission copy of the active CI workflow.
- `Documentation/CI-Pipeline-Setup.md` - Setup and coverage-gate documentation.
- `Screenshots/` - Screenshots of the successful CI run and evidence.
- `Reports/` - Generated test and coverage reports.

The active GitHub Actions workflow is maintained at the repository root:
`.github/workflows/ci.yml`.

## CI Behavior

The workflow runs on pushes to any branch and pull requests targeting `main`. It restores and builds the solution, runs tests serially, collects TRX and Cobertura coverage, generates coverage reports, uploads artifacts, and fails when application line coverage is below 70%.

## Local Validation
**Note:** These are local validation results. The hosted GitHub Actions
run must also complete successfully before final submission.

Run these commands from the repository root, where `QuotesPlatform.slnx` is located.

```powershell
dotnet restore .\QuotesPlatform.slnx
dotnet build .\QuotesPlatform.slnx --configuration Release --no-restore
dotnet test .\QuotesPlatform.slnx --configuration Release --no-build -m:1 --collect:"XPlat Code Coverage"
```

Latest local result:

- Unit tests: 70 passed
- API tests: 60 passed
- Integration tests: 24 passed
- Total: 154 passed
- Unfiltered coverage: 54.30%
- Application coverage: 93.18%

## Required Branch Protection

Configure `main` in GitHub branch protection to require the `Build, Test and Coverage` status check before merging.
