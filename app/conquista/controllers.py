from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, Acao, Atributo
from app.models import Pessoa, StatusDesafioAluno
from app.models import PessoaDesafio, PessoaAtributo
from app.models import Conquista
import traceback

# Define the blueprint: 'conquista', set its url prefix: app.url/auth
mod_conquista = Blueprint('conquista', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento das conquistas do aluno

GET - /conquistas -> lista todas as conquistas disponíveis
GET - /conquistas/usuario -> lista todas as conquistas do usuário logado

POST - /conquista/<idConquista>/carrinho -> adiciona uma conquista no carrinho de compras
PUT - /conquista/<idConquista>/carrinho -> altera a quantidade de itens de uma conquista no carrinho
DELETE - /conquista/<idConquista>/carrinho -> remove uma conquista do carrinho de compras
GET - /conquistas/carrinho -> lista todas as conquistas contidas no carrinho de compras
POST - /conquistas/carrinho -> efetua a compra de todas as conquistas contidas no carrinho
DELETE - /conquistas/carrinho -> exclui todos os itens do carrinho

GET - /conquista/historico -> lista o histórico de compras do usuário logado
"""


"""
Lista o histórico de compras de conquistas

GET - /conquistas/historico
"""
@mod_conquista.route('/conquistas/historico', methods=['GET'])
@token_required
def buscar_historico_conquistas(current_user):
    pass


"""
Exclui todos os itens contidos no carrinho de compras

DELETE - /conquistas/carrinho
"""
@mod_conquista.route('/conquistas/carrinho', methods=['DELETE'])
@token_required
def excluir_todos_itens_carrinho_compras(current_user):
    pass


"""
Efetua a aquisição das conquistas contidas no carrinho de compras

POST - /conquistas/carrinho
"""
@mod_conquista.route('/conquistas/carrinho', methods=['POST'])
@token_required
def efetuar_compras_itens_carrinho_compras(current_user):
    pass


"""
Retorna a lista de conquistas contidas no carrinho de compras

GET - /conquistas/carrinho
"""
@mod_conquista.route('/conquistas/carrinho', methods=['GET'])
@token_required
def buscar_todos_itens_carrinho_compras(current_user):
    pass


"""
Remove uma conquista no carrinho de compras

DELETE - /conquista/<idConquista>/carrinho
"""
@mod_conquista.route('/conquista/<idConquista>/carrinho', methods=['DELETE'])
@token_required
def remover_item_carrinho_compras(current_user, idConquista):
    pass


"""
Altera a quantidade de itens de uma conquista no carrinho de compras

PUT - /conquista/<idConquista>/carrinho
"""
@mod_conquista.route('/conquista/<idConquista>/carrinho', methods=['PUT'])
@token_required
def alterar_item_carrinho_compras(current_user, idConquista):
    pass


"""
Adiciona uma conquista no carrinho de compras

POST - /conquista/<idConquista>/carrinho
"""
@mod_conquista.route('/conquista/<idConquista>/carrinho', methods=['POST'])
@token_required
def adicionar_item_carrinho_compras(current_user, idConquista):
    pass


"""
Retorna a lista de conquistas do usuário logado

GET - /conquistas/usuario
"""
@mod_conquista.route('/conquistas/usuario', methods=['GET'])
@token_required
def buscar_todas_conquistas_usuario(current_user):
    pass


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
                atributo = Atributo.query.filter_by(id=conquista.atributoId).first()

                dados = {}
                dados['id'] = conquista.id
                dados['atributoId'] = atributo.id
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