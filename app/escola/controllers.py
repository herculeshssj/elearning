import traceback
from flask import jsonify, request, Blueprint
from app import db
from app.models import Escola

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
    try:
        escolas = Escola.query.all()
        resultado = []
        if escolas is not None:
            for escola in escolas:
                dados = {}
                dados['id'] = escola.id
                dados['nome'] = escola.nome
                resultado.append(dados)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Escolas encontradas!',
                'escolas': resultado
            })
        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Escolas não encontradas!'
            })
    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })