# TS-001 – Latest Alert Dashboard

## Status

In Progress

## Feature

Display the most recently recorded security alert on the BlueGate dashboard.

## Objective

Verify that BlueGate retrieves the newest alert from SQLite through the repository and service layers and presents the correct information on the dashboard.

## Components Under Test

- AlertRepository
- HealthStatusProvider
- HealthStatus
- IndexModel
- Index.cshtml
- SQLite alert database

## Preconditions

- BlueGate solution builds successfully.
- Sysmon is installed and operational.
- BlueGate can read Sysmon events.
- The SQLite database has been initialised.
- The BlueGate Server dashboard can be opened.
- PowerShell network activity can be used to generate test alerts.

## Test Environment

| Item | Value |
|---|---|
| Operating system | Windows |
| .NET version | .NET 8 |
| Database | SQLite |
| Telemetry source | Sysmon |
| Browser | Firefox |
| Test date | 2026-07-25 |
| Tester | RP |

## Test Cases

| ID | Test | Procedure | Expected Result | Result |
|---|---|---|---|:---:|
| TS-001-01 | Solution builds | ... | Build completes without errors | ☑ |
| TS-001-02 | Dashboard loads | Start BlueGate Server and open the dashboard | Dashboard loads without an exception | ☐ |
| TS-001-03 | Empty database behaviour | Run the dashboard with no alert records present | Dashboard displays `No alerts available` | ☐ |
| TS-001-04 | First alert stored | Generate qualifying PowerShell network activity | A new alert is written to SQLite | ☐ |
| TS-001-05 | Latest alert displayed | Refresh the dashboard after generating the alert | The generated alert appears in the Latest Alert section | ☐ |
| TS-001-06 | Alert fields correct | Compare the dashboard values with the stored alert | Rule, severity, timestamp and displayed summary values match | ☐ |
| TS-001-07 | Alert count correct | Compare dashboard count with the number of database records | Dashboard alert count matches SQLite | ☐ |
| TS-001-08 | Newer alert replaces previous | Generate a second qualifying alert and refresh the dashboard | The second alert is displayed as the latest alert | ☐ |
| TS-001-09 | Previous alert retained | Inspect the database after generating the second alert | The earlier alert remains stored | ☐ |
| TS-001-10 | No application errors | Review Server and Agent console output | No unhandled exceptions occur | ☐ |

## Architecture Validation

| Check | Expected Result | Result |
|---|---|:---:|
| Dashboard does not access SQLite directly | Data is obtained through the service layer | ☐ |
| HealthStatusProvider uses IAlertRepository | Repository abstraction is preserved | ☐ |
| HealthStatus transports LatestAlert | Latest alert reaches the PageModel through the shared model | ☐ |
| Shared alert model is in BlueGate.Common | No Common-to-Server dependency exists | ☐ |

## Regression Checks

| Check | Expected Result | Result |
|---|---|:---:|
| Existing monitoring still operates | Sysmon events continue to be processed | ☐ |
| Existing alerts still save | Repository persistence remains functional | ☐ |
| Health indicators still display | Monitoring, database and Sysmon status remain visible | ☐ |
| Alert count still displays | Existing dashboard count behaviour is unchanged | ☐ |

## Final Result

- [ ] PASS
- [ ] FAIL
- [ ] PASS WITH OBSERVATIONS

## Observations

Add any unexpected behaviour, UI issues, console messages or test limitations here.

## Evidence

Record supporting evidence where appropriate:

- Screenshot names
- Relevant database query output
- Console output
- Git commit
- Date and time tested

## Definition of Done

- [ ] Code complete
- [ ] Documentation complete
- [ ] All required tests passed
- [ ] Test evidence recorded
- [ ] Git commit completed

## Related Documents

- ADR: ADR-015
- Journal: 2026-07-25
- Architecture Guide: Dashboard Data Flow
- Source Files:
  - AlertRepository.cs
  - HealthStatusProvider.cs
  - HealthStatus.cs
  - IndexModel.cs
  - Index.cshtml