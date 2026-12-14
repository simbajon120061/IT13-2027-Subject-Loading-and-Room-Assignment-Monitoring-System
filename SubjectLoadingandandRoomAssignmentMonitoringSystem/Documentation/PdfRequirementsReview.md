# Additional requirements review - December 15, 2026

Reviewed all four pages of `Additional Guide from Voice Recording Dec 14, 2026.pdf` against the current checkout before implementing changes.

| Requirement | Existing behavior and resulting change |
| --- | --- |
| Academic term first | Terms already existed, but offerings defaulted to a term and listed all terms together. The offerings page now has an explicit term selector. New active offerings and scheduling writes require the current academic term. |
| Department and program filters | Department filtering already existed. Subjects now support an optional program association, a program filter, and a program editor field. A subject without a program remains shared within its department. New catalogs initially filter to a department. |
| Searchable dropdowns | The offering editor filters subjects by department/program and supports typing any part of a code, title, or keyword. Department, program, and room choices also support searching. Invalid typed selections are rejected. |
| Create and manage subjects | The current full-width catalog and Add/Edit subject popup are retained. Program selection was added to the popup, and program filtering was added to the catalog. |
| Units and hours | The current lecture/lab unit editor and its conversion of one lab unit to three contact hours are retained. Offerings accept multiple meeting blocks, including separate two-hour and one-hour meetings. |
| Offerings before faculty loading | Previously, faculty loading created a new class from the subject catalog. An offering can now own multiple scheduled blocks without a faculty member or room. Faculty loading assigns those existing blocks in place. Both Registrar and Admin loading paths use existing offerings. |
| Edit or cancel offerings | The editor supports adding, updating, and removing meeting blocks, changing enrollment, and choosing alternative rooms/times. Cancellation releases linked time slots while retaining offering and schedule history. |
| Faculty availability | Loading filters out offerings whose blocks overlap the selected instructor's existing timetable. Final confirmation checks the current data again. All blocks for one offering and section are assigned together. |
| Room availability | Existing room cards already disabled unavailable choices. Offering creation also filters rooms by capacity and time; final saves reject unknown/inactive rooms, capacity violations, and double-bookings. Laboratory requirements are checked when saving. |
| Timetable views | Existing weekly/master views were retained. Registrar timetables now support section, faculty, room, and subject views; display configured time intervals and open slots; and preserve Monday-Saturday headings while filling only the selected day. Timetable cells have no scrollbars. |
| Automatic conflict checks | New class creation previously stored conflicting rows with a Conflict status. Creation, edits, room reassignment, faculty loading, and publication now reject invalid assignments. Full weekday names, abbreviations, MWF, and TTh normalize consistently. Back-to-back meetings are allowed. Known different terms do not conflict. |
| Two validation layers | Choices are filtered before selection. Database writes revalidate while holding a database-scoped scheduling lock. Offering metadata and its schedule blocks are saved in one transaction. Room/faculty/section checks are mandatory; the corresponding old settings switches stay enabled. |
| Multi-block load totals | Units count once per subject and section, while contact hours count the actual meeting durations. Reporting, loading, and faculty summaries use the same grouping to avoid double-counting 2+1-hour subjects. |

## Existing data

The application upgrades the existing MySQL schema at startup. It adds optional program/offering references and allows faculty/room assignments to remain empty until assigned. Existing account, subject, room, offering, and schedule records are retained.

This checkout also uses split account-name fields and a majors catalog. They are preserved. For older installations that only have `Users.FullName`, startup adds the split-name fields, populates their first/last values for existing accounts, and retains the complete legacy name column. Middle names are not inferred. New accounts can be inserted after the upgrade without dropping legacy names.

Legacy schedules are linked only when subject, section, and any known academic term identify exactly one offering. Ambiguous legacy rows remain visible with their original values. Schedules without a known term are treated conservatively during conflict checks, rather than being assigned a guessed term. Existing conflicts remain available for review; they are not deleted or silently moved.

The existing MySQL tables are retained; no replacement database or demonstration-data import is required. Startup needs ALTER permissions for the additive upgrade. `MySqlSchema.sql` contains the updated definitions for a fresh database; the application applies upgrades and the offering foreign key to an existing database.

MySqlConnector's default TLS protocol selection was incompatible with this .NET Framework 4.8 runtime during testing. Connections now default to TLS 1.2, retain TLS, and honor an explicitly configured TLS version.

## Verification

Build with the existing solution and run `Tests/RunMySqlIntegration.ps1` using an empty disposable database named `slrams_test_...`, as described in `Database/README.md`. The runner executes the original integration suite followed by `Tests/RequirementsRegression.cs`.

The new checks cover the PDF's MWF/TTh room example; direct creation, capacity, inactive rooms, invalid days/times, campus hours, overlapping unsaved blocks, unassigned offerings, faculty filtering and final validation, publication, multi-block unit totals, cancellation, active-term prerequisites, calendar filters, offscreen page construction, and upgrade from the previous schema. Tests do not change the configured system database. Offscreen UI captures use generated test data and are written to a temporary folder.
