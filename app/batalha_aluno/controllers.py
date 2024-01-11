from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Batalha, Acao, Desafio, BatalhaDesafio
from app.models import StatusBatalha, StatusDesafio
from app.models import Pessoa, Disciplina, Turma, Atributo, DesafioAtributo
from app.models import ProfessorDisciplina, ProfessorTurma
import traceback, uuid, datetime

# Define the blueprint: 'batalha_aluno', set its url prefix: app.url/auth
mod_batalha_aluno = Blueprint('batalha_aluno', __name__, url_prefix='/elearning')

"""
Blueprint que define os métodos para tratar as batalhas de um aluno.
"""

"""
Métodos:

GET - /batalha/aluno - lista todas as batalhas realizadas pelo aluno
GET - /batalha/aluno/novo - lista todas as batalhas não realizadas pelo aluno
POST - /batalha/<idBatalha>/aluno - inicia uma nova batalha para o aluno
DELETE - /batalha/<idBatalha>/aluno - encerra a batalha informando que o aluno desistiu
GET - /batalha/aluno/status/<status> - lista todas as batalhas realizadas pelo aluno por status
GET - /batalha/<idBatalha>/aluno/desafio - lista todos os desafios contidos na batalha

Outras ações serão realizadas em segundo plano quando os desafios das batalhas forem concluídos.
"""

"""
GET - /batalha/aluno - lista todas as batalhas realizadas pelo aluno
"""
@mod_batalha_aluno.route('/batalha/aluno')
@token_required
def listar_todas_batalhas_aluno(current_user):
    pass


"""
GET - /batalha/aluno/novo - lista todas as batalhas não realizadas pelo aluno
"""
@mod_batalha_aluno.route('/batalha/aluno/novo')
@token_required
def listar_todas_batalhas_novas_aluno(current_user):
    pass


"""
POST - /batalha/<idBatalha>/aluno - inicia uma nova batalha para o aluno
"""
@mod_batalha_aluno.route('/batalha/<idBatalha>/aluno')
@token_required
def iniciar_nova_batalha_aluno(current_user, idBatalha):
    pass


"""
DELETE - /batalha/<idBatalha>/aluno - encerra a batalha informando que o aluno desistiu
"""
@mod_batalha_aluno.route('/batalha/<idBatalha>/aluno')
@token_required
def desistir_batalha_aluno(current_user, idBatalha):
    pass


"""
GET - /batalha/aluno/status/<status> - lista todas as batalhas realizadas pelo aluno por status
"""
@mod_batalha_aluno.route('/batalha/aluno/status/<status>')
@token_required
def listar_batalhas_aluno_por_status(current_user, status):
    pass


"""
GET - /batalha/<idBatalha>/aluno/desafio - lista todos os desafios contidos na batalha
"""
@mod_batalha_aluno.route('/batalha/<idBatalha>/aluno/desafio')
@token_required
def listar_desafios_batalha_aluno(current_user, idBatalha):
    pass
