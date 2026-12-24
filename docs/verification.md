# Verification performed before packaging
- SQLite schema smoke tests: 5 passed, 0 failed (`python tests/schema_smoke.py`).
- Packaged database: integrity_check = ok, foreign_key_check = no rows.
- Eight required SQLite tables exist; no real customer data or demo credentials stored in the packaged database.
- JSON and .csproj XML parsed successfully.
- Page pairs checked for all nine modules; JavaScript syntax checked with Node.
- .NET SDK and Docker are not installed in the packaging environment. C# / Razor compilation, xUnit tests, HTTP behavior, visual layout, and Docker image build have NOT been executed. Run the README commands on a machine with .NET 8 before deploying.
