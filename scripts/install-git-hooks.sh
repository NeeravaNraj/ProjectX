#!/usr/bin/env bash
set -euo pipefail

root="$(git rev-parse --show-toplevel)"
mkdir -p "$root/.git/hooks"
install -m 755 "$root/.githooks/pre-commit" "$root/.git/hooks/pre-commit"
echo "Installed pre-commit hook -> .git/hooks/pre-commit"
