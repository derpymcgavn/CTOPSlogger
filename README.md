# CTOPSlogger

WinForms application for cremation ticket and operations log management (.NET Framework 4.8).

## Features
- Ticket entry (donor, cremation, processing, labeling data)
- Operations log with start/complete times, operator, sequence, specimen ID (ID Disc), weight, notes
- Stacked Name + Specimen ID input in Ops tab
- Search across tickets and ops with export to CSV
- CSV import/export for tickets and operations
- Printing:
  - Individual ticket
  - Full operations log (landscape)
  - Operations log filtered by a selected day (landscape)
- User management (admin only): create, activate/deactivate, role toggle, password reset, permissions editing
- Permission model (basic, cremation, finalize, ops edit, print/export)
- Autosave (periodic CSV snapshots to avoid data loss)
- Configurable internal vs external SQL mode (UI placeholder for future persistence backend)

## Requirements
- Windows with .NET Framework 4.8 Developer Pack
- Visual Studio 2019 or later (Windows Forms desktop workload)

## Build & Run
1. Open `CTOPSlogger.sln` in Visual Studio.
2. Build (Ctrl+Shift+B) – no external NuGet packages required.
3. Run (F5). On first launch you will be prompted to create an initial admin account.

## Usage Notes
- Date format: `MM/dd/yyyy`
- DateTime format: `MM/dd/yyyy HH:mm`
- Time format: `HH:mm`
- Autosave files: `exports/autosave/`
- Manual CSV exports: `exports/`
- Double?click a grid row to edit (if you have permission).
- Hold Ctrl during startup (admin) for optional user store reset prompt.

## Permissions
| Key | Description |
|-----|-------------|
| TICKET_BASIC | Create / basic ticket data |
| TICKET_CREMA | Enter cremation times / retort info |
| TICKET_FINAL | Finalize ticket & labeling fields |
| OPS_EDIT | Edit operations log rows |
| PRINT | Print and export data |

## Printing
Operations log pages print in landscape with column headers sized for typical A4/Letter width. Daily log print filters rows by the chosen date.

## Data Persistence
Currently relies on lightweight local file storage and an in-app user store. The database configuration panel allows selecting an external SQL mode for future expansion but no external persistence is implemented yet.

## Contributing
1. Fork the repository
2. Create a feature branch
3. Commit changes with clear messages
4. Open a pull request

## License
(Add a license here, e.g. MIT.)

## Disclaimer
Data is stored locally. Ensure you maintain backups and comply with any regulatory requirements for sensitive information.