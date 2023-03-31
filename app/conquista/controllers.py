from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, Acao, Atributo
from app.models import Pessoa, StatusDesafioAluno
from app.models import PessoaDesafio, PessoaAtributo
from app.models import Conquista

# Define the blueprint: 'conquista', set its url prefix: app.url/auth
mod_conquista = Blueprint('conquista', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento das conquistas do aluno
"""

"""
Retorna a lista de conquistas disponíveis para adquirir
"""
@mod_conquista.route('/conquistas', methods=['GET'])
@token_required
def buscar_todas_conquistas(current_user):
    try:
        conquistas = Conquista.query.all()
        resultado = []
        if conquistas is not None:
            for conquista in conquistas:

                # Recupera a descrição do atributo
                atributo = Atributo.query.filter_by(atributoId=conquista.atributoId).first()

                dados = {}
                dados['id'] = conquista.id
                dados['atributoId'] = conquista.atributoId
                dados['atributo'] = atributo.nome
                dados['descricao'] = conquista.descricao
                dados['recorrente'] = conquista.recorrente
                dados['valor'] = conquista.valor
                dados['ativo'] = conquista.ativo
                resultado.append(dados)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Conquistas encontradas!',
                'conquistas': resultado
            })
        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Conquistas não encontradas!'
            })
    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })