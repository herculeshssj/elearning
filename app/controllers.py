from flask import json, jsonify, make_response, request
from werkzeug.security import check_password_hash
from functools import wraps
from app.models import Acao, AlunoTurma, Pessoa, PessoaAtributo, StatusDesafio, Turma, Desafio, Atividade, Atributo, \
    Vinculo, ProfessorTurma, ProfessorDisciplina, DesafioAtributo, PessoaDesafio, StatusDesafioAluno
from app.escola.models import Escola
from app.disciplina.models import Disciplina
from app import app, db
from app.util import *
import datetime
import uuid
import jwt


# Decorator para validar o token do usuário
from app.util.util_func import e_vazio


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


# Registra a atividade do usuário na API
def registrar_atividade_usuario(escolaId, pessoaId, desafioId, acao, observacao):
    # Registrando o login do usuário
    atividade = Atividade(id=str(uuid.uuid4()), escolaId=escolaId, pessoaId=pessoaId,
                          desafioId=desafioId,
                          dataHora=datetime.datetime.utcnow(),
                          acao=acao,
                          observacao=observacao)
    db.session.add(atividade)
    db.session.commit()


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
        """
        atividade = Atividade(id=str(uuid.uuid4()), escolaId=auth['escola'], pessoaId=usuario.id,
                              dataHora=datetime.datetime.utcnow(),
                              acao=Acao.Login.value)
        db.session.add(atividade)
        db.session.commit()
        """
        registrar_atividade_usuario(escolaId=auth['escola'], pessoaId=usuario.id, acao=Acao.Login.value, desafioId=None, observacao=None)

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


# Recupera todos os desafios disponíveis para o aluno
@app.route('/elearning/desafios', methods=['GET'])
@token_required
def buscar_todos_desafios_disponiveis(current_user):
    # Traz todos os desafios publicados por todos os professores para todas as turmas
    desafios = Desafio.query.filter_by(statusDesafio=StatusDesafio.Publicado.value).all()

    resultado = []
    if desafios is not None:
        for desafio in desafios:

            ### REFATORADO ###
            # Caso o desafio tenha sido aceito pelo aluno, o mesmo não aparece na lista geral de desafios

            # [DEPRECATED] Recupera o status do desafio caso o mesmo tenha sido aceito
            pessoaDesafio = PessoaDesafio.query.filter_by(desafioId=desafio.id, pessoaId=current_user.id).first()
            statusDesafioAluno = 0
            #if pessoaDesafio is not None:
            #    statusDesafioAluno = pessoaDesafio.statusDesafioAluno
            if pessoaDesafio is not None:
                continue

            # Recupera o nome do professor
            professor = Pessoa.query.filter_by(id=desafio.professorId).first()

            # Recupera a disciplina
            disciplina = Disciplina.query.filter_by(id=desafio.disciplinaId).first()

            # Recupera a turma
            turma = Turma.query.filter_by(id=desafio.turmaId).first()

            # Recupera a pontuação do desafio
            atributo = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
            desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributo.id, desafioId=desafio.id).first()


            dados = {}
            dados['id'] = desafio.id
            dados['professorId'] = desafio.professorId
            dados['professor'] = professor.nome
            dados['statusDesafio'] = desafio.statusDesafio
            dados['disciplinaId'] = desafio.disciplinaId
            dados['disciplina'] = disciplina.nome
            dados['titulo'] = desafio.titulo
            dados['descricao'] = desafio.descricao
            dados['turmaId'] = desafio.turmaId
            dados['turma'] = turma.nome
            dados['pontuacao'] = int(desafioAtributo.valorAtributo)
            dados['statusDesafioAluno'] = statusDesafioAluno
            dados['nivelDificuldade'] = desafio.nivelDificuldade

            resultado.append(dados)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafios encontrados!',
            'desafios': sorted(resultado, key=lambda d: d['pontuacao'], reverse=True)
        })
    else:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Nenhum desafio encontrado!'
        })


# Recupera todos os atributos do desafio selecionado
@app.route('/elearning/desafio/<idDesafio>/atributos', methods=['GET'])
@token_required
def buscar_todos_desafio_atributos(current_user, idDesafio):
    desafiosAtributos = DesafioAtributo.query.filter_by(desafioId=idDesafio).all()
    resultado = []
    if desafiosAtributos is not None:
        for desafioAtributo in desafiosAtributos:
            # Recupera o atributo
            atributo = Atributo.query.filter_by(id=desafioAtributo.atributoId).first()

            dados = {}
            dados['id'] = desafioAtributo.id
            dados['atributoId'] = desafioAtributo.atributoId
            dados['atributo'] = atributo.nome
            dados['desafioId'] = desafioAtributo.desafioId
            dados['valorAtributo'] = desafioAtributo.valorAtributo

            resultado.append(dados)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Atributos encontrados!',
            'atributos': resultado
        })
    else:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Nenhum atributo encontrado!'
        })


# Recupera os detalhes do desafio
@app.route('/elearning/desafio/<idDesafio>', methods=['GET'])
@token_required
def buscar_desafio(current_user, idDesafio):
    desafio = Desafio.query.filter_by(id=idDesafio).first()

    if desafio is not None:

        # Recupera o nome do professor
        professor = Pessoa.query.filter_by(id=desafio.professorId).first()

        # Recupera a disciplina
        disciplina = Disciplina.query.filter_by(id=desafio.disciplinaId).first()

        # Recupera a turma
        turma = Turma.query.filter_by(id=desafio.turmaId).first()

        # Recupera a pontuação do desafio
        atributo = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
        desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributo.id, desafioId=desafio.id).first()

        # Recupera o status do desafio caso o mesmo tenha sido aceito
        pessoaDesafio = PessoaDesafio.query.filter_by(desafioId=desafio.id, pessoaId=current_user.id).first()
        statusDesafioAluno = 0
        if pessoaDesafio is not None:
            statusDesafioAluno = pessoaDesafio.statusDesafioAluno

        data = {
            "id": desafio.id,
            "professorId": desafio.professorId,
            "professor": professor.nome,
            "statusDesafio": desafio.statusDesafio,
            "disciplinaId": desafio.disciplinaId,
            "disciplina": disciplina.nome,
            "titulo": desafio.titulo,
            "descricao": desafio.descricao,
            "turmaId": desafio.turmaId,
            "turma": turma.nome,
            "pontuacao": int(desafioAtributo.valorAtributo),
            "statusDesafioAluno": statusDesafioAluno,
            "nivelDificuldade": desafio.nivelDificuldade
        }

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, desafioId=desafio.id, acao=Acao.VisualizarDesafio.value, observacao=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio encontrado!',
            'usuario': data
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })


# Aceitação do desafio pelo aluno
@app.route('/elearning/desafio/<idDesafio>/aluno', methods=['POST'])
@token_required
def aceitar_desafio(current_user, idDesafio):
    desafio = Desafio.query.filter_by(id=idDesafio).first()

    if desafio is not None:
        # Verifica se o desafio já não foi aceito anteriormente
        pessoaDesafio = PessoaDesafio.query.filter_by(desafioId=idDesafio, pessoaId=current_user.id).first()

        if pessoaDesafio is None:
            # Cria uma nova entrada em PessoaDesafio
            novoDesafio = PessoaDesafio(id=str(uuid.uuid4()), pessoaId=current_user.id, desafioId=idDesafio,
                                        statusDesafioAluno=StatusDesafioAluno.Aceito.value)
            db.session.add(novoDesafio)
            db.session.commit()

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.AceitarDesafio.value, desafioId=idDesafio, observacao=None)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Desafio aceito com sucesso!'
            })

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Desafio já foi aceito!'
            })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })


# Alteração do status da tarefa pelo aluno - desafio concluído
@app.route('/elearning/desafio/<idDesafio>/aluno', methods=['PUT'])
@token_required
def concluir_desafio(current_user, idDesafio):
    desafio = Desafio.query.filter_by(id=idDesafio).first()

    if desafio is not None:
        # Verifica se o desafio está apto para ser concluído
        pessoaDesafio = PessoaDesafio.query.filter_by(desafioId=idDesafio, pessoaId=current_user.id,
                                                      statusDesafioAluno=StatusDesafioAluno.Aceito.value).first()

        if pessoaDesafio is not None:
            # Busca PessoaDesafio para alterar
            alterarDesafio = PessoaDesafio.query.filter_by(id=pessoaDesafio.id).first()

            # Altera o desafio e salva as mudanças na base
            alterarDesafio.statusDesafioAluno = StatusDesafioAluno.Corrigir.value
            db.session.merge(alterarDesafio)
            db.session.commit()

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.CorrigirDesafio.value, desafioId=alterarDesafio.desafioId, observacao=None)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Desafio concluído com sucesso!'
            })

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Desafio não pôde ser concluído!'
            })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })


# Alteração do status da tarefa pelo aluno - desafio rejeitado
@app.route('/elearning/desafio/<idDesafio>/aluno', methods=['DELETE'])
@token_required
def rejeitar_desafio(current_user, idDesafio):
    desafio = Desafio.query.filter_by(id=idDesafio).first()

    if desafio is not None:
        # Verifica se o desafio está apto para ser rejeitado
        pessoaDesafio = PessoaDesafio.query.filter_by(desafioId=idDesafio, pessoaId=current_user.id,
                                                      statusDesafioAluno=StatusDesafioAluno.Aceito.value).first()

        if pessoaDesafio is not None:
            # Busca PessoaDesafio para alterar
            alterarDesafio = PessoaDesafio.query.filter_by(id=pessoaDesafio.id).first()

            # Altera o desafio e salva as mudanças na base
            alterarDesafio.statusDesafioAluno = StatusDesafioAluno.Rejeitado.value
            db.session.merge(alterarDesafio)
            db.session.commit()

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.RejeitarDesafio.value, desafioId=alterarDesafio.desafioId, observacao=None)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Desafio foi rejeitado! Nenhuma pontuação foi obtida!'
            })

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Desafio não pôde ser rejeitado!'
            })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })


# Recupera todos os desafios disponíveis para o aluno
@app.route('/elearning/desafios/aluno', methods=['GET'])
@token_required
def buscar_todos_desafios_aluno(current_user):
    # Traz todos os desafios aceitos pelo aluno
    desafiosAceitos = PessoaDesafio.query.filter_by(pessoaId=current_user.id).all()

    resultado = []
    if desafiosAceitos is not None:
        for desafioAceito in desafiosAceitos:
            # Se o desafio foi rejeitado, o mesmo não aparece mais para o aluno
            if desafioAceito.statusDesafioAluno == StatusDesafioAluno.Rejeitado.value:
                continue

            # Traz as informações do desafio
            desafio = Desafio.query.filter_by(id=desafioAceito.desafioId).first()

            # Recupera o nome do professor
            professor = Pessoa.query.filter_by(id=desafio.professorId).first()

            # Recupera a disciplina
            disciplina = Disciplina.query.filter_by(id=desafio.disciplinaId).first()

            # Recupera a turma
            turma = Turma.query.filter_by(id=desafio.turmaId).first()

            # Recupera a pontuação do desafio
            atributo = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
            desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributo.id, desafioId=desafio.id).first()

            dados = {}
            dados['id'] = desafio.id
            dados['professorId'] = desafio.professorId
            dados['professor'] = professor.nome
            dados['statusDesafio'] = desafio.statusDesafio
            dados['disciplinaId'] = desafio.disciplinaId
            dados['disciplina'] = disciplina.nome
            dados['titulo'] = desafio.titulo
            dados['descricao'] = desafio.descricao
            dados['turmaId'] = desafio.turmaId
            dados['turma'] = turma.nome
            dados['pontuacao'] = int(desafioAtributo.valorAtributo)
            dados['statusDesafioAluno'] = desafioAceito.statusDesafioAluno
            dados['nivelDificuldade'] = desafio.nivelDificuldade

            resultado.append(dados)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafios encontrados!',
            'desafios': sorted(resultado, key=lambda d: d['statusDesafioAluno'])
        })
    else:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Nenhum desafio encontrado!'
        })


