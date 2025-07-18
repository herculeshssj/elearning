#!/bin/bash

echo "Fazendo restore da base 'elearning' no ambiente de desenvolvimento..."
export PGPASSWORD='eL3*rn!ngE1e4rn$ng'
pg_restore -U elearning -h elearning-db -W -v -c --if-exists -O -d elearning ~/elearning.backup

echo "Restauração finalizada!"
