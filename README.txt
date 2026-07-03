=============================================
  BLOOD DONOR FINDER - SETUP GUIDE
  Works with .NET 10 + SQLite (No SQL Server needed)
=============================================

STEPS TO RUN:
1. Open BloodDonorFinder.csproj in Visual Studio
2. Wait for NuGet packages to restore (bottom status bar)
3. Open Tools > NuGet Package Manager > Package Manager Console
4. Run: Add-Migration InitialCreate
5. Run: Update-Database
6. Press F5

DEMO TIP FOR VIVA:
- Search Blood Group: AB-  City: Surat
- No exact match found → app shows COMPATIBLE donors instead
- This is the unique feature to explain!
=============================================
