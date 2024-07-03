from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, Acao, Atributo
from app.models import Pessoa, StatusDesafioAluno
from app.models import PessoaDesafio, PessoaAtributo, Notificacao
#from app.batalha_aluno import finalizar_batalha
import uuid, datetime

# Define the blueprint: 'desafio_professor', set its url prefix: app.url/auth
mod_desafio_corrigir = Blueprint('desafio_corrigir', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento dos desafios a corrigir pelos professores
Recursos
- DELETE - /desafio/<idDesafio>/corrigir -> Rejeitar desafio.
- PUT - /desafio/<idDesafio>/corrigir -> Concluir o desafio.
- GET - /desafio/corrigir -> listar todos os desafios a corrigir.
- GET - /desafio/<idDesafio>/corrigir -> visualizar o desafio a ser corrigido.
"""

# Recupera todos os desafios a corrigir do professor
@mod_desafio_corrigir.route('/desafio/corrigir', methods=['GET'])
@token_required
def listar_desafios_a_corrigir(current_user):
    # Traz os desafios a corrigir do professor
    result = db.session.query(PessoaDesafio, Desafio).filter(Desafio.id == PessoaDesafio.desafioId, 
        PessoaDesafio.statusDesafioAluno==StatusDesafioAluno.Corrigir.value, 
        Desafio.professorId==current_user.id).all()
    
    resultado = []
    if result is not None:
        for pessoaDesafio, desafio in result:

            # Traz os dados do aluno
            aluno = Pessoa.query.filter_by(id=pessoaDesafio.pessoaId).first()

            dados = {}
            dados['idDesafio'] = pessoaDesafio.id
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


@mod_desafio_corrigir.route('/desafio/<idDesafio>/corrigir', methods=['GET'])
@token_required
def visualizar_desafio_a_corrigir(current_user, idDesafio):
    # Traz o desafio a corrigir selecionado pelo professor
    result = db.session.query(PessoaDesafio, Desafio).filter(Desafio.id == PessoaDesafio.desafioId,
        PessoaDesafio.id == idDesafio, 
        PessoaDesafio.statusDesafioAluno==StatusDesafioAluno.Corrigir.value, 
        Desafio.professorId==current_user.id).first()
    
    if result is not None:
        pessoaDesafio, desafio = result

        # Traz os dados do aluno
        aluno = Pessoa.query.filter_by(id=pessoaDesafio.pessoaId).first()

        # Recupera a pontuação do desafio
        atributo = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
        desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributo.id, desafioId=desafio.id).first()

        dados = {}
        dados['idDesafio'] = pessoaDesafio.id
        dados['tituloDesafio'] = desafio.titulo
        dados['descricaoDesafio'] = desafio.descricao
        dados['urlTrabalho'] = desafio.url
        dados['urlResolucao'] = pessoaDesafio.url
        dados['dataExpiracao'] = desafio.dataExpiracao
        dados['pontuacao'] = int(desafioAtributo.valorAtributo)
        dados['nivelDificuldade'] = desafio.nivelDificuldade
        dados['nomeAluno'] = aluno.nome

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                    acao=Acao.VisualizarDesafio.value, desafioId=desafio.id, observacao=None, batalhaId=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio encontrado!',
            'desafio': dados
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Nenhum desafio encontrado!'
    })


@mod_desafio_corrigir.route('/desafio/<idDesafio>/corrigir', methods=['PUT'])
@token_required
def concluir_desafio_a_corrigir(current_user, idDesafio):
    # Busca o desafio a ser atualizado para validar os requisitos
    result = db.session.query(PessoaDesafio, Desafio).filter(Desafio.id == PessoaDesafio.desafioId,
                                                             PessoaDesafio.id == idDesafio,
                                                             PessoaDesafio.statusDesafioAluno == StatusDesafioAluno.Corrigir.value,
                                                             Desafio.professorId == current_user.id).first()

    if result is not None:
        pessoaDesafio, desafio = result

        # Busca o desafio para alterar
        alterarDesafio = PessoaDesafio.query.filter_by(id=pessoaDesafio.id).first()

        # Altera o desafio e salva as mudanças na base
        alterarDesafio.statusDesafioAluno = StatusDesafioAluno.Concluido.value
        db.session.merge(alterarDesafio)

        
        # Contabiliza a pontuação do aluno
        
        atributoPontuacaoAluno = Atributo.query.filter_by(nome='PONTUACAO_GERAL_ALUNO').first()
        atributoPontuacaoDesafio = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
        pessoaAtributo = PessoaAtributo.query.filter_by(atributoId=atributoPontuacaoAluno.id, pessoaId=pessoaDesafio.pessoaId).first()
        desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributoPontuacaoDesafio.id, desafioId=desafio.id).first()

        pontuacaoAluno = int(pessoaAtributo.valorAtributo)
        pontuacaoAluno = pontuacaoAluno + int(desafioAtributo.valorAtributo)

        pessoaAtributo.valorAtributo = str(pontuacaoAluno)
        db.session.merge(pessoaAtributo)

        # Registra a notificação 
        pessoaAluno = Pessoa.query.filter_by(id=pessoaDesafio.pessoaId).first()
        pessoaProfessor = Pessoa.query.filter_by(id=current_user.id).first()
        mensagemNotificacao = "Parabéns " + pessoaAluno.nome + ", professor(a) " + pessoaProfessor.nome + " aceitou seu desafio! Você ganhou " + desafioAtributo.valorAtributo +" de pontuação!"
        notificacao = Notificacao(id=str(uuid.uuid4()), 
                                  mensagem = mensagemNotificacao, 
                                  dataHora = datetime.datetime.utcnow(),
                                  visualizado = False,
                                  pessoaId = pessoaAluno.id)
        
        # Salva a notificação na base
        db.session.add(notificacao)

        # Invoca o método que gerencia o status das batalhas aceitas pelo aluno.


        # Salva todas as mudanças na base
        db.session.commit()

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                    acao=Acao.ConcluirDesafio.value, desafioId=alterarDesafio.desafioId, observacao=None, batalhaId=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio concluído com sucesso! Pontuação concedida ao aluno.'
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })


@mod_desafio_corrigir.route('/desafio/<idDesafio>/corrigir', methods=['DELETE'])
@token_required
def rejeitar_desafio_a_corrigir(current_user, idDesafio):
    # Busca o desafio a ser atualizado para validar os requisitos
    result = db.session.query(PessoaDesafio, Desafio).filter(Desafio.id == PessoaDesafio.desafioId,
                                                             PessoaDesafio.id == idDesafio,
                                                             PessoaDesafio.statusDesafioAluno == StatusDesafioAluno.Corrigir.value,
                                                             Desafio.professorId == current_user.id).first()

    if result is not None:
        pessoaDesafio, desafio = result

        # Busca o desafio para alterar
        alterarDesafio = PessoaDesafio.query.filter_by(id=pessoaDesafio.id).first()

        # Altera o desafio e salva as mudanças na base
        alterarDesafio.statusDesafioAluno = StatusDesafioAluno.Rejeitado.value
        db.session.merge(alterarDesafio)

        # Registra a notificação 
        pessoaAluno = Pessoa.query.filter_by(id=pessoaDesafio.pessoaId).first()
        pessoaProfessor = Pessoa.query.filter_by(id=current_user.id).first()
        mensagemNotificacao = pessoaAluno.nome + ", infelizmente o professor(a) " + pessoaProfessor.nome + " rejeitou seu desafio! Nenhuma pontuação foi concedida!"
        notificacao = Notificacao(id=str(uuid.uuid4()), 
                                  mensagem = mensagemNotificacao, 
                                  dataHora = datetime.datetime.utcnow(),
                                  visualizado = False,
                                  pessoaId = pessoaAluno.id)
        
        # Salva a notificação na base
        db.session.add(notificacao)

        db.session.commit()

        # Invoca o método que determina a conclusão da batalha
        #finalizar_batalha(current_user, idDesafio)

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                    acao=Acao.RejeitarDesafio.value, desafioId=alterarDesafio.desafioId, observacao=None, batalhaId=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Desafio rejeitado! Nenhum ponto foi dado ao aluno.'
        })

    return jsonify({
        'sucesso': False,
        'mensagem': 'Desafio não encontrado!'
    })