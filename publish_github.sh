#!/usr/bin/env bash
set -euo pipefail

REPO_NAME="Bones_official"
REPO_DESCRIPTION="Public open-source repository for Bones, a Windows-first Unreal Engine 5 open-world monster collector with three switchable protagonists."

git init
git branch -m main
git add .
git commit -m "chore: initialize public bones repository"
gh repo create "${REPO_NAME}" \
  --public \
  --source . \
  --remote origin \
  --push \
  --description "${REPO_DESCRIPTION}"
