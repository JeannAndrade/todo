#!/bin/sh
# Aplica a migration do contexto  domínio.
# Idempotente: sem migrations pendentes, nada é alterado.
# Qualquer falha encerra o script com código diferente de zero (set -e).
set -eu

echo "[migrations] Aplicando migrations do TodoDbContext..."
/app/efbundle-todo
echo "[migrations] Concluído."
