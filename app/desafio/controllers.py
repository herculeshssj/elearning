from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, Acao, Atributo, StatusDesafio
from app.models import Pessoa, StatusDesafioAluno, Disciplina, Turma
from app.models import PessoaDesafio
import uuid

# Define the blueprint: 'desafio_professor', set its url prefix: app.url/auth
mod_desafio = Blueprint('desafio', __name__, url_prefix='/elearning')


# Recupera todos os desafios disponíveis para o aluno
@mod_desafio.route('/desafios', methods=['GET'])
@token_required
def buscar_todos_desafios_disponiveis(current_user):
    # Traz todos os desafios publicados por todos os professores para todas as turmas da escola do aluno
    desafios = Desafio.query.filter_by(statusDesafio=StatusDesafio.Publicado.value).all()

    resultado = []
    if desafios is not None:
        for desafio in desafios:

            # Caso o desafio tenha sido aceito pelo aluno, o mesmo não aparece na lista geral de desafios            
            pessoaDesafio = PessoaDesafio.query.filter_by(desafioId=desafio.id, pessoaId=current_user.id).first()
            if pessoaDesafio is not None:
                continue

            # Recupera a disciplina
            disciplina = Disciplina.query.filter_by(id=desafio.disciplinaId).first()

            # Verifica se a disciplina pertence à escola do aluno
            if disciplina.escolaId != current_user.escolaId:
                continue

            # Recupera o nome do professor
            professor = Pessoa.query.filter_by(id=desafio.professorId).first()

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
            dados['statusDesafioAluno'] = StatusDesafioAluno.NaoAceito.value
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
@mod_desafio.route('/desafio/<idDesafio>/atributos', methods=['GET'])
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
@mod_desafio.route('/desafio/<idDesafio>', methods=['GET'])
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
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, desafioId=desafio.id, 
                                    conquistaId=None, acao=Acao.VisualizarDesafio.value, observacao=None, batalhaId=None)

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
@mod_desafio.route('/desafio/<idDesafio>/aluno', methods=['POST'])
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
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.AceitarDesafio.value, desafioId=idDesafio, observacao=None, batalhaId=None)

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
@mod_desafio.route('/desafio/<idDesafio>/aluno', methods=['PUT'])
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
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.CorrigirDesafio.value, desafioId=alterarDesafio.desafioId, observacao=None, batalhaId=None)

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
@mod_desafio.route('/desafio/<idDesafio>/aluno', methods=['DELETE'])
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
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.RejeitarDesafio.value, desafioId=alterarDesafio.desafioId, observacao=None, batalhaId=None)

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
@mod_desafio.route('/desafios/aluno', methods=['GET'])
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
@mod_desafio.route('/desafios/aluno/<status>', methods=['GET'])
@token_required
def buscar_todos_desafios_aluno_por_status(current_user, status):

    # Verifica qual status foi informado
    switcher = {
        'ACEITO': StatusDesafioAluno.Aceito.value,
        'CORRIGIR': StatusDesafioAluno.Corrigir.value,
        'CONCLUIDO': StatusDesafioAluno.Concluido.value,
        'REJEITADO': StatusDesafioAluno.Rejeitado.value
    }
    statusDesafioAlunoSelecionado = switcher.get(status, StatusDesafioAluno.Aceito.value)
    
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


# Recupera todos os desafios disponíveis para uma determinada disciplina
@mod_desafio.route('/desafios/disciplina/<idDisciplina>', methods=['GET'])
@token_required
def buscar_todos_desafios_por_disciplina(current_user, idDisciplina):
    pass

    # Traz todos os desafios da disciplina que foram publicados pelos professores
    desafiosDisciplina = Desafio.query.filter_by(disciplinaId=idDisciplina, statusDesafio=StatusDesafio.Publicado.value).all()

    resultado = []
    if desafiosDisciplina is not None:
        for desafio in desafiosDisciplina:
            # Verifica se o desafio já foi aceito pelo aluno, para poder removê-lo da listagem
            pessoaDesafio = PessoaDesafio.query.filter_by(desafioId=desafio.id, pessoaId=current_user.id).first()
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

            # Monta o dicionário de dados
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
            dados['statusDesafioAluno'] = StatusDesafioAluno.NaoAceito.value
            dados['nivelDificuldade'] = desafio.nivelDificuldade

            resultado.append(dados)

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                    acao=Acao.FaseDesafio.value, desafioId=None, observacao=None, batalhaId=None)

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


    """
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
    """