# Recupera todos os desafios disponíveis para o aluno de acordo com o status informado
@app.route('/elearning/desafios/aluno/<status>', methods=['GET'])
@token_required
def buscar_todos_desafios_aluno_por_status(current_user, status):

    # Verifica qual status foi informado
    switcher = {
        'aceito': 1,
        'corrigir': 2,
        'concluido': 3,
        'rejeitado': 4
    }
    statusDesafioAlunoSelecionado = switcher.get(status, 0)

    # Traz todos os desafios aceitos pelo aluno
    desafiosAceitos = PessoaDesafio.query.filter_by(pessoaId=current_user.id, statusDesafioAluno=statusDesafioAlunoSelecionado).all()

    resultado = []
    if desafiosAceitos is not None:
        for desafioAceito in desafiosAceitos:

            # Traz as informações do desafio
            desafio = Desafio.query.filter_by(id=desafioAceito.desafioId).first()

            # Recupera o nome do professor
            professor = Pessoa.query.filter_by(id=desafio.professorId).first()

            # Recupera a disciplina
            disciplina = Disciplina.query.filter_by(id=desafio.disciplinaId).first()

            # Recupera a turma
            turma = Turma.query.filter_by(id=desafio.turmaId).first()

            # Recupera a pontuação do desafio
            atributo = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
            desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributo.id, desafioId=desafio.id).first()

            dados = {}
            dados['id'] = desafio.id
            dados['professorId'] = desafio.professorId
            dados['professor'] = professor.nome
            dados['statusDesafio'] = desafio.statusDesafio
            dados['disciplinaId'] = desafio.disciplinaId
            dados['disciplina'] = disciplina.nome
            dados['titulo'] = desafio.titulo
            dados['descricao'] = desafio.descricao
            dados['turmaId'] = desafio.turmaId
            dados['turma'] = turma.nome
            dados['pontuacao'] = int(desafioAtributo.valorAtributo)
            dados['statusDesafioAluno'] = desafioAceito.statusDesafioAluno
            dados['nivelDificuldade'] = desafio.nivelDificuldade

            resultado.append(dados)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafios encontrados!',
            'desafios': sorted(resultado, key=lambda d: d['statusDesafioAluno'])
        })
    else:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Nenhum desafio encontrado!'
        })


# Recupera todos os desafios a corrigir do professor
@app.route('/elearning/desafios/professor', methods=['GET'])
@token_required
def buscar_todos_desafios_a_corrigir(current_user):
    # Traz os desafios a corrigir do professor
    result = db.session.query(PessoaDesafio, Desafio).filter(Desafio.id == PessoaDesafio.desafioId, PessoaDesafio.statusDesafioAluno==StatusDesafioAluno.Corrigir.value, Desafio.professorId==current_user.id).all()
    resultado = []
    if result is not None:
        for pessoaDesafio, desafio in result:

            # Traz os dados do aluno
            aluno = Pessoa.query.filter_by(id=pessoaDesafio.pessoaId).first()

            dados = {}
            dados['desafioId'] = desafio.id
            dados['tituloDesafio'] = desafio.titulo
            dados['nomeAluno'] = aluno.nome

            resultado.append(dados)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafios encontrados!',
            'desafios': resultado
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Nenhum desafio encontrado!'
    })


