from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Batalha, Acao, Desafio, BatalhaDesafio
from app.models import StatusBatalha, StatusDesafio
from app.models import Pessoa, Disciplina, Turma, Atributo, DesafioAtributo
from app.models import ProfessorDisciplina, ProfessorTurma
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
        batalhas = Batalha.query.filter_by(statusBatalha=statusBatalha, professorId=current_user.id).all()

        resultados = []
        if batalhas is not None:
            for batalha in batalhas:

                # Recupera o nome do professor
                professor = Pessoa.query.filter_by(id=batalha.professorId).first()

                # Recupera a disciplina
                disciplina = Disciplina.query.filter_by(id=batalha.disciplinaId).first()

                # Recupera a turma
                turma = Turma.query.filter_by(id=batalha.turmaId).first()

                dados = {}
                dados['id'] = batalha.id
                dados['descricao'] = batalha.descricao
                dados['statusBatalha'] = batalha.statusBatalha
                dados['professorId'] = batalha.professorId
                dados['professor'] = professor.nome
                dados['disciplinaId'] = batalha.disciplinaId
                dados['disciplina'] = disciplina.nome
                dados['turmaId'] = batalha.turmaId
                dados['turma'] = turma.nome

                resultados.append(dados)
            
            return jsonify({
                'sucesso': True,
                'mensagem': 'Batalhas encontradas!',
                'batalhas': sorted(resultados, key=lambda d: d['descricao'])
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
        
        # Recupera e seta o ID da turma e o ID da disciplina na batalha
        professorDisciplina = ProfessorDisciplina.query.filter_by(professorId=current_user.id).first()
        professorTurma = ProfessorTurma.query.filter_by(professorId=current_user.id).first()

        novaBatalha.professorId = professorDisciplina.professorId
        novaBatalha.disciplinaId = professorDisciplina.disciplinaId
        novaBatalha.turmaId = professorTurma.turmaId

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

            # Verifica se a batalha ativa possui desafios vinculados a ela
            if statusBatalha == StatusBatalha.Ativo.value:
                batalhasDesafio = BatalhaDesafio.query.filter(BatalhaDesafio.batalhaId == idBatalha).all()
                if len(batalhasDesafio) == 0:
                    return jsonify({
                        'sucesso': False,
                        'mensagem': 'Nenhum desafio adicionado à batalha!'
                    })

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
GET - /batalha/<id> - obtém os dados de uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>', methods=['GET'])
@token_required
def obter_dados_batalha(current_user, idBatalha):
    try:

        # Busca a batalha
        batalha = Batalha.query.filter_by(id=idBatalha).first()

        if batalha is not None:

            # Recupera o nome do professor
            professor = Pessoa.query.filter_by(id=batalha.professorId).first()

            # Recupera a disciplina
            disciplina = Disciplina.query.filter_by(id=batalha.disciplinaId).first()

            # Recupera a turma
            turma = Turma.query.filter_by(id=batalha.turmaId).first()

            data = {
                "id": batalha.id,
                "descricao": batalha.descricao,
                "statusBatalha": batalha.statusBatalha,
                "professor": professor.nome,
                "professorId": professor.id,
                "disciplina": disciplina.nome,
                "disciplinaId": disciplina.id,
                "turma": turma.nome,
                "turmaId": turma.id
            }

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                acao=Acao.VisualizarBatalha.value, desafioId=None, observacao=None, batalhaId=batalha.id)
                
            return jsonify({
                'sucesso': True,
                'mensagem': 'Batalha encontrada!',
                'batalha': data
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
POST - /batalha/<idBatalha>/desafio/<idDesafio> - adiciona um desafio a uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>/desafio/<idDesafio>', methods=['POST'])
@token_required
def adicionar_desafio_a_batalha(current_user, idBatalha, idDesafio):
    try:
        
        # Busca a batalha
        batalha = Batalha.query.filter_by(id=idBatalha).first()
        if batalha is not None:
            
            # Busca o desafio. O mesmo precisa estar cadastrado ou publicado
            desafio = db.session.query(Desafio).filter(Desafio.id == idDesafio,
                Desafio.statusDesafio.in_([StatusDesafio.Cadastrado.value, StatusDesafio.Publicado.value])
            ).first()

            if desafio is not None:

                # Verifica se o desafio já foi adicionado na batalha
                batalhaDesafio = BatalhaDesafio.query.filter_by(batalhaId=idBatalha, desafioId=idDesafio).first()
                if batalhaDesafio is not None:
                    return jsonify({
                        'sucesso': False,
                        'mensagem': 'Desafio já adicionado na batalha!'
                    }) 
                
                # Cria um novo objeto BatalhaDesafio
                batalhaDesafioId = str(uuid.uuid4())
                novoBatalhaDesafio = BatalhaDesafio(id=batalhaDesafioId, batalhaId=batalha.id, desafioId=desafio.id)

                # Salva os dados na base
                db.session.add(novoBatalhaDesafio)
                db.session.commit()

                # Registra a atividade do usuário
                registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                acao=Acao.AdicionarDesafioBatalha.value, desafioId=desafio.id, observacao=None, 
                                batalhaId=batalha.id)
                
                return jsonify({
                    'sucesso': True,
                    'mensagem': 'Desafio adicionado a batalha com sucesso!'
                })  

            else:
                return jsonify({
                    'sucesso': False,
                    'mensagem': 'Desafio não encontrado!'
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
DELETE - /batalha/<idBatalha>/desafio/<idDesafio> - remove um desafio de uma batalha
"""
@mod_batalha.route('/batalha/<idBatalha>/desafio/<idDesafio>', methods=['DELETE'])
@token_required
def remover_desafio_de_batalha(current_user, idBatalha, idDesafio):
    try:

        # Busca a BatalhaDesafio de acordo com os IDs informados
        batalhaDesafio = BatalhaDesafio.query.filter_by(batalhaId=idBatalha, desafioId=idDesafio).first()

        if batalhaDesafio is not None:
            
            # Remove o registro e salva as alterações na base
            db.session.delete(batalhaDesafio)
            db.session.commit()

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                            acao=Acao.RemoverDesafioBatalha.value, desafioId=idDesafio, observacao=None, 
                            batalhaId=idBatalha)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Desafio removido da batalha com sucesso!'
            }) 

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Batalha e/ou desafio não encontrados!'
            }) 

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
GET - /batalha/<idBatalha>/desafio - lista todos os desafios vinculados a batalha
"""
@mod_batalha.route('/batalha/<idBatalha>/desafio', methods=['GET'])
@token_required
def listar_batalhas_desafios(current_user, idBatalha):
    try:
        
        # Traz os desafios vinculados a batalha selecionada
        desafiosBatalha = BatalhaDesafio.query.filter_by(batalhaId=idBatalha).all()

        resultado = []
        if desafiosBatalha is not None:
            for desafioBatalha in desafiosBatalha:
                # Busca o desafio
                desafio = Desafio.query.filter_by(id=desafioBatalha.desafioId).first()

                # Recupera o nome do professor
                professor = Pessoa.query.filter_by(id=desafio.professorId).first()

                # Recupera a disciplina
                disciplina = Disciplina.query.filter_by(id=desafio.disciplinaId).first()

                # Recupera a turma
                turma = Turma.query.filter_by(id=desafio.turmaId).first()

                # Recupera a pontuação do desafio
                atributo = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
                desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributo.id, desafioId=desafio.id).first()

                dados = {}
                dados['id'] = desafio.id
                dados['professorId'] = desafio.professorId
                dados['professor'] = professor.nome
                dados['statusDesafio'] = desafio.statusDesafio
                dados['disciplinaId'] = desafio.disciplinaId
                dados['disciplina'] = disciplina.nome
                dados['titulo'] = desafio.titulo
                dados['descricao'] = desafio.descricao
                dados['turmaId'] = desafio.turmaId
                dados['turma'] = turma.nome
                dados['pontuacao'] = int(desafioAtributo.valorAtributo)
                dados['nivelDificuldade'] = desafio.nivelDificuldade
                dados['url'] = desafio.url
                dados['dataExpiracao'] = desafio.dataExpiracao

                resultado.append(dados)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Desafios encontrados!',
                'desafios': sorted(resultado, key=lambda d: d['statusDesafio'], reverse=False)
            })

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Nenhum desafio encontrado!'
            })

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
GET - /batalha/<idBatalha>/desafio/naoincluso - lista todos os desafios cadastrados e ativos
    que não foram inclusos na batalha selecionada.

    Na ausência de URI melhor, criei este para poder realizar a consulta.
