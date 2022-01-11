from flask import json, jsonify, make_response, request
from werkzeug.security import check_password_hash
from functools import wraps
from app.models import Acao, AlunoTurma, Pessoa, PessoaAtributo, StatusDesafio, Turma, Desafio, Atividade, Atributo, \
    Vinculo, ProfessorTurma, ProfessorDisciplina
from app.escola.models import Escola
from app.disciplina.models import Disciplina
from app import app, db
import datetime
import uuid
import jwt


# Decorator para validar o token do usuário
def token_required(f):
    @wraps(f)
    def decorator(*args, **kwargs):
        token = None
        if 'x-access-tokens' in request.headers:
            token = request.headers['x-access-tokens']

        if not token:
            resposta = jsonify({
                'sucesso': False,
                'mensagem': 'Um token válido está ausente!'
            })
            return make_response(resposta, 403)
        try:
            data = jwt.decode(token, app.config['SECRET_KEY'], algorithms=["HS512"])
            current_user = Pessoa.query.filter_by(id=data['usuarioId']).first()
        except:
            resposta = jsonify({
                'sucesso': False,
                'mensagem': 'Token é inválido!'
            })
            return make_response(resposta, 403)

        return f(current_user, *args, **kwargs)

    return decorator


# Efetua a autenticação do usuário
@app.route('/elearning/autentica', methods=['POST'])
def autenticar_usuario():
    auth = request.get_json()
    if not auth or not auth['matricula'] or not auth['senha'] or not auth['escola']:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Escola, matrícula e/ou senha vazios!'
        })

    usuario = Pessoa.query.filter_by(matricula=auth['matricula'], escolaId=auth['escola'], ativo=True).first()
    if usuario is not None and check_password_hash(usuario.senha, auth['senha']):
        token = jwt.encode({'usuarioId': usuario.id, 'exp': datetime.datetime.utcnow() + datetime.timedelta(days=1)},
                           app.config['SECRET_KEY'], "HS512")

        # Registrando o login do usuário
        atividade = Atividade(id=str(uuid.uuid4()), escolaId=auth['escola'], pessoaId=usuario.id,
                              dataHora=datetime.datetime.utcnow(),
                              acao=Acao.Login.value)
        db.session.add(atividade)
        db.session.commit()

        return jsonify({
            'sucesso': True,
            'mensagem': 'Autenticação bem sucedida!',
            'token': token
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Matrícula e/ou senha incorretos!'
    })


# Recupera as informações do usuário logado
@app.route('/elearning/usuario', methods=['GET'])
@token_required
def recupera_usuario(current_user):
    # Verifica se o usuário possui o atributo PONTUACAO_GERAL_ALUNO
    atributo = Atributo.query.filter_by(nome='PONTUACAO_GERAL_ALUNO').first()
    pontuacao = PessoaAtributo.query.filter_by(pessoaId=current_user.id, atributoId=atributo.id).first()
    pontuacaoAluno = '0'
    if pontuacao is not None:
        pontuacaoAluno = str(pontuacao.valorAtributo)

    # Verifica a turma do aluno
    turma = None
    if current_user.vinculo == Vinculo.Aluno.value:
        alunoTurma = AlunoTurma.query.filter_by(alunoId=current_user.id).first()
        turma = Turma.query.filter_by(id=alunoTurma.turmaId).first()

    # Recupera o nome da escola do aluno
    escola = Escola.query.filter_by(id=current_user.escolaId).first()

    # Verifica a disciplina do professor
    disciplina = None
    if current_user.vinculo == Vinculo.Professor.value:
        professorDisciplina = ProfessorDisciplina.query.filter_by(professorId=current_user.id).first()
        disciplina = Disciplina.query.filter_by(id=professorDisciplina.disciplinaId).first()

    usuario = Pessoa.query.filter_by(id=current_user.id).first()
    if usuario is not None:
        data = {
            "id": current_user.id,
            "nome": current_user.nome,
            "matricula": current_user.matricula,
            "escola": escola.nome,
            "escolaId": current_user.escolaId,
            "turmaId": turma.id if turma is not None else '',
            "turma": turma.nome if turma is not None else '',
            "vinculo": current_user.vinculo,
            "pontuacao": pontuacaoAluno,
            "disciplina": disciplina.nome if disciplina is not None else ''
        }
        return jsonify({
            'sucesso': True,
            'mensagem': 'Usuário encontrado!',
            'usuario': data
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Usuário não encontrado!'
    })


