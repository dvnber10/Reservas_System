#!/bin/bash
# wait-for-it.sh

set -e

hostport="$1"
shift
cmd="$@"

# Extract host and port
host=$(echo "$hostport" | cut -d: -f1)
port=$(echo "$hostport" | cut -d: -f2)
if [ -z "$port" ]; then
    port=1433
fi

until nc -z "$host" "$port"; do
    >&2 echo "SQL Server no está disponible - esperando..."
    sleep 2
done

>&2 echo "SQL Server está listo - ejecutando comando"
exec $cmd