# Alteração do status da tarefa pelo professor - desafio concluído e pontuação ganha
@app.route('/elearning/desafio/<idDesafio>/professor', methods=['PUT'])
@token_required
def concluir_desafio_professor(current_user, idDesafio):
    # Busca o desafio a ser atualizado para validar os requisitos
    result = db.session.query(PessoaDesafio, Desafio).filter(Desafio.id == PessoaDesafio.desafioId,
                                                             Desafio.id == idDesafio,
                                                             PessoaDesafio.statusDesafioAluno == StatusDesafioAluno.Corrigir.value,
                                                             Desafio.professorId == current_user.id).first()

    if result is not None:
        pessoaDesafio, desafio = result

        # Busca o desafio para alterar
        alterarDesafio = PessoaDesafio.query.filter_by(id=pessoaDesafio.id).first()

        # Altera o desafio e salva as mudanças na base
        alterarDesafio.statusDesafioAluno = StatusDesafioAluno.Concluido.value
        db.session.merge(alterarDesafio)

        """"
        Contabiliza a pontuação do aluno
        """
        atributoPontuacaoAluno = Atributo.query.filter_by(nome='PONTUACAO_GERAL_ALUNO').first()
        atributoPontuacaoDesafio = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
        pessoaAtributo = PessoaAtributo.query.filter_by(atributoId=atributoPontuacaoAluno.id, pessoaId=pessoaDesafio.pessoaId).first()
        desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributoPontuacaoDesafio.id, desafioId=desafio.id).first()

        pontuacaoAluno = int(pessoaAtributo.valorAtributo)
        pontuacaoAluno = pontuacaoAluno + int(desafioAtributo.valorAtributo)

        pessoaAtributo.valorAtributo = str(pontuacaoAluno)
        db.session.merge(pessoaAtributo)
        db.session.commit()

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                    acao=Acao.ConcluirDesafio.value, desafioId=alterarDesafio.desafioId, observacao=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio concluído com sucesso! Pontuação concedida ao aluno.'
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })


# Alteração do status da tarefa pelo professor - desafio rejeitado pelo professor
@app.route('/elearning/desafio/<idDesafio>/professor', methods=['DELETE'])
@token_required
def rejeitar_desafio_professor(current_user, idDesafio):
    # Busca o desafio a ser atualizado para validar os requisitos
    result = db.session.query(PessoaDesafio, Desafio).filter(Desafio.id == PessoaDesafio.desafioId,
                                                             Desafio.id == idDesafio,
                                                             PessoaDesafio.statusDesafioAluno == StatusDesafioAluno.Corrigir.value,
                                                             Desafio.professorId == current_user.id).first()

    if result is not None:
        pessoaDesafio, desafio = result

        # Busca o desafio para alterar
        alterarDesafio = PessoaDesafio.query.filter_by(id=pessoaDesafio.id).first()

        # Altera o desafio e salva as mudanças na base
        alterarDesafio.statusDesafioAluno = StatusDesafioAluno.Rejeitado.value
        db.session.merge(alterarDesafio)
        db.session.commit()

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                    acao=Acao.RejeitarDesafio.value, desafioId=alterarDesafio.desafioId, observacao=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio rejeitado! Nenhum ponto foi dado ao aluno.'
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })



