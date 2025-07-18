#!/bin/bash

### ATENÇÃO
### EXECUTAR COM O CONTAINER POSTGRESQL PARADO!!!

echo "Inicializando o túnel SSH..."
ssh ubuntu@jcne-vm-data -p 22 -N -L 5432:10.0.0.178:5432 &
echo $! > /tmp/backup_elearning.pid

sleep 5

echo "Fazendo backup da base 'elearning' produção..."
export PGPASSWORD='eL3*rn!ngE1e4rn$ng'
pg_dump -U elearning -h 127.0.0.1 -p 5432 -O -F c -b -v -E UTF8 -f ~/elearning.backup -W elearning

echo "Fechando o túnel SSH... "
kill -9 `cat /tmp/backup_elearning.pid`
rm /tmp/backup_elearning.pid

echo "Backup finalizado!"
