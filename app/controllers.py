from flask import json, jsonify, make_response, request
from werkzeug.security import check_password_hash
from flask_cors import cross_origin
from functools import wraps
from app.models import Acao, Pessoa, Atividade
from app import app, db
from app.util import *
import datetime
import uuid
import jwt
import traceback
import time

# Decorator para validar o token do usuário
from app.util.util_func import e_vazio

"""
Validação de token de sessão do usuário
"""
def token_required(f):
    @wraps(f)
    def decorator(*args, **kwargs):
        token = None
        if 'x-access-tokens' in request.headers:
            token = request.headers['x-access-tokens']

        if not token:
            resposta = jsonify({
                'sucesso': False,
                'mensagem': 'Um token válido está ausente!'
            })
            return make_response(resposta, 403)
        try:
            data = jwt.decode(token, app.config['SECRET_KEY'], algorithms=["HS512"])
            current_user = Pessoa.query.filter_by(id=data['usuarioId']).first()
        except:
            resposta = jsonify({
                'sucesso': False,
                'mensagem': 'Token é inválido!'
            })
            return make_response(resposta, 403)

        return f(current_user, *args, **kwargs)

    return decorator


# Registra a atividade do usuário na API - método sobrecarregado
def registrar_atividade_usuario(escolaId, pessoaId, desafioId, conquistaId, acao, observacao):
    registrar_atividade_usuario(escolaId=escolaId, 
                                pessoaId=pessoaId, 
                                desafioId=desafioId, 
                                conquistaId=conquistaId, 
                                acao=acao, 
                                observacao=observacao, 
                                batalhaId=None)

# Registra a atividade do usuário na API
def registrar_atividade_usuario(escolaId, pessoaId, desafioId, conquistaId, acao, observacao, batalhaId):
    try:
        # Registrando o login do usuário
        atividade = Atividade(id=str(uuid.uuid4()), escolaId=escolaId, pessoaId=pessoaId,
                            desafioId=desafioId,
                            conquistaId=conquistaId,
                            dataHora=datetime.datetime.utcnow(),
                            acao=acao,
                            observacao=observacao,
                            batalhaId=batalhaId)
        db.session.add(atividade)
        db.session.commit()
    except Exception as e:
        traceback.print_exc()
        db.session.rollback()
        print("Erro: ", e)


# Efetua a autenticação do usuário
@cross_origin()
@app.route('/elearning/autentica', methods=['POST'])
def autenticar_usuario():
    auth = request.get_json()
    if not auth or not auth['matricula'] or not auth['senha'] or not auth['escola']:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Escola, matrícula e/ou senha vazios!'
        })

    try:
        usuario = Pessoa.query.filter_by(matricula=auth['matricula'], escolaId=auth['escola'], ativo=True).first()
        if usuario is not None and check_password_hash(usuario.senha, auth['senha']):
            token = jwt.encode({'usuarioId': usuario.id, 'exp': datetime.datetime.utcnow() + datetime.timedelta(days=1)},
                            app.config['SECRET_KEY'], "HS512")

            # Registrando o login do usuário
            registrar_atividade_usuario(escolaId=auth['escola'], pessoaId=usuario.id, acao=Acao.Login.value, desafioId=None, conquistaId=None, observacao=None)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Autenticação bem sucedida!',
                'token': token
            })
    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })   

    return jsonify({
        'sucesso': False,
        'mensagem': 'Matrícula e/ou senha incorretos!'
    })


@app.route('/elearning/autentica/metabase', methods=['POST'])
def autenticar_usuario_metabase():
    auth = request.get_json()
    #usuario = auth['username']
    metabase_secret_key = auth['metabase_key']
    object_type = auth['object_type']
    object_id = auth['object_id']

    try:

        if (object_type == 'question'):
            payload = {
                "resource": {"question": object_id},
                "params": {                     
                },
                "exp": round(time.time()) + (60 * 10) # 10 minute expiration
            }
        else:
            payload = {
                "resource": {"dashboard": object_id},
                "params": {                    
                },
                "exp": round(time.time()) + (60 * 10) # 10 minute expiration
            }

        token = jwt.encode(payload, metabase_secret_key, algorithm="HS256")

        print(payload)

        return jsonify({
                'sucesso': True,
                'mensagem': 'Token gerado!',
                'token': token
            })
        
    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })   
