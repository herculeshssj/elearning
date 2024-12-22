#!/bin/bash

# Auto-deploy eLearning API
echo "Baixando as alterações do repositório..."
cd ~/elearning
git pull

#echo "Alternando para o branch de produção..."
git checkout main

echo "Parando o container Docker..."
docker stop elearning
docker rm elearning

echo "Reconstruindo a imagem Docker..."
docker build -t elearning:latest .

echo "Iniciando o container Docker..."
docker run --name elearning --restart=unless-stopped --add-host elearning-db:10.0.0.104 -p 5000:5000 -d elearning:latest

echo "Limpando..."
docker image prune -a -f
docker volume prune -f

echo "Aplicação atualizada!"
