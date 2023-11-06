import traceback
from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Notificacao, Acao
from datetime import datetime, timedelta

# Define the blueprint: 'notificacao', set its url prefix: app.url/auth
mod_notificacao = Blueprint('notificacao', __name__, url_prefix='/elearning')

"""
Métodos REST para visualização das notificações do sistema

- GET - /notificacao - retorna todas as notificações
- GET - /notificacao/<idNotificacao> - retorna os detalhes de uma notificação
- PUT - /notificacao - marca todas as notificações existetes como visualizadas.
"""

"""
Retorna todas as notificações do usuário
"""
@mod_notificacao.route('/notificacao', methods=['GET'])
@token_required
def buscar_todas_notificacoes(current_user):
    try:

        # Traz as notificações do usuário dos últimos 7 dias
        last_seven_days = datetime.today() - timedelta(days=7)
        notificacoes = Notificacao.query.filter(Notificacao.pessoaId == current_user.id, 
                                                Notificacao.dataHora >= last_seven_days).order_by(Notificacao.visualizado.asc(), 
                                                                                                  Notificacao.dataHora.desc()).all()
        resultado = []
        
        if notificacoes is not None:
            for notificacao in notificacoes:

                dados = {}
                dados['id'] = notificacao.id
                dados['mensagem'] = notificacao.mensagem
                dados['dataHora'] = notificacao.dataHora
                dados['visualizado'] = notificacao.visualizado
                resultado.append(dados)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Notificações encontradas!',
                'notificacoes': resultado
            })
        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Nenhuma notificação disponível!'
            })
    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
Retorna os detalhes de uma notificação a partir do seu ID
"""
@mod_notificacao.route('/notificacao/<idNotificacao>', methods=['GET'])
@token_required
def visualizar_notificacao(current_user, idNotificacao):
    try:
        notificacao = Notificacao.query.filter_by(id=idNotificacao).first()

        if notificacao is not None:

            data = {
                "id" : notificacao.id,
                "mensagem" : notificacao.mensagem,
                "dataHora" : notificacao.dataHora,
                "visualizado" : notificacao.visualizado
            }

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, desafioId=None, 
                                        conquistaId=None, acao=Acao.VisualizarNotificacao.value, observacao=None, batalhaId=None)

            # Salva a informação que a notificação já foi visualizada
            notificacao.visualizado = True
            db.session.merge(notificacao)
            db.session.commit()

            return jsonify({
                'sucesso': True,
                'mensagem': 'Notificações encontradas!',
                'notificacao': data
            })

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Notificação não encontrada!'
            })

    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })
    
    
"""
Marca todas as notificações não visualizadas como visualizadas
"""
@mod_notificacao.route('/notificacao', methods=['PUT'])
@token_required
def marcar_notificacoes_como_visualizadas(current_user):
    try:
        
        # Traz todas as notificações do usuário que não foram visualizadas
        notificacoes = Notificacao.query.filter_by(pessoaId=current_user.id, visualizado=False)

        for notificacao in notificacoes:
            # Seta a notificação como visualizada
            notificacao.visualizado = True

            # Salva os dados na base
            db.session.merge(notificacao)

        # Persiste todas as mudanças na base
        db.session.commit()

        # Notifica o usuário da operação bem sucedida
        
        return jsonify({
            'sucesso': True,
            'mensagem': 'Notificações visualizadas!'
        })

    except Exception as e:
        # Faz rollback das mudanças
        db.session.rollback()

        # Envia para o usuário a mensagem de erro
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })