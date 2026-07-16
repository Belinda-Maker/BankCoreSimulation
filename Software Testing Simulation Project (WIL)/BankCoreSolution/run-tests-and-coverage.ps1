param()

Write-Host "Running tests with code coverage (please have reportgenerator installed)"
dotnet test --collect:"XPlat Code Coverage"
if ($LASTEXITCODE -ne 0) { Write-Error "dotnet test failed"; exit $LASTEXITCODE }

Write-Host "Generating report (searching for coverage.cobertura.xml)"
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"BankCore.TestDocs/Coverage/report" -reporttypes:Html

Write-Host "Report generated at BankCore.TestDocs/Coverage/report"
