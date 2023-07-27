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