from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required
from app.disciplina.models import Disciplina
from app.escola.models import Escola
import uuid

# Define the blueprint: 'escola', set its url prefix: app.url/auth
mod_escola = Blueprint('escola', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento das escolas
"""

"""
Retorna a lista de escolas cadastradas
"""
@mod_escola.route('/escolas', methods=['GET'])
def buscar_todas_escolas():
    escolas = Escola.query.all()
    resultado = []
    for escola in escolas:
        dados = {}
        dados['id'] = escola.id
        dados['nome'] = escola.nome
        resultado.append(dados)

    return jsonify({'escolas': resultado})