# Configuration keys (operations)

**Status:** Verified against `WebApplication1/Web.config.example`. Production `Web.config` is gitignored.

## Security-relevant

| Key | Role |
| --- | --- |
| `SwitchUserAuthorizedUsers` | CSV of `WorkmanSL` for Switch User **fallback** (with Admin) |
| `SwitchUserAuthorizedTargets` | Optional Switch target CSV; empty or `*` = any Active |
| `AttachManpowerRegionExemptUsers` | CSV of `WorkmanSL` for `attach_manpower`: grants `LEGACY_ATTACH_MANPOWER` via config **and** skips ExactRegionMatch (JOBID-only). Hardcoded J8/A84/K208/N21 keep feature access without region exemption unless listed here. |
| `PayrollAuthorizedUsers` | CSV for payroll overlay fallbacks |
| `RegionLockerAuthorizedUsers` | CSV of `WorkmanSL` who see the top-bar state/region/company locker. Empty hides it. Does not grant `EXPORT_PAYROLL`. |
| `AnnouncementAuthorizedUsers` | CSV of `WorkmanSL` for `ANNOUNCEMENT_ADMIN` when the operator is not Admin. Example `J1`. Admin still passes `CanAccess`. |
| `SmtpUser`, `SmtpPass` | Email (MFA OTP, notifications). Host for helpdesk is **hardcoded** `smtp.zoho.in:587` in `HelpdeskCalls.cs` |
| `Msg91AuthKey`, `Msg91IntegratedNumber`, `Msg91MfaTemplateName`, `Msg91WhatsAppNamespace`, `Msg91WhatsAppLanguage` | WhatsApp OTP |
| `SupersetPassword` | Embedded dashboards; URL hardcoded on overview pages |
| `DefaultPasswordPrefix` | Password reset prefix (`ATS@` in example) |
| `AutoLogoutTimeoutMinutes`, `AutoLogoutRedirectUrl` | Idle UI logout |
| `sessionState timeout` | InProc Session minutes (`20` in example) |

## MFA is not an AppSetting

Per-employee `MFAEnabled` / `MFAMethod` on `tbl_Employee_Mustertable`. There is **no** `MfaEnabled` / `MfaBypassUsers` key in `Web.config.example`.

## JOB / payroll tunables

`TimeThresholdHours`, `PunchOutDurationMinutes`, `F17_GrossBreaker` and `F17_GrossBreaker_*` site keys.

Connection string `DbConn` lives in gitignored `connections.config`. Secrets file: `appsettings.secrets.config`.

Full dump: [appendix/configuration.md](../appendix/configuration.md).