@app.route('/elearning/desafio', methods=['POST'])
@token_required
def cadastrar_desafio(current_user):
    # Salva o conteúdo do request
    data = request.get_json()

    # Valida o preenchimento dos campos obrigatórios
    if data['titulo'] is None:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Informe o título do desafio!'
        })

    if data['descricao'] is None:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Informe detalhes sobre o desafio!'
        })

    # Define o status do desafio
    statusDesafio = StatusDesafio.Cadastrado.value

    if data['liberarDesafio']:
        statusDesafio = StatusDesafio.Publicado.value

    # Recupera o ID da turma e o ID da disciplina
    professorDisciplina = ProfessorDisciplina.query.filter_by(professorId=current_user.id).first()
    professorTurma = ProfessorTurma.query.filter_by(professorId=current_user.id).first()

    # Seta os valores do novo desafio
    desafioId = str(uuid.uuid4())
    novoDesafio = Desafio(id=desafioId,
                          titulo=data['titulo'],
                          descricao=data['descricao'],
                          professorId=current_user.id,
                          turmaId=professorTurma.turmaId,
                          disciplinaId=professorDisciplina.disciplinaId,
                          statusDesafio=statusDesafio,
                          nivelDificuldade=int(data['nivelDificuldade']))

    # Define a pontuação
    atributoPontuacaoDesafio = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
    desafioAtributo = DesafioAtributo(id=str(uuid.uuid4()),
                                      atributoId=atributoPontuacaoDesafio.id,
                                      desafioId=desafioId,
                                      valorAtributo=str(data['pontuacao']))

    # Salva os dados na base
    db.session.add(novoDesafio)
    db.session.add(desafioAtributo)
    db.session.commit()

    # Registra a atividade do usuário
    registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                acao=Acao.CadastrarDesafio.value, desafioId=desafioId, observacao=None)

    return jsonify({
        'sucesso': True,
        'mensagem': 'Desafio cadastrado com sucesso!'
    })


@app.route('/elearning/desafio/<idDesafio>', methods=['PUT'])
@token_required
def alterar_desafio(current_user, idDesafio):
    # Salva o conteúdo do request
    data = request.get_json()

    # Valida o preenchimento dos campos obrigatórios
    if data['titulo'] is None:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Informe o título do desafio!'
        })

    if data['descricao'] is None:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Informe detalhes sobre o desafio!'
        })

    # Define o status do desafio
    statusDesafio = StatusDesafio.Cadastrado.value

    if data['liberarDesafio']:
        statusDesafio = StatusDesafio.Publicado.value

    # Recupera o ID da turma e o ID da disciplina
    professorDisciplina = ProfessorDisciplina.query.filter_by(professorId=current_user.id).first()
    professorTurma = ProfessorTurma.query.filter_by(professorId=current_user.id).first()

    # Seta os valores do novo desafio
    desafioId = str(uuid.uuid4())
    novoDesafio = Desafio(id=desafioId,
                          titulo=data['titulo'],
                          descricao=data['descricao'],
                          professorId=current_user.id,
                          turmaId=professorTurma.turmaId,
                          disciplinaId=professorDisciplina.disciplinaId,
                          statusDesafio=statusDesafio,
                          nivelDificuldade=int(data['nivelDificuldade']))

    # Define a pontuação
    atributoPontuacaoDesafio = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
    desafioAtributo = DesafioAtributo(id=str(uuid.uuid4()),
                                      atributoId=atributoPontuacaoDesafio.id,
                                      desafioId=desafioId,
                                      valorAtributo=str(data['pontuacao']))

    # Salva os dados na base
    db.session.add(novoDesafio)
    db.session.add(desafioAtributo)
    db.session.commit()

    # Registra a atividade do usuário
    registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                acao=Acao.AlterarDesafio.value, desafioId=desafioId, observacao=None)

    return jsonify({
        'sucesso': True,
        'mensagem': 'Desafio alterado com sucesso!'
    })


@app.route('/elearning/desafio/<idDesafio>', methods=['DELETE'])
@token_required
def excluir_desafio(current_user, idDesafio):

    # Localiza o desafio pelo ID
    desafio = Desafio.query.filter_by(id=idDesafio).first()

    if desafio is not None:
        # Localiza os atributos do desafio
        desafioAtributos = DesafioAtributo.query.filter_by(desafioId=desafio.id).all()

        # Localiza o desafio e efetua a exclusão lógica
        desafioAExcluir = Desafio.query.filter_by(id=desafio.id).first()
        desafioAExcluir.statusDesafio = StatusDesafio.Excluido.value
        db.session.merge(desafioAExcluir)

        # Commita as alterações
        db.session.commit()

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                    acao=Acao.ExcluirDesafio.value, desafioId=desafio.id, observacao=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio excluído com sucesso!'
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })
