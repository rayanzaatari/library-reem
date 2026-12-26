# Authorization & Antiforgery Matrix (W3-07 / Issue #21)

Roles tested: Anonymous, Member (authenticated user), Admin (`AppRoles.Admin`).
Legend: `Allowed`, `Redirect (Login)`, `403 Forbidden`, `N/A`.

| Route / Endpoint | Method | `[Authorize]` / Policy | Antiforgery Verified | Anonymous | Member | Admin | Notes |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `/Account/Login` | GET / POST | `[AllowAnonymous]` | Yes (`[ValidateAntiForgeryToken]`) | | | | |
| `/Account/Register` | GET / POST | `[AllowAnonymous]` | Yes (`[ValidateAntiForgeryToken]`) | | | | |
| `/Account/Logout` (POST) | POST | | Yes (`[ValidateAntiForgeryToken]`) | | | | |
| `/Account/AccessDenied` | GET | | N/A | | | | |
| `/Localization/SetLanguage` | POST | | Yes (`[ValidateAntiForgeryToken]`) | | | | |
| `/Privacy` | GET | | N/A | | | | |
| `/NotFound` | GET | | N/A | | | | |
