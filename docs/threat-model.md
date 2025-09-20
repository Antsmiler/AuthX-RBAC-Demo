# Threat Model Checklist

## Key Threats & Mitigations

| Threat                        | Mitigation                                      |
|-------------------------------|-------------------------------------------------|
| Credential stuffing/brute force| Rate limiting, lockout, strong password policy  |
| CSRF                          | CSRF-safe cookie flows, JWT with refresh tokens  |
| Token theft/reuse             | Rotation, revocation, reuse detection            |
| Privilege escalation          | Role/policy gates, admin UI, audit events        |
| OAuth misconfiguration        | PKCE, strict redirect URIs, scopes               |
| Sensitive data exposure       | HTTPS, CSP, security headers, GDPR delete/export |
| Dependency vulnerabilities    | SAST, dependency audit, CI/CD                    |
| Secret leakage                | Dotnet user-secrets, Key Vault placeholder       |
| Session hijacking             | Device session list, token revocation            |
| Insecure CORS                 | Strict CORS config                               |

## Mapping to Code
- See `SECURITY.md` for ASVS mapping
- See `docs/AuthX.postman_collection.json` for API test coverage
- See `AuditController` for event logging
- See `GdprController` for export/delete
