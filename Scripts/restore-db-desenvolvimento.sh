#!/bin/bash

echo "Fazendo restore da base 'elearning' no ambiente de desenvolvimento..."
docker run --rm --net=host -e PGPASSWORD='eL3*rn!ngE1e4rn$ng' -v "$PWD":/backup postgres:14 pg_restore -U elearning -h vm-debian-11-docker -W -v -c --if-exists -O -d elearning /backup/elearning.backup

echo "Restauração finalizada!"
