from flask import Flask, jsonify, make_response, request
from werkzeug.security import generate_password_hash,check_password_hash
from flask_sqlalchemy import SQLAlchemy
from functools import wraps
import uuid
import jwt
import datetime
import enum


app = Flask(__name__)
 

app.config['SECRET_KEY']='004f2af45d3a4e161a7dd2d17fdae47f'
app.config['SQLALCHEMY_DATABASE_URI']='sqlite:///elearning.sqlite'
app.config['SQLALCHEMY_TRACK_MODIFICATIONS'] = True
 

db = SQLAlchemy(app)


class Vinculo(enum.Enum):
    Admin = 1
    Professor = 2
    Colaborador = 3
    Aluno = 4


class Escola(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable = False)


class Disciplina(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable = False)
    escolaId = db.Column(db.String(36), db.ForeignKey('escola.id'), nullable = False)


class Pessoa(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable = False)
    matricula = db.Column(db.String(50), nullable = True)
    escolaId = db.Column(db.String(36), db.ForeignKey('escola.id'), nullable = False)
    senha = db.Column(db.String(100), nullable = False)
    vinculo = db.Column(db.Integer, nullable = False)
    ativo = db.Column(db.Boolean)


class Turma(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable = False)
    codigo = db.Column(db.String(20), nullable = False)
    escolaId = db.Column(db.String(36), db.ForeignKey('escola.id'), nullable=False)


