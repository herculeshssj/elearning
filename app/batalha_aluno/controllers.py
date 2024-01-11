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