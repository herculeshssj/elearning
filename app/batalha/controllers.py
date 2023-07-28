from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, Acao, Atributo
from app.models import Pessoa, StatusDesafioAluno
from app.models import PessoaDesafio, PessoaAtributo
from app.models import Conquista, Carrinho, HistoricoCompra
import traceback, uuid, datetime

# Define the blueprint: 'batalha', set its url prefix: app.url/auth
mod_batalha = Blueprint('batalha', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento das batalhas

GET - /batalhas - lista todas as batalhas
GET - /batalhas/cadastrado - lista todas as batalhas cadastradas
GET - /batalhas/ativo - lista todas as batalhas ativas
GET - /batalhas/encerrado - lista todas as batalhas encerradas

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

VisualizarBatalha
VenceuBatalha
PerdeuBatalha
CadastrarBatalha
AlterarBatalha
ExcluirBatalha
AdicionarDesafioBatalha
RemoverDesafioBatalha
"""


"""
GET - /batalhas - lista todas as batalhas
"""
@mod_batalha.route('/batalhas', methods=['GET'])
@token_required
def listar_batalhas(current_user):
    pass


"""
GET - /batalhas/cadastrado - lista todas as batalhas cadastradas
"""
@mod_batalha.route('/batalhas/cadastrado', methods=['GET'])
@token_required
def listar_batalhas_ativas(current_user):
    pass


"""
GET - /batalhas/ativo - lista todas as batalhas ativas
"""
@mod_batalha.route('/batalhas/ativo', methods=['GET'])
@token_required
def listar_batalhas_cadastradas(current_user):
    pass


"""
GET - /batalhas/encerrado - lista todas as batalhas encerradas
"""
@mod_batalha.route('/batalhas/encerrado', methods=['GET'])
@token_required
def listar_batalhas_encerradas(current_user):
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

