# elearning
API para aplicação mobile de e-learning

### Configurar o ambiente de desenvolvimento

- **Ambiente:** Docker
- **IDE:** Visual Studio Code
- **Linguagem:** Python 3.11 ou superior

Crie o ambiente Docker de desenvolvimento com o seguinte comando:

```
docker run -it --name elearning-dev -v ~/.ssh:/root/.ssh --net=host -d fedora
```

Caso o diretório .ssh não esteja na pasta home do usuário, altere o parâmetro -v para apontar para o local correto do diretório. Exemplo:

```
[...] -v diretorio_ssh:/root/.ssh [...]
```

Pelo Visual Studio Code, conecte no container usando a extensão "Dev Containers".

Abra um novo terminal no VSCode, atualize a lista de pacotes do Fedora, e instale os pacotes listados abaixo:

```
dnf update -y && dnf install -y git libpq-devel gcc make python3-pip python3-devel postgresql
```

Terminada a instalação, faça o clone do repositório:

```
git clone git@github.com:herculeshssj/elearning.git
```

Entre no diretório criado e inicialize o ambiente de desenvolvimento com o seguinte comando:

```
python3 -m venv venv
```

Logo em seguida, ative o ambiente com o seguinte comando:

```
chmod 755 venv/bin/activate
./venv/bin/activate
```

Obs: O arquivo _*activate*_ por padrão não vem com permissão de execução, por isso que o comando "chmod" é executado antes da ativação do ambiente.

Uma vez ativado o ambiente, instale as dependências do projeto com o seguinte comando:

```
python3 -m pip install -r requirements.txt
```

Não esqueça de atualizar a versão do pip instalado no ambiente:

```
python3 -m pip install --upgrade pip
```

### Criação do container PostgreSQL

```
docker volume create elearning-db-data
docker run --name elearning-db --restart=unless-stopped -e POSTGRES_PASSWORD="eL3*rn!ngE1e4rn$ng" -e POSTGRES_USER="elearning" -e POSTGRES_DB="elearning" -p 5432:5432 -v elearning-db-data:/var/lib/postgresql/data -d postgres:15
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
python3 run.py
```

### Implantando o projeto no servidor

**Obs:** não é possível fazer o build da imagem dentro do container Docker! 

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