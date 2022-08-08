# elearning
API para aplicação mobile de e-learning

### Configurar o ambiente de desenvolvimento

- **IDE:** Visual Studio Code
- **Linguagem:** Python 3.8 ou superior

Inicialize o ambiente de desenvolvimento com o seguinte comando:

```
python -m venv venv
```

Logo em seguida, ative o ambiente com o seguinte comando:

```
./venv/Scripts/activate
```

No Linux, ative o ambiente com o seguinte comando:

```
./venv/bin/activate
```

Obs: não esqueça de conferir se o arquivo _*activate*_ está com permissão de execução.

Uma vez ativado o ambiente, instale as dependências do projeto com o seguinte comando:

```
python -m pip install -r requirements.txt
```

Não esqueça de atualizar a versão do pip instalado no ambiente:

```
python -m pip install --upgrade pip
```

### Criação do container PostgreSQL

```
docker volume create elearning-db-data
docker run --name elearning-db --restart=unless-stopped -e POSTGRES_PASSWORD="eL3*rn!ngE1e4rn$ng" -e POSTGRES_USER="elearning" -e POSTGRES_DB="elearning" -p 5432:5432 -v elearning-db-data:/var/lib/postgresql/data -d postgres:14
```

No seu arquivo /etc/hosts, inclua uma nova entrada apontando para o IP da sua máquina:

```
123.456.789.012 elearning-db
```

Localização do arquivo hosts:
- Windows: C:\Windows\System32\drivers\etc
- Linux: /etc


### Executando o projeto

Para executar o projeto, execute o seguinte comando:

```
python run.py
```

### Implantando o projeto no servidor

Dentro do diretório do projeto, execute o seguinte comando para construir a imagem Docker:

```
docker build -t elearning:latest .
```

Uma vez construída a imagem, execute o container Docker com o seguinte comando:

```
docker run --name elearning -p 5000:5000 -d elearning:latest
```

A API estará acessível através da URL http://<ip-do-servidor>:5000/elearning.

Configure adequadamente o servidor Web para realizar o proxy reverso para a aplicação, evitando de expor a porta 5000.

### Diversos

Havendo necessidade de incluir mais dependências ao projeto, não esquecer de atualizar o arquivo **requirements.txt** através do comando:

```
python -m pip freeze > requirements.txt
```