"""
@mod_batalha.route('/batalha/<idBatalha>/desafio/naoincluso', methods=['GET'])
@token_required
def listar_batalhas_desafios_nao_inclusos(current_user, idBatalha):
    try:
        
        desafios = db.session.query(Desafio).filter(Desafio.professorId == current_user.id,
                                                Desafio.statusDesafio.in_([StatusDesafio.Cadastrado.value, StatusDesafio.Publicado.value])).all()
        

        """ Exemplo de prepared statement - lembrando que na função text() são três aspas duplas (docstring)
        user = session.query(User).from_statement(
            text(""SELECT * FROM users where name=:name"")
        ).params(name="ed").all()
        """
        
        resultado = []
        if desafios is not None:
            for desafio in desafios:
                # Verifica se o desafio já foi adicionado a batalha
                batalhaDesafio = BatalhaDesafio.query.filter_by(batalhaId=idBatalha, desafioId=desafio.id).first()
                if batalhaDesafio is not None:
                    continue
                
                # Recupera o nome do professor
                professor = Pessoa.query.filter_by(id=desafio.professorId).first()

                # Recupera a disciplina
                disciplina = Disciplina.query.filter_by(id=desafio.disciplinaId).first()

                # Recupera a turma
                turma = Turma.query.filter_by(id=desafio.turmaId).first()

                # Recupera a pontuação do desafio
                atributo = Atributo.query.filter_by(nome='PONTUACAO_DESAFIO').first()
                desafioAtributo = DesafioAtributo.query.filter_by(atributoId=atributo.id, desafioId=desafio.id).first()

                dados = {}
                dados['id'] = desafio.id
                dados['professorId'] = desafio.professorId
                dados['professor'] = professor.nome
                dados['statusDesafio'] = desafio.statusDesafio
                dados['disciplinaId'] = desafio.disciplinaId
                dados['disciplina'] = disciplina.nome
                dados['titulo'] = desafio.titulo
                dados['descricao'] = desafio.descricao
                dados['turmaId'] = desafio.turmaId
                dados['turma'] = turma.nome
                dados['pontuacao'] = int(desafioAtributo.valorAtributo)
                dados['nivelDificuldade'] = desafio.nivelDificuldade
                dados['url'] = desafio.url
                dados['dataExpiracao'] = desafio.dataExpiracao

                resultado.append(dados)

            return jsonify({
                'sucesso': True,
                'mensagem': 'Desafios encontrados!',
                'desafios': sorted(resultado, key=lambda d: d['statusDesafio'], reverse=False)
            })   

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Nenhum desafio encontrado!'
            })

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })

