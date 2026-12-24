# Installation

Follow README.md for Windows/PowerShell, Linux/macOS, and Docker.
- Restore: dotnet restore BloomCare.sln
- Build: dotnet build BloomCare.sln
- Unit tests: dotnet test BloomCare.sln
- Run app only: dotnet run --project BloomCare.csproj
- URL from launch profile: http://localhost:5080
- Initial demo data is created only for an empty Development database.
- To reset demo: stop process and BACK UP any valuable data first. For a new database instead set BLOOMCARE_DB to a new path.
- For production, do not use demo accounts; configure TLS, secure admin password, persistent volume, data protection keys and backups.
