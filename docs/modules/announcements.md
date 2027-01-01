# Announcements and surveys

**Ticket:** CR-FY2627Q4-007 · child preview **CR-FY2627Q4-009** · compose children **SR-FY2627Q4-046** to **SR-FY2627Q4-050**  
**Status:** Source on `cr/007-announcement-survey`. Tables exist only after [scripts/create_announce_module.sql](../../scripts/create_announce_module.sql) is applied.

## Purpose

Admin or a CSV-listed operator publishes announcements and surveys. Recipients see live items on `webmaster.Master`. Admin configures the required response: On duty / Immediate, Remind me later, and Acknowledged.

## Pages

| Page | Who |
| --- | --- |
| `announce_admin.aspx` | Campaign list, start, close. `ANNOUNCEMENT_ADMIN` |
| `announce_edit.aspx` | Compose, rich text with font size on selected message text, image upload / replace / delete, targeting, date-time pickers for Start On and Close On, required response. Allowed sizes are 12, 14, 18, 22, and 28 px and are kept by Preview. Survey questions are cards: Text, Multiline, MCQ, Multi choice, Yes/No. **Preview** lists matching employees and shows the recipient announcement or survey prompt without marking anyone seen |
| `announce_results.aspx` | Reach, responses, survey answers, CSV |
| `announce_inbox.aspx` | History for Session `WORKMAN` |

Compose splits Campaign, Message, Response and schedule, Audience, Survey questions, and Publish into separate panels. Admin, inbox, and results use the same panel chrome. Recipient prompt on `webmaster.Master` uses a header, body, and action footer. Styles: `bussiness/production/css/announce.css`.

## Access

`AuthorizationFeatureCodes.AnnouncementAdmin` is `ANNOUNCEMENT_ADMIN`. `CanAccess` allows `USERTYPE` Admin, overlay grant, or `AnnouncementAuthorizedUsers` CSV. Initial CSV value is `J1`. Pages do not compare `WORKMAN` locally.

## Targeting

One rule per campaign. Filters combine. Supported fields: Active, Online (`LoginStatus=1` and `LastLogin` within `AutoLogoutTimeoutMinutes`), `WorkState`, `WorkRegion`, `WorkCompany`, `User_RoleType`, `SkillCategory`, `SkillDesignation`, include/exclude `WorkmanSL`. Compose Include and Exclude use the shared [employee picker](employee-picker.md): search by name or WorkmanSL, then store the selected WorkmanSL CSV.

## Schedule

`StartOn` / `CloseOn` use a date-time picker and still store `yyyy-MM-dd HH:mm`. Due campaigns move to Live or Closed on page load. No new Windows service in this ticket.

## Survey questions

Compose stores `tbl_announce_question.QuestionType` as `TextLine` (single line), `Multiline`, `Single` (MCQ), `Multi`, or `YesNo`. Older rows stored as `Text` still render as multiline until the campaign is saved again; compose then loads them as Multiline.

## Related

- [authorization-flow.md](../architecture/authorization-flow.md)
- [config-keys.md](../administration/config-keys.md)
- [tbl_announce.md](../database/tbl_announce.md)
- [master-pages.md](../architecture/master-pages.md)
