from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, Acao, Atributo
from app.models import Pessoa, StatusDesafioAluno
from app.models import PessoaDesafio, PessoaAtributo

# Define the blueprint: 'desafio_professor', set its url prefix: app.url/auth
mod_peso_medida = Blueprint('peso_medida', __name__, url_prefix='/elearning')