class Tarefa(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    professorId = db.Column(db.String(36), db.ForeignKey('pessoa.id'), nullable = False)
    status = db.Column(db.Integer, nullable = False)
    disciplinaId = db.Column(db.String(36), db.ForeignKey('disciplina.id'), nullable = False)
    descricao = db.Column(db.String(100), nullable = False)
    turmaId = db.Column(db.String(36), db.ForeignKey('turma.id'), nullable = True)


def inicializa_db():
    # Gera o ID da escola
    # idEscola = str(uuid.uuid4())
    # idEscola congelado para poder facilitar nos testes com a API
    idEscola = '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7'

    # Gera o hash da senha do usuário admin. Senha: 123456
    hashed_password = generate_password_hash('123456', method='sha256')

    # Instancia a escola
    escola = Escola(id = idEscola, nome='Escola padrao')

    # Instancia o usuário administrador
    admin = Pessoa(id = str(uuid.uuid4()), nome='Administrador', matricula='123456', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Admin.value, ativo = True)

    db.session.add(escola) # Persiste a escola
    db.session.add(admin) # Persiste o usuário administrador

    # Instancia duas disciplinas
    portugues = Disciplina(id = str(uuid.uuid4()), nome='Português', escolaId = idEscola)
    matematica = Disciplina(id = str(uuid.uuid4()), nome='Matemática', escolaId = idEscola)

    # Persiste as disciplinas
    db.session.add(portugues)
    db.session.add(matematica)    

    # Instancia duas turmas
    turmaA = Turma(id = str(uuid.uuid4()), nome = '8a ano - Turma A', codigo = 'TURMA_8A', escolaId = idEscola)
    turmaB = Turma(id = str(uuid.uuid4()), nome = '8a ano - Turma B', codigo = 'TURMA_8B', escolaId = idEscola)

    # Persiste as turmas
    db.session.add(turmaA)
    db.session.add(turmaB)

    # Instancia dois professores
    professorA = Pessoa(id = str(uuid.uuid4()), nome='Arnaldo - Português', matricula='13579', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Professor.value, ativo = True)
    professorB = Pessoa(id = str(uuid.uuid4()), nome='Bernardo - Matemática', matricula='02468', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Professor.value, ativo = True)

    # Persiste os professores
    db.session.add(professorA)
    db.session.add(professorB)

    db.session.commit()
    print('Banco de dados inicializado!')


def token_required(f):
   @wraps(f)
   def decorator(*args, **kwargs):
       token = None
       if 'x-access-tokens' in request.headers:
           token = request.headers['x-access-tokens']
 
       if not token:
           return jsonify({'message': 'Um token válida está ausente!'})
       try:
           data = jwt.decode(token, app.config['SECRET_KEY'], algorithms=["HS512"])
           current_user = Pessoa.query.filter_by(id=data['usuarioId']).first()
       except:
           return jsonify({'message': 'Token é inválido!'})
 
       return f(current_user, *args, **kwargs)
   return decorator


"""
Retorna a lista de escolas cadastradas
"""
@app.route('/elearning/escolas', methods=['GET'])
def buscar_todas_escolas():
    escolas = Escola.query.all()
    resultado = []
    for escola in escolas:
        dados = {}
        dados['id'] = escola.id
        dados['nome'] = escola.nome
        resultado.append(dados)

    return jsonify({'escolas': resultado})


"""
Efetua a autenticação do usuário
"""
@app.route('/elearning/autentica', methods=['POST']) 
def autenticar_usuario():
    auth = request.get_json()
    if not auth or not auth['matricula'] or not auth['senha'] or not auth['escola']:
       return make_response('Matrícula, escola e/ou senha vazios!', 401, {'Autenticacao': 'Autenticação requerida!"'})

    usuario = Pessoa.query.filter_by(matricula=auth['matricula'], escolaId = auth['escola'], ativo=True).first()
    if usuario is not None and check_password_hash(usuario.senha, auth['senha']):
        token = jwt.encode({'usuarioId' : usuario.id, 'exp' : datetime.datetime.utcnow() + datetime.timedelta(minutes=60)}, app.config['SECRET_KEY'], "HS512")
        return jsonify({'token': token})
    
    return make_response('Matrícula e/ou senha incorretos!', 401, {'Autenticacao': 'Autenticação requerida!'})
        

"""
Recupera as informações do usuário logado
"""
@app.route('/elearning/usuario', methods=['GET'])
@token_required
def recupera_usuario(current_user): 
    usuario = Pessoa.query.filter_by(id = current_user.id).first()
    if usuario is not None:
        data = []
        data.append(
            {
                "id": current_user.id,
                "nome": current_user.nome,
                "matricula": current_user.matricula,
                "escolaId": current_user.escolaId,
                "vinculo": current_user.vinculo
            }
        )
        return jsonify({'usuario': data})
    
    return jsonify({'message': 'Usuário não encontrado!'})


"""
Métodos REST para gerenciamento das disciplinas
"""
# Retorna todas as disciplinas da escola - método GET
@app.route('/elearning/disciplina', methods=['GET'])
@token_required
def disciplina_listar(current_user):
    disciplinas = Disciplina.query.filter_by(escolaId = current_user.escolaId).all()
    resultado = []
    for disciplina in disciplinas:
        resultado.append(
            {
                "id": disciplina.id,
                "nome": disciplina.nome
            }
        )

    return jsonify({'disciplinas': resultado})


# Retorna uma disciplina - método GET
@app.route('/elearning/disciplina/<idDisciplina>', methods=['GET'])
@token_required
def disciplina_visualizar(current_user, idDisciplina):
    disciplina = Disciplina.query.filter_by(id = idDisciplina, escolaId = current_user.escolaId).first()
    if disciplina is not None:
        data = []
        data.append(
            {
                "id": disciplina.id,
                "nome": disciplina.nome
            }
        )
        return jsonify({'usuario': data})
    else:
        return jsonify({'mensagem':'Disciplina não encontrada!'})


# Salva uma disciplina - método POST
@app.route('/elearning/disciplina', methods=['POST'])
@token_required
def disciplina_salvar(current_user):
    data = request.get_json()
    disciplina = Disciplina(id = str(uuid.uuid4()), nome = data['nome'], escolaId = current_user.escolaId)
    db.session.add(disciplina)
    db.session.commit()
    return jsonify({'mensagem':'Disciplina cadastrada!'})


# Altera uma disciplina - método PUT
@app.route('/elearning/disciplina/<idDisciplina>', methods=['PUT'])
@token_required
def disciplina_alterar(current_user, idDisciplina):
    data = request.get_json()
    disciplina = Disciplina.query.filter_by(id = idDisciplina, escolaId = current_user.escolaId).first()
    if disciplina is not None:
        disciplina.nome = data['nome']
        db.session.merge(disciplina)
        db.session.commit()
        return jsonify({'mensagem':'Disciplina alterada!'})
    else:
        return jsonify({'mensagem':'Disciplina não encontrada!'})


# Exclui uma disciplina - método DELETE
@app.route('/elearning/disciplina/<idDisciplina>', methods=['DELETE'])
@token_required
def disciplina_excluir(current_user, idDisciplina):
    disciplina = Disciplina.query.filter_by(id = idDisciplina, escolaId = current_user.escolaId).first()
    if disciplina is not None:
        db.session.delete(disciplina)
        db.session.commit()
        return jsonify({'mensagem':'Disciplina excluída!'})
    else:
        return jsonify({'mensagem':'Disciplina não encontrada!'})


# Retorna as disciplinas de acordo com parâmetros - método GET
def disciplina_buscar():
    pass


"""
Métodos REST para gerenciamento das turmas
"""
# Retorna todas as turmas da escola
@app.route('/elearning/turma', methods=['GET'])
@token_required
def turma_listar(current_user):
    turmas = Turma.query.filter_by(escolaId = current_user.escolaId).all()
    resultado = []
    for turma in turmas:
        resultado.append(
            {
                "id": turma.id,
                "nome":turma.nome,
                "codigo":turma.codigo
            }
        )

    return jsonify({'turmas': resultado})


"""
Métodos REST para gerenciamento das tarefas
"""
# Retorna todas as tarefas do professor - método GET
@app.route('/elearning/tarefa', methods=['GET'])
@token_required
def tarefa_listar(current_user):
    tarefas = Tarefa.query.filter_by(professorId = current_user.id).all()
    resultado = []
    for tarefa in tarefas:
        resultado.append(
            {
                "id": tarefa.id,
                "professorId": tarefa.professorId,
                "disciplinaId": tarefa.disciplinaId,
                "descricao": tarefa.descricao,
                "turmaId": tarefa.turmaId,
                "status": tarefa.status
            }
        )

    return jsonify({'tarefas': resultado})


# Salva uma nova tarefa - método POST
@app.route('/elearning/tarefa', methods=['POST'])
@token_required
def tarefa_salvar(current_user):
    data = request.get_json()
    tarefa = Tarefa(id = str(uuid.uuid4()), professorId = current_user.id, disciplinaId = data['disciplinaId'], turmaId = data['turmaId'], descricao = data['descricao'], status = data['status'])
    db.session.add(tarefa)
    db.session.commit()
    return jsonify({'mensagem':'Tarefa cadastrada!'})


"""
Inicia a aplicação
"""
if  __name__ == '__main__': 
    app.run(debug=True, host='0.0.0.0')