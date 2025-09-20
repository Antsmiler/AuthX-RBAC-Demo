# AuthX RBAC Demo

A modern SPA authentication & authorization demo featuring:
- **Backend:** ASP.NET Core 8 API, ASP.NET Identity, EF Core (SQLite), external OAuth (Google, GitHub)
- **Frontend:** Angular 17+, route guards, role & policy-based UI, CSRF-safe cookie or JWT+refresh (configurable)
- **Security:** CORS, rate limiting, CSP, security headers, password policies, lockouts, optional 2FA, user-secrets, Key Vault placeholder
- **Features:**
  - Register/Login (local + external)
  - Roles (Admin, Manager, User) & policies (e.g., CanExport, Billing:Read)
  - Protected endpoints; Swagger OAuth2 button
  - User management (assign roles/claims)
  - Token rotation/revocation; device session list
  - Audit events (logins, role changes), GDPR export/delete
- **Testing:** xUnit integration, Playwright e2e, threat model checklist
- **CI/CD:** GitHub Actions (build/test, SAST, audit), Docker images, compose
- **Docs:** Architecture, flows, OWASP ASVS mapping, Postman collection, MIT license

## Architecture
![Architecture Diagram](docs/architecture.png)

## Quick Start
```sh
# Build & run with Docker Compose
# (Requires Docker Desktop)
docker compose up --build
```

- API: http://localhost:5000
- Web: http://localhost:4200

## Auth Flows
- Auth Code + PKCE for OAuth
- Cookie/JWT switch in config
- Strong password, lockout, 2FA (TOTP optional)

## Security
- Strict CORS, CSP, headers
- Rate limiting
- Token rotation & reuse detection (JWT mode)
- Dotnet user-secrets for local secrets
- Key Vault placeholder for production

## Testing
- xUnit integration tests: `dotnet test AuthX.Tests`
- Playwright e2e: `cd AuthX.Web && npx playwright test`

## Documentation
- [SECURITY.md](SECURITY.md): OWASP ASVS mapping
- [Threat Model](docs/threat-model.md): Checklist & mitigations
- [Postman Collection](docs/AuthX.postman_collection.json)

## License
MIT
