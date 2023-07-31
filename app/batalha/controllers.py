from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, Acao, Atributo
from app.models import Pessoa, StatusDesafioAluno
from app.models import PessoaDesafio, PessoaAtributo
from app.models import Conquista, Carrinho, HistoricoCompra
import traceback, uuid, datetime

# Define the blueprint: 'batalha', set its url prefix: app.url/auth
# mod_batalha = Blueprint('batalha', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento das batalhas

GET - /batalhas - lista todas as batalhas
GET - /batalhas/status/<statusBatalha> - lista as batalhas de acordo com o estado selecionado

POST - /batalha - cadastra uma batalha
PUT - /batalha/<id> - altera uma batalha
DELETE - /batalha/<id> - exclui uma batalha

POST - /batalha/<id>/desafio - adiciona um desafio a uma batalha
DELETE - /batalha/<id>/desafio/<id> - remove um desafio de uma batalha
"""

"""
Informações sobre as ações registradas nas atividades do aluno

Quando um aluno encerrar todos os desafios constantes no desafio,
automaticamente a batalha está ganha e a atividade VenceuBatalha
é registrada no histórico de atividades e uma notificação é
enviada para o aluno.

Quando um aluno possui um desafio que foi rejeitado pelo professor,
automaticamente o aluno perdeu a batalha, e a atividade PerdeuBatalha
é registrado no histórico de atividades e uma notificação é enviada
para o aluno.
"""


"""
GET - /batalhas - lista todas as batalhas
"""
@mod_batalha.route('/batalhas', methods=['GET'])
@token_required
def listar_batalhas(current_user):
    pass


"""
GET - /batalhas/status/<statusBatalha> - lista todas as batalhas a partir do seu status
"""
@mod_batalha.route('/batalhas/status/<statusBatalha>', methods=['GET'])
@token_required
def listar_batalhas(current_user, statusBatalha):
    pass


"""
POST - /batalha - cadastra uma batalha
"""
@mod_batalha.route('/batalha', methods=['POST'])
@token_required
def cadastrar_batalha(current_user):
    pass


"""
PUT - /batalha/<id> - altera uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>', methods=['PUT'])
@token_required
def alterar_batalha(current_user, idBatalha):
    pass


"""
DELETE - /batalha/<id> - exclui uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>', methods=['DELETE'])
@token_required
def excluir_batalha(current_user, idBatalha):
    pass


"""
POST - /batalha/<id>/desafio - adiciona um desafio a uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>/desafio', methods=['POST'])
@token_required
def adicionar_desafio_a_batalha(current_user, idBatalha):
    pass


"""
DELETE - /batalha/<id>/desafio/<id> - remove um desafio de uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>/desafio/<idDesafio>', methods=['DELETE'])
@token_required
def remover_desafio_de_batalha(current_user, idBatalha, idDesafio):
    pass

