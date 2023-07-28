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

def listar_batalhas():
    pass

def listar_batalhas_ativas():
    pass

def listar_batalhas_cadastradas():
    pass

def listar_batalhas_encerradas():
    pass

def cadastrar_batalha():
    pass

def alterar_batalha():
    pass

def excluir_batalha():
    pass

def adicionar_desafio_a_batalha():
    pass

def remover_desafio_de_batalha():
    pass

