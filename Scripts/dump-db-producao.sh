#!/bin/bash

### ATENÇÃO
### EXECUTAR COM O CONTAINER POSTGRESQL PARADO!!!

echo "Inicializando o túnel SSH..."
ssh ubuntu@herculeshssj-vm-03 -p 22 -N -L 5432:10.0.0.104:5432 &
echo $! > /tmp/backup_elearning.pid

sleep 5

echo "Fazendo backup da base 'elearning' produção..."
docker run --rm --net=host -e PGPASSWORD='eL3*rn!ngE1e4rn$ng' -v "$PWD":/backup postgres:14 pg_dump -U elearning -h 127.0.0.1 -p 5432 -O -F c -b -v -E UTF8 -f /backup/elearning.backup -W elearning

echo "Fechando o túnel SSH... "
kill -9 `cat /tmp/backup_elearning.pid`
rm /tmp/backup_elearning.pid

echo "Backup finalizado!"
