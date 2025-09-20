# GitHub repository settings for AuthX RBAC Demo

# Only push source code, configuration, documentation, and Dockerfiles
# Ignore build artifacts, dependencies, secrets, and local environment files

# .github/settings.yml (optional, for repo settings)

# To push only needed files, use the provided .gitignore. Example workflow:
# 1. git init
# 2. git add .
# 3. git commit -m "Initial commit"
# 4. git remote add origin <your-repo-url>
# 5. git push -u origin main

# The .gitignore ensures only source, config, and docs are tracked.
# Packages (node_modules, bin, obj, dist, .db, etc.) are excluded.
# Secrets and local settings are excluded.
# Docker images are not pushed; only Dockerfiles and compose files are tracked.
