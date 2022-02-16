from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, StatusDesafio, Acao, Atributo, ProfessorDisciplina, ProfessorTurma
from app.models import Pessoa, Turma, StatusDesafioAluno
from app.models import PessoaDesafio
from app.disciplina.models import Disciplina
import uuid
from datetime import datetime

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
    pass


@mod_desafio_corrigir.route('/desafio/<idDesafio>/corrigir', methods=['DELETE'])
@token_required
def rejeitar_desafio_a_corrigir(current_user, idDesafio):
    pass