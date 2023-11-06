from flask import jsonify, request, Blueprint
from app import db
from app.controllers import *
from app.models import *
import uuid
from datetime import datetime

# Define the blueprint: 'desafio_professor', set its url prefix: app.url/auth
mod_desafio_professor = Blueprint('desafio_professor', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento dos desafios pelos professores
Recursos
- GET - /desafio/professor
- GET - /desafio/<idDesafio>/professsor
- POST - /desafio/professor
- PUT - /desafio/<idDesafio>/professor
- DELETE - /desafio/<idDesafio>/professor
- GET - /desafio/professor/<status>
"""


@mod_desafio_professor.route('/desafio/professor', methods=['GET'])
@token_required
def desafio_professor_listar(current_user):
    # Traz todos os desafios do professor de todas as suas turmas, removendo os desafios excluídos
    desafios = db.session.query(Desafio).filter(Desafio.professorId == current_user.id,
                                                Desafio.statusDesafio.notin_([StatusDesafio.Excluido.value])).all()

    resultado = []
    if desafios is not None:
        for desafio in desafios:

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
            dados['nivelDificuldade'] = desafio.nivelDificuldade
            dados['url'] = desafio.url
            dados['dataExpiracao'] = desafio.dataExpiracao

            resultado.append(dados)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafios encontrados!',
            'desafios': sorted(resultado, key=lambda d: d['statusDesafio'], reverse=False)
        })
    else:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Nenhum desafio encontrado!'
        })
    

@mod_desafio_professor.route('/desafio/professor/<status>', methods=['GET'])
@token_required
def desafio_professor_listar_por_status(current_user, status):
    # Verifica qual status foi informado
    switcher = {
        'CADASTRADO' : StatusDesafio.Cadastrado.value,
        'PUBLICADO' : StatusDesafio.Publicado.value,
        'CONCLUIDO' : StatusDesafio.Concluido.value,
        'EXPIRADO' : StatusDesafio.Expirado.value,
        'EXCLUIDO' : StatusDesafio.Excluido.value
    }

    statusDesafioSelecionado = switcher.get(status, StatusDesafio.Cadastrado.value)


    # Traz todos os desafios do professor de todas as suas turmas filtrando por status
    desafios = db.session.query(Desafio).filter(Desafio.professorId == current_user.id,
                                                Desafio.statusDesafio == statusDesafioSelecionado).all()

    resultado = []
    if desafios is not None:
        for desafio in desafios:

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
            dados['nivelDificuldade'] = desafio.nivelDificuldade
            dados['url'] = desafio.url
            dados['dataExpiracao'] = desafio.dataExpiracao

            resultado.append(dados)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafios encontrados!',
            'desafios': sorted(resultado, key=lambda d: d['statusDesafio'], reverse=False)
        })
    else:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Nenhum desafio encontrado!'
        })


@mod_desafio_professor.route('/desafio/<idDesafio>/professor', methods=['GET'])
@token_required
def desafio_professor_visualizar(current_user, idDesafio):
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
            "nivelDificuldade": desafio.nivelDificuldade,
            "url": desafio.url,
            "dataExpiracao": desafio.dataExpiracao
        }

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, desafioId=desafio.id,
                                    conquistaId=None, acao=Acao.VisualizarDesafio.value, observacao=None, batalhaId=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio encontrado!',
            'desafio': data
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })


@mod_desafio_professor.route('/desafio/professor', methods=['POST'])
@token_required
def desafio_professor_salvar(current_user):
    # Salva o conteúdo do request
    data = request.get_json()

    # Valida o preenchimento dos campos obrigatórios
    if data['titulo'] is None or len(data['titulo']) == 0:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Informe o título do desafio!'
        })

    if data['descricao'] is None or len(data['descricao']) == 0:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Informe detalhes sobre o desafio!'
        })

    # Seta a URL do trabalho
    urlTrabalho = None
    if data['url'] is not None and len(data['url']) > 0:
        urlTrabalho = data['url']

    # Seta a data de expiração do trabalho
    dataExpiracao = data.get('dataExpiracao', None)
    if dataExpiracao is not None and len(str(dataExpiracao)) > 0:
        dataExpiracao = datetime.strptime(data['dataExpiracao'], "%Y-%m-%dT%H:%M:%SZ")
    else:
        dataExpiracao = None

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
                          url=urlTrabalho,
                          dataExpiracao=dataExpiracao,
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
    registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                acao=Acao.CadastrarDesafio.value, desafioId=desafioId, observacao=None, batalhaId=None)

    return jsonify({
        'sucesso': True,
        'mensagem': 'Desafio cadastrado com sucesso!'
    })


@mod_desafio_professor.route('/desafio/<idDesafio>/professor', methods=['PUT'])
@token_required
def desafio_professor_alterar(current_user, idDesafio):
    # Salva o conteúdo do request
    data = request.get_json()

    # Define o status do desafio
    statusDesafio = StatusDesafio.Cadastrado.value

    # Define o status do desafio
    if data['liberarDesafio']:
        statusDesafio = StatusDesafio.Publicado.value
    elif data['encerrarDesafio']:
        statusDesafio = StatusDesafio.Concluido.value

    if not statusDesafio == StatusDesafio.Concluido.value:
        # Valida o preenchimento dos campos obrigatórios
        if data['titulo'] is None or len(data['titulo']) == 0:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Informe o título do desafio!'
            })

        if data['descricao'] is None or len(data['descricao']) == 0:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Informe detalhes sobre o desafio!'
            })

        # Seta a URL do trabalho
        urlTrabalho = None
        if data['url'] is not None and len(data['url']) > 0:
            urlTrabalho = data['url']

        # Seta a data de expiração do trabalho
        dataExpiracao = data.get('dataExpiracao', None)
        if dataExpiracao is not None and len(str(dataExpiracao)) > 0:
            dataExpiracao = datetime.strptime(data['dataExpiracao'], "%Y-%m-%dT%H:%M:%SZ")
        else:
            dataExpiracao = None

    # Busca o desafio que será alterado
    desafio = Desafio.query.filter_by(id=idDesafio).first()

    # Seta os novos valores no desafio
    if desafio is not None:

        desafio.statusDesafio = statusDesafio

        if not desafio.statusDesafio == StatusDesafio.Concluido.value:
            desafio.titulo = data['titulo']
            desafio.descricao = data['descricao']

            desafio.nivelDificuldade = int(data['nivelDificuldade'])
            desafio.url = urlTrabalho

            if dataExpiracao is not None:
                desafio.dataExpiracao = dataExpiracao

            # Busca a pontuação do desafio para poder alterar
            atributoPontuacaoDesafio = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
            desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributoPontuacaoDesafio.id,
                                                              desafioId=desafio.id).first()

            desafioAtributo.valorAtributo = str(data['pontuacao'])

            # Salva as alterações na pontuação
            db.session.merge(desafioAtributo)

        # Salva as alterações no desafio
        db.session.merge(desafio)
        # Commita as alterações
        db.session.commit()

        # Registra a atividade do usuário
        if desafio.statusDesafio == StatusDesafio.Cadastrado.value:
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                    acao=Acao.AlterarDesafio.value, desafioId=desafio.id, observacao=None, batalhaId=None)
        elif desafio.statusDesafio == StatusDesafio.Publicado.value:
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.PublicarDesafio.value, desafioId=desafio.id, observacao=None, batalhaId=None)
        elif desafio.statusDesafio == StatusDesafio.Concluido.value:
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.ConcluirDesafio.value, desafioId=desafio.id, observacao=None, batalhaId=None)


        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio alterado com sucesso!'
        })

    else:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Desafio não encontrado!'
        })


@mod_desafio_professor.route('/desafio/<idDesafio>/professor', methods=['DELETE'])
@token_required
def desafio_professor_excluir(current_user, idDesafio):
    # Localiza o desafio pelo ID
    desafio = Desafio.query.filter_by(id=idDesafio).first()

    if desafio is not None:
        # Verifica se o desafio encontra-se cadastrado para ser possível a exclusão do mesmo
        if desafio.statusDesafio != StatusDesafio.Cadastrado.value:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Não é possível excluir desafios publicados!'
            })

        # Localiza os atributos do desafio
        desafioAtributos = DesafioAtributo.query.filter_by(desafioId=desafio.id).all()

        # Localiza o desafio e efetua a exclusão lógica
        desafioAExcluir = Desafio.query.filter_by(id=desafio.id).first()
        desafioAExcluir.statusDesafio = StatusDesafio.Excluido.value
        db.session.merge(desafioAExcluir)

        # Commita as alterações
        db.session.commit()

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                    acao=Acao.ExcluirDesafio.value, desafioId=desafio.id, observacao=None, batalhaId=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio excluído com sucesso!'
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })
