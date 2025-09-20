# SECURITY.md

## OWASP ASVS Coverage
This project implements key controls from the [OWASP Application Security Verification Standard (ASVS)](https://owasp.org/www-project-application-security-verification-standard/):

- **V1 Architecture, Design & Threat Modeling**
  - Threat model documented in `docs/threat-model.md`
- **V2 Authentication**
  - Multi-factor (TOTP optional), strong password, lockout, OAuth2
- **V3 Session Management**
  - Token rotation, revocation, device session list
- **V4 Access Control**
  - Role & policy-based gates, protected endpoints
- **V7 Error Handling & Logging**
  - Audit events for logins, role changes
- **V9 Communications**
  - HTTPS enforced, strict CORS, CSP, security headers
- **V10 Configuration**
  - Dotnet user-secrets, Key Vault placeholder
- **V11 API Security**
  - Swagger OAuth2, CSRF-safe flows

## Hardening Guidelines
- Use strong password policies and lockouts
- Enable 2FA (TOTP) for sensitive accounts
- Rotate and revoke tokens on suspicious activity
- Enforce strict CORS, CSP, and security headers
- Use rate limiting to prevent brute force
- Store secrets securely (user-secrets, Key Vault)
- Regularly audit dependencies and run SAST

## References
- [OWASP ASVS](https://owasp.org/www-project-application-security-verification-standard/)
- [OWASP Cheat Sheet Series](https://cheatsheetseries.owasp.org/)