"""
Métodos REST para gerenciamento das tarefas



# Retorna todas as tarefas do professor - método GET
@app.route('/elearning/tarefa', methods=['GET'])
@token_required
def tarefa_listar(current_user):
    tarefas = Desafio.query.filter_by(professorId=current_user.id).all()
    resultado = []
    for tarefa in tarefas:
        resultado.append(
            {
                "id": tarefa.id,
                "professorId": tarefa.professorId,
                "disciplinaId": tarefa.disciplinaId,
                "descricao": tarefa.descricao,
                "titulo": tarefa.titulo,
                "turmaId": tarefa.turmaId,
                "status": tarefa.status
            }
        )

    return jsonify({'tarefas': resultado})


# Retorna uma tarefa - método GET
@app.route('/elearning/tarefa/<idTarefa>', methods=['GET'])
@token_required
def tarefa_visualizar(current_user, idTarefa):
    tarefa = Desafio.query.filter_by(id=idTarefa).first()
    resultado = {}
    if tarefa is not None:
        resultado = {
            "id": tarefa.id,
            "professorId": tarefa.professorId,
            "disciplinaId": tarefa.disciplinaId,
            "descricao": tarefa.descricao,
            "titulo": tarefa.titulo,
            "turmaId": tarefa.turmaId,
            "status": tarefa.status
        }

    return jsonify({'tarefa': resultado})


# Salva uma nova tarefa - método POST
@app.route('/elearning/tarefa', methods=['POST'])
@token_required
def tarefa_salvar(current_user):
    data = request.get_json()
    tarefa = Desafio(id=str(uuid.uuid4()), professorId=current_user.id, disciplinaId=data['disciplinaId'],
                     turmaId=data['turmaId'], descricao=data['descricao'], titulo=data['titulo'], status=data['status'])
    db.session.add(tarefa)
    db.session.commit()
    return jsonify({'mensagem': 'Tarefa cadastrada!'})


# Altera uma tarefa - método PUT
@app.route('/elearning/tarefa/<idTarefa>', methods=['PUT'])
@token_required
def tarefa_alterar(current_user, idTarefa):
    data = request.get_json()
    tarefa = Desafio.query.filter_by(id=idTarefa).first()
    if tarefa is not None:
        tarefa.disciplinaId = data['disciplinaId']
        tarefa.descricao = data['descricao']
        tarefa.titulo = data['titulo']
        tarefa.turmaId = data['turmaId']
        tarefa.status = data['status']

        db.session.merge(tarefa)
        db.session.commit()
        return jsonify({'mensagem': 'Tarefa alterada!'})
    else:
        return jsonify({'mensagem': 'Tarefa não encontrada!'})


# Retorna todas as tarefas disponíveis para os alunos - método GET
@app.route('/elearning/aluno/tarefa', methods=['GET'])
@token_required
def tarefa_aluno_listar(current_user):
    tarefas = Desafio.query.filter_by(statusDesafio=StatusDesafio.Publicado.value).all()
    resultado = []
    for tarefa in tarefas:
        resultado.append(
            {
                "id": tarefa.id,
                "professorId": tarefa.professorId,
                "disciplinaId": tarefa.disciplinaId,
                "descricao": tarefa.descricao,
                "titulo": tarefa.titulo,
                "turmaId": tarefa.turmaId,
                "status": tarefa.status
            }
        )

    return jsonify({'tarefas': resultado})
"""