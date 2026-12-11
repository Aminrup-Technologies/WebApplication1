# SR-2026Q4-017 — iTop email templates enriched per lifecycle step

**Date:** 2026-12-11  
**Instance:** support.aminruptechnologies.co.in  

## Goal

Ensure each UserRequest notification carries step-appropriate, data-rich fields (org, caller, team, agent, priority/urgency, service family/service/subcategory, dates, description/solution as relevant).

## Shared detail block (all step emails)

- Ticket No (`ref`), Title, Status  
- Priority, Urgency  
- Organization, Caller, Team, Agent  
- Service Family, Service, Service Subcategory  
- Created (`start_date`)  

Plus step-specific fields:

| Step | Extra fields |
| --- | --- |
| Create / Assign / Reassign | Description |
| Pending | Pending reason + Description |
| Resolve | Resolution code + Solution (+ original description on caller) |
| Close | Resolution code + Solution + Close date |

## Actions updated

| Id | Name | Role |
| --- | --- | --- |
| 2 | New Ticket Notification - Caller | Create → caller |
| 6 | New Ticket Notification - Team | Create → service contacts |
| 3 | Ticket Assigned - Agent (renamed from typo) | Assign → agent |
| 8 | Email to Caller on Assignment | Assign → caller |
| 10 | Ticket Reassignment Notification | Reassign → caller |
| 11 | Ticket Reassignment - Agent | Reassign → agent |
| 12 / 13 | Ticket Pending - Caller / Agent | Pending |
| 4 / 5 / 16 | Ticket Resolved - Caller / Team / Agent | Resolve |
| 14 / 15 | Ticket Closed - Caller / Agent | Close (human only; agents do not auto-close) |

## Prove-out

**R-000329** — create + assign Sent events expanded title, **AS-Application Support**, and **Service Request (SR)** subcategory with no leftover `$this` placeholders.

## Note

Agents still **stop at Resolved** (SR-014). Closed templates are enriched for human closes only.
