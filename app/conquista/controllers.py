from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Desafio, DesafioAtributo, Acao, Atributo
from app.models import Pessoa, StatusDesafioAluno
from app.models import PessoaDesafio, PessoaAtributo
from app.models import Conquista, Carrinho, HistoricoCompra
import traceback, uuid, datetime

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

GET - /conquistas/historico -> lista o histórico de compras do usuário logado
"""

"""
Efetua a aquisição das conquistas contidas no carrinho de compras

POST - /conquistas/carrinho
"""
@mod_conquista.route('/conquistas/carrinho', methods=['POST'])
@token_required
def efetuar_compras_itens_carrinho_compras(current_user):
    try:

        ###### Verifica se o aluno possui pontuação suficiente para efetuar a compra
        atributoPontuacaoAluno = Atributo.query.filter_by(nome='PONTUACAO_GERAL_ALUNO').first()
        pessoaAtributo = PessoaAtributo.query.filter_by(atributoId=atributoPontuacaoAluno.id, pessoaId=current_user.id).first()
        pontuacaoAluno = int(pessoaAtributo.valorAtributo)

        # Itera o carrinho de compras para determinar a quantidade total de pontos
        pontuacaoCarrinho = 0
        itensCarrinho = Carrinho.query.filter_by(pessoaId=current_user.id).all()
        if itensCarrinho is not None:
            for itemCarrinho in itensCarrinho:
                conquista = Conquista.query.filter_by(id=itemCarrinho.conquistaId).first()
                if conquista is not None:
                    pontuacaoCarrinho = pontuacaoCarrinho + (int(conquista.valor) * itemCarrinho.quantidade)
        
        # Verifica as pontuação e retorna mensagem de erro em caso de pontuação insuficiente
        if pontuacaoCarrinho <= pontuacaoAluno:

            ### Itera a lista de itens do carrinho, registrando no histórico de compra as conquistas adquiridas.
            ### Conquistas não recorrentes que já foram adquiridas não são registradas no histórico.
            historico = None
            pontuacaoADebitar = 0
            for itemCarrinho in itensCarrinho:
                conquista = Conquista.query.filter_by(id=itemCarrinho.conquistaId).first()
                # Verifica se a conquista é recorrente, e se já está presente no histórico de compras
                if conquista is not None and conquista.recorrente == False:                    
                    historicoCompra = HistoricoCompra.query.filter_by(conquistaId=conquista.id, pessoaId=current_user.id).first()
                    if historicoCompra is not None:
                        # Segue para o próximo item do carrinho de compras
                        continue
                    else:
                        historico = HistoricoCompra(id=str(uuid.uuid4()), conquistaId=conquista.id, quantidade=itemCarrinho.quantidade, 
                                                    valor=conquista.valor, dataCompra=datetime.datetime.utcnow(), pessoaId=current_user.id)
                        pontuacaoADebitar = pontuacaoADebitar + int(conquista.valor)
                
                # Cria a instância de HistoricoCompra para itens recorrentes
                if historico is None:
                    historico = HistoricoCompra(id=str(uuid.uuid4()), conquistaId=conquista.id, quantidade=itemCarrinho.quantidade, 
                                                    valor=conquista.valor, dataCompra=datetime.datetime.utcnow(), pessoaId=current_user.id)
                    pontuacaoADebitar = pontuacaoADebitar + (int(conquista.valor) * itemCarrinho.quantidade)

                # Salva o histórico
                db.session.add(historico)

            ### Debita da pontuação do aluno os itens que efetivamente foram registrados no histórico. 
            pessoaAtributo.valorAtributo = int(pessoaAtributo.valorAtributo) - pontuacaoADebitar

            # Salva a pontuação do aluno
            db.session.merge(pessoaAtributo)

            ### Por fim, limpa o carrinho de compras do aluno
            for item in itensCarrinho:
                itemCarrinho = Carrinho.query.filter_by(id=item.id).first()
                db.session.delete(itemCarrinho)

            ### Salvando todas as alterações
            db.session.commit()

            # Registra a atividade
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.EfetuarCompra.value, desafioId=None, conquistaId=None, observacao=None, batalhaId=None)

            return jsonify({
                    'sucesso': True,
                    'mensagem': 'Conquistas adquiridas com sucesso!'
                })
        else:
            return jsonify({
                    'sucesso': False,
                    'mensagem': 'Pontuação insuficiente para efetuar a compra!'
                })
    
    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
Lista o histórico de compras de conquistas

GET - /conquistas/historico
"""
@mod_conquista.route('/conquistas/historico', methods=['GET'])
@token_required
def buscar_historico_conquistas(current_user):
    try:
        historicoCompras = HistoricoCompra.query.filter_by(pessoaId=current_user.id).all()
        resultado = []
        if historicoCompras is not None:
            for historico in historicoCompras:

                # Recupera os detalhes da conquista
                conquista = Conquista.query.filter_by(id=historico.conquistaId).first()

                dados = {}
                dados['id'] = historico.id
                dados['conquistaId'] = conquista.id
                dados['conquista'] = conquista.descricao
                dados['recorrente'] = conquista.recorrente
                dados['valor'] = historico.valor
                dados['quantidade'] = historico.quantidade
                dados['dataCompra'] = historico.dataCompra
                
                resultado.append(dados)

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.VisualizarHistorico.value , desafioId=None, conquistaId=None, observacao=None, batalhaId=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Itens encontradas!',
            'historico': sorted(resultado, key=lambda d: d['dataCompra'], reverse=True)
        })
        
    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
Exclui todos os itens contidos no carrinho de compras

DELETE - /conquistas/carrinho
"""
@mod_conquista.route('/conquistas/carrinho', methods=['DELETE'])
@token_required
def excluir_todos_itens_carrinho_compras(current_user):
    try:

        # Busca todos os itens do carrinho do usuário
        itensCarrinho = Carrinho.query.filter_by(pessoaId=current_user.id).all()

        if itensCarrinho is not None:
            # Itera a listagem excluindo todos os itens do carrinho
            for item in itensCarrinho:
                itemCarrinho = Carrinho.query.filter_by(id=item.id).first()
                db.session.delete(itemCarrinho)

        # Ao final, salva as mudanças na base
        db.session.commit()

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.LimparCarrinho.value, desafioId=None, conquistaId=None, observacao=None, batalhaId=None)
            
        return jsonify({
                'sucesso': True,
                'mensagem': 'Carrinho limpo!'
            })       

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
Retorna a lista de conquistas contidas no carrinho de compras

GET - /conquistas/carrinho
"""
@mod_conquista.route('/conquistas/carrinho', methods=['GET'])
@token_required
def buscar_todos_itens_carrinho_compras(current_user):
    try:
        itensCarrinho = Carrinho.query.filter_by(pessoaId=current_user.id).all()
        resultado = []
        if itensCarrinho is not None:
            for itemCarrinho in itensCarrinho:

                # Recupera os detalhes da conquista
                conquista = Conquista.query.filter_by(id=itemCarrinho.conquistaId).first()

                dados = {}
                dados['id'] = itemCarrinho.id
                dados['conquistaId'] = conquista.id
                dados['conquista'] = conquista.descricao
                dados['recorrente'] = conquista.recorrente
                dados['valor'] = conquista.valor
                dados['quantidade'] = itemCarrinho.quantidade
                
                resultado.append(dados)

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.VisualizarCarrinho.value, desafioId=None, conquistaId=None, observacao=None, batalhaId=None)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Itens encontradas!',
            'carrinho': resultado
        })
        
    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
Remove uma conquista no carrinho de compras

DELETE - /conquista/<idConquista>/carrinho
"""
@mod_conquista.route('/conquista/<idConquista>/carrinho', methods=['DELETE'])
@token_required
def remover_item_carrinho_compras(current_user, idConquista):
    try:

        # Busca o item do carrinho
        itemCarrinho = Carrinho.query.filter_by(conquistaId=idConquista, pessoaId=current_user.id).first()

        if itemCarrinho is not None:
            # Realiza a exclusão do item do carrinho            
            db.session.delete(itemCarrinho)

            # Ao final, salva as mudanças na base
            db.session.commit()

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.ConquistaRemover, desafioId=None, conquistaId=idConquista, observacao=None, batalhaId=None)
            
            return jsonify({
                    'sucesso': True,
                    'mensagem': 'Item excluído do carrinho!'
                })
        else:
            return jsonify({
                    'sucesso': False,
                    'mensagem': 'Item não encontrado!'
                })

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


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
    try:
        
        # Busca a conquista
        conquista = Conquista.query.filter_by(id=idConquista).first()

        if conquista is not None:
            # Verifica se a conquista não recorrente está presente no carrinho
            conquistasExistentes = Carrinho.query.filter_by(conquistaId=idConquista, pessoaId=current_user.id).all()
            if conquistasExistentes and conquista.recorrente == False:
                return jsonify({
                    'sucesso': False,
                    'mensagem': 'Conquista já foi adicionada no carrinho!'
                })
            
            # Caso a conquista seja recorrente, soma-se a quantidade caso a conquista esteja presente no carrinho
            quantidadeItens = 1
            if conquista.recorrente == True:
                conquistaExistente = Carrinho.query.filter_by(conquistaId=idConquista, pessoaId=current_user.id).first()
                if conquistaExistente is not None:
                    # Soma a quantidade a salva no carrinho                    
                    conquistaExistente.quantidade += 1
                    db.session.merge(conquistaExistente)
                else:
                    # Adiciona a conquista no carrinho
                    carrinho = Carrinho(id=str(uuid.uuid4()), conquistaId=conquista.id, quantidade=quantidadeItens, pessoaId=current_user.id)
                    db.session.add(carrinho)    

            else:            
                # Adiciona a conquista no carrinho
                carrinho = Carrinho(id=str(uuid.uuid4()), conquistaId=conquista.id, quantidade=quantidadeItens, pessoaId=current_user.id)
                db.session.add(carrinho)

            # Salva as alterações na base
            db.session.commit()

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id,
                                        acao=Acao.ConquistaAdicionar.value, desafioId=None, conquistaId=idConquista, observacao=None, batalhaId=None)
            
            return jsonify({
                    'sucesso': True,
                    'mensagem': 'Conquista adicionada no carrinho!'
                })
            
        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Conquista não encontrada!'
            })        

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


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
