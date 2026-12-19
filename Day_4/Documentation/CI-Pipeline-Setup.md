# CI Pipeline Setup

## Workflow

The submission workflow is in `Day_4/.github/workflows/ci.yml`. It runs:

- On every push to any branch.
- On pull requests targeting `main`.

## Pipeline Steps

1. Check out the repository.
2. Install .NET 10.
3. Restore `QuotesPlatform.slnx`.
4. Build the solution in Release mode.
5. Run all test projects serially.
6. Collect TRX test results and XPlat Cobertura coverage.
7. Generate unfiltered and application-focused coverage reports.
8. Fail when application line coverage is below 70%.
9. Upload test results and coverage reports as artifacts.

## Coverage Scope

The 70% gate uses application coverage. Generated source, EF Core migrations, model snapshots, design-time classes, and framework-generated classes are excluded. Application repositories, endpoints, services, domain models, infrastructure, middleware, and data context code remain in scope.

Both the unfiltered and filtered reports are retained so the filtering policy is auditable.

## Branch Protection

In GitHub repository settings:

1. Open **Settings > Branches**.
2. Create or edit a protection rule for `main`.
3. Enable **Require status checks to pass before merging**.
4. Require the `Build, Test and Coverage` status check.
5. Optionally enable **Require branches to be up to date before merging**.

This makes a red CI result block merging.

## Submission Evidence

Place or add:

- `Screenshots/ci-success.png` for the successful workflow run.
- `Screenshots/test-results.png` for test counts.
- `Screenshots/coverage-report.png` for the 70% coverage gate and report.
- Generated report files in `Reports/`.
