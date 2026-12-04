#!/usr/bin/env bash
# Gera os 6 hashes BCrypt da senha demo (lida de SENHA_DEMO, nunca versionada).
# Uso: SENHA_DEMO="<sua-senha-demo-local>" bash tools/gerar-hashes-senha-demo.sh
# A saída traz um UPDATE por usuário do seed — ver "Trocar a senha demo" no README.
# NÃO commite a saída: cole os hashes no db/seed.sql (ou rode os UPDATEs no psql)
# e apague o terminal depois.
set -euo pipefail

if [ -z "${SENHA_DEMO:-}" ]; then
  echo "SENHA_DEMO não definida: exporte SENHA_DEMO no ambiente antes de rodar." >&2
  echo 'Exemplo: SENHA_DEMO="<sua-senha-demo-local>" bash tools/gerar-hashes-senha-demo.sh' >&2
  exit 2
fi

cd "$(dirname "$0")/.."
dotnet run --project tools/GerarHashSenha
