from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Batalha, StatusBatalha, Acao
import traceback, uuid, datetime

# Define the blueprint: 'batalha', set its url prefix: app.url/auth
mod_batalha = Blueprint('batalha', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento das batalhas

GET - /batalhas - lista todas as batalhas
GET - /batalhas/status/<statusBatalha> - lista as batalhas de acordo com o estado selecionado

POST - /batalha - cadastra uma batalha
PUT - /batalha/<id> - altera uma batalha
DELETE - /batalha/<id> - exclui uma batalha

GET - /batalha/<idBatalha>/desafio - lista todos os desafios vinculados a batalha
POST - /batalha/<idBatalha>/desafio/<idDesafio> - adiciona um desafio a uma batalha
DELETE - /batalha/<idBatalha>/desafio/<idDesafio> - remove um desafio de uma batalha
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
"""


"""
GET - /batalhas - lista todas as batalhas
"""
@mod_batalha.route('/batalhas', methods=['GET'])
@token_required
def listar_batalhas(current_user):
    pass


"""
GET - /batalhas/status/<statusBatalha> - lista todas as batalhas a partir do seu status
"""
@mod_batalha.route('/batalhas/status/<statusBatalha>', methods=['GET'])
@token_required
def listar_batalhas_por_status(current_user, statusBatalha):
    try:

        # Traz todas as batalhas
        batalhas = Batalha.query.filter_by(statusBatalha=statusBatalha).all()

        resultados = []
        if batalhas is not None:
            for batalha in batalhas:
                dados = {}
                dados['id'] = batalha.id
                dados['descricao'] = batalha.descricao
                dados['statusBatalha'] = batalha.statusBatalha

                resultados.append(dados)
            
            return jsonify({
                'sucesso': True,
                'mensagem': 'Batalhas encontradas!',
                'desafios': sorted(resultados, key=lambda d: d['descricao'])
            })

        else:
            return jsonify({
                'sucesso': True,
                'mensagem': 'Nenhuma batalha encontrada!'
            })

    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
POST - /batalha - cadastra uma batalha
"""
@mod_batalha.route('/batalha', methods=['POST'])
@token_required
def cadastrar_batalha(current_user):
    try:
        
        # Salva o conteúdo do request
        data = request.get_json()

        # Valida o preenchimento dos campos obrigatórios
        if data['descricao'] is None or len(data['descricao']) == 0:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Informe detalhes sobre a batalha!'
            })
        
        # Define o status da batalha
        statusBatalha = StatusBatalha.Cadastrado.value

        # Seta os valores da nova batalha
        batalhaId = str(uuid.uuid4())
        novaBatalha = Batalha(id=batalhaId, descricao=data['descricao'], statusBatalha=statusBatalha)

        # Salva os dados na base
        db.session.add(novaBatalha)
        db.session.commit()

        # Registra a atividade do usuário
        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                acao=Acao.CadastrarBatalha.value, desafioId=None, observacao=None, batalhaId=batalhaId)

        return jsonify({
            'sucesso': True,
            'mensagem': 'Batalha cadastrada com sucesso!'
        })

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })



"""
PUT - /batalha/<id> - altera uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>', methods=['PUT'])
@token_required
def alterar_batalha(current_user, idBatalha):
    try:

        # Salva o conteúdo do request
        data = request.get_json()

        # Busca a batalha
        batalha = Batalha.query.filter(Batalha.id == idBatalha, Batalha.statusBatalha != StatusBatalha.Excluido.value).first()

        # Verifica qual status foi informado
        switcher = {
            'CADASTRADO': StatusBatalha.Cadastrado.value,
            'ATIVO': StatusBatalha.Ativo.value,
            'ENCERRADO': StatusBatalha.Encerrado.value
        }
        statusBatalha = switcher.get(data['statusBatalha'], StatusBatalha.Cadastrado.value)

        if batalha is not None:

            # Seta os novos atributos na batalha
            batalha.descricao = data['descricao']
            batalha.statusBatalha = statusBatalha

            # Salva as alterações na base
            db.session.merge(batalha)
            db.session.commit()

            # Verifica o status da batalha para poder determinar qual atividade registrar
            # e retornar a mensagem de retorno adequada.
            if statusBatalha == StatusBatalha.Cadastrado.value:
                registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                acao=Acao.AlterarBatalha.value, desafioId=None, observacao=None, batalhaId=batalha.id)
                
                return jsonify({
                    'sucesso': True,
                    'mensagem': 'Batalha alterada com sucesso!'
                })
                
            elif statusBatalha == StatusBatalha.Ativo.value:
                registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                acao=Acao.AtivarBatalha.value, desafioId=None, observacao=None, batalhaId=batalha.id)
                
                return jsonify({
                    'sucesso': True,
                    'mensagem': 'Batalha ativada com sucesso!'
                })
            
            else:
                registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                acao=Acao.EncerrarBatalha.value, desafioId=None, observacao=None, batalhaId=batalha.id)
            
                return jsonify({
                    'sucesso': True,
                    'mensagem': 'Batalha encerrada com sucesso!'
                })            

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Batalha não encontrado!'
            })

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
DELETE - /batalha/<id> - exclui uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>', methods=['DELETE'])
@token_required
def excluir_batalha(current_user, idBatalha):
    try:

        # Busca a batalha
        batalha = Batalha.query.filter_by(id=idBatalha).first()

        if batalha is not None:

            # Seta o status de excluído na batalha
            batalha.statusBatalha = StatusBatalha.Excluido.value

            # Salva as alterações na base
            db.session.merge(batalha)
            db.session.commit()

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                acao=Acao.ExcluirBatalha.value, desafioId=None, observacao=None, batalhaId=batalha.id)
                
            return jsonify({
                'sucesso': True,
                'mensagem': 'Batalha excluída com sucesso!'
            })         

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Batalha não encontrado!'
            })

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
POST - /batalha/<id>/desafio - adiciona um desafio a uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>/desafio/<idDesafio>', methods=['POST'])
@token_required
def adicionar_desafio_a_batalha(current_user, idBatalha, idDesafio):
    pass


"""
DELETE - /batalha/<id>/desafio/<id> - remove um desafio de uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>/desafio/<idDesafio>', methods=['DELETE'])
@token_required
def remover_desafio_de_batalha(current_user, idBatalha, idDesafio):
    pass

