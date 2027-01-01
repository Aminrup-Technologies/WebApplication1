# Employee picker

**Ticket:** CR-FY2627Q4-008  
**Status:** Source on `cr/008-employee-picker`. Shared control; first host is announcement Include/Exclude.

## Purpose

Any signed-in `webmaster.Master` page can attach a picker that finds employees by **FullName** or **WorkmanSL**, then writes the selected WorkmanSL values into a hidden or text field as CSV.

## Lookup

| Item | Value |
| --- | --- |
| Handler | `bussiness/production/employee_picker.ashx` |
| Auth | `AuthorizationService.IsAuthenticated`. Unsigned requests return HTTP 401 |
| Search | `GET ?q=` partial match on `tbl_Employee_Mustertable.WorkmanSL` or `FullName`, TOP 25 |
| Hydrate | `GET ?codes=` resolves a WorkmanSL CSV to names |
| Persist | Host field stays WorkmanSL CSV. No new table |

Host pages keep their own allow/deny. Announcement compose still requires `ANNOUNCEMENT_ADMIN`.

## Host markup

```html
<div class="emp-picker" data-employee-picker="multi" data-target="TargetClientId" data-placeholder="Search name or WorkmanSL"></div>
```

`webmaster.Master` loads `css/employee-picker.css` and `js/employee-picker.js`. The script fills chips from the target field and writes comma-separated WorkmanSL values back to that field.

## First host

`announce_edit.aspx` Include and Exclude use the picker. Targeting still stores `IncludeWorkmanCsv` / `ExcludeWorkmanCsv`.

## Related

- [announcements.md](announcements.md)
- [tbl_employee_mustertable.md](../database/tbl_employee_mustertable.md)
- [authorization-flow.md](../architecture/authorization-flow.md)
