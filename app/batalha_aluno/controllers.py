from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required, registrar_atividade_usuario
from app.models import Batalha, Acao, Desafio, BatalhaDesafio, BatalhaAluno
from app.models import StatusBatalha, StatusBatalhaAluno, StatusDesafioAluno
from app.models import Pessoa, Disciplina, Turma, Atributo, DesafioAtributo
from app.models import ProfessorDisciplina, ProfessorTurma, PessoaDesafio
import traceback, uuid, datetime

# Define the blueprint: 'batalha_aluno', set its url prefix: app.url/auth
mod_batalha_aluno = Blueprint('batalha_aluno', __name__, url_prefix='/elearning')

"""
Blueprint que define os métodos para tratar as batalhas de um aluno.
"""

"""
Métodos:

GET - /batalha/aluno - lista todas as batalhas realizadas pelo aluno
GET - /batalha/aluno/novo - lista todas as batalhas não realizadas pelo aluno
POST - /batalha/<idBatalha>/aluno - inicia uma nova batalha para o aluno
DELETE - /batalha/<idBatalha>/aluno - encerra a batalha informando que o aluno desistiu
GET - /batalha/aluno/status/<status> - lista todas as batalhas realizadas pelo aluno por status

Outras ações serão realizadas em segundo plano quando os desafios das batalhas forem concluídos.
"""

"""
GET - /batalha/aluno - lista todas as batalhas realizadas pelo aluno
"""
@mod_batalha_aluno.route('/batalha/aluno')
@token_required
def listar_todas_batalhas_aluno(current_user):
    try:
        # Traz todas as batalhas aceitas pelo aluno
        batalhasAceitas = BatalhaAluno.query.filter_by(pessoaId=current_user.id).all()

        resultados = []
        if batalhasAceitas is not None:
            for batalhaAceita in batalhasAceitas:
                # Traz as informações da batalha
                batalha = Batalha.query.filter_by(id=batalhaAceita.batalhaId).first()

                # Recupera o nome do professor
                professor = Pessoa.query.filter_by(id=batalha.professorId).first()

                # Recupera a disciplina
                disciplina = Disciplina.query.filter_by(id=batalha.disciplinaId).first()

                # Recupera a turma
                turma = Turma.query.filter_by(id=batalha.turmaId).first()

                dados = {}
                dados['id'] = batalha.id
                dados['descricao'] = batalha.descricao
                dados['statusBatalha'] = batalhaAceita.statusBatalha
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
                'batalhas': sorted(resultados, key=lambda d: d['statusBatalha'])
            })

        else:
            return jsonify({
                'sucesso': True,
                'mensagem': 'Nenhuma batalha encontrada!'
            })

    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
GET - /batalha/aluno/novo - lista todas as batalhas não realizadas pelo aluno
"""
@mod_batalha_aluno.route('/batalha/aluno/novo', methods=['GET'])
@token_required
def listar_todas_batalhas_novas_aluno(current_user):
    try:
        batalhas = Batalha.query.filter_by(statusBatalha=StatusBatalha.Ativo.value).all()

        resultados = []
        if batalhas is not None:
            for batalha in batalhas:
                # Verifica se o aluno já aceitou a batalha anteriormente
                batalhaAluno = BatalhaAluno.query.filter_by(batalhaId=batalha.id, pessoaId=current_user.id).first()
                if batalhaAluno is not None:
                    continue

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
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
POST - /batalha/<idBatalha>/aluno - inicia uma nova batalha para o aluno
"""
@mod_batalha_aluno.route('/batalha/<idBatalha>/aluno', methods=['POST'])
@token_required
def iniciar_nova_batalha_aluno(current_user, idBatalha):
    try:
        batalha = Batalha.query.filter_by(id=idBatalha).first()
        
        if batalha is not None:
            # Verifica se a batalha já foi aceita pelo aluno
             batalhaAluno = BatalhaAluno.query.filter_by(batalhaId=idBatalha, pessoaId=current_user.id).first()
             if batalhaAluno is None:
                  # Cria uma nova entrada em BatalhaAluno
                  novaBatalha = BatalhaAluno(id=str(uuid.uuid4()), pessoaId=current_user.id, batalhaId=idBatalha,
                                             statusBatalha=StatusBatalhaAluno.Aceito.value)
                  db.session.add(novaBatalha)

                  # Busca os desafios da batalha
                  desafiosBatalha = BatalhaDesafio.query.filter_by(batalhaId=idBatalha).all()
                  if desafiosBatalha is not None:
                      for desafioBatalha in desafiosBatalha:
                          # Cria uma nova entrada em PessoaDesafio
                          novoDesafio = PessoaDesafio(id=str(uuid.uuid4()), pessoaId=current_user.id, desafioId=desafioBatalha.desafioId,
                                        statusDesafioAluno=StatusDesafioAluno.Aceito.value)
                          db.session.add(novoDesafio)
                        
                  # Salva as alterações
                  db.session.commit()

                  # Registra a atividade do usuário
                  registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.AceitarBatalha.value, desafioId=None, observacao=None, batalhaId=idBatalha)
                  
                  # Registra as atividades do usuário os desafios aceitos
                  desafiosBatalha = BatalhaDesafio.query.filter_by(batalhaId=idBatalha).all()
                  if desafiosBatalha is not None:
                      for desafioBatalha in desafiosBatalha:
                          registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.AceitarDesafio.value, desafioId=desafioBatalha.desafioId, observacao=None, batalhaId=idBatalha)
                  
                  
                  return jsonify({
                        'sucesso': True,
                        'mensagem': 'Batalha aceita com sucesso!'
                    })

             else:
                  return jsonify({
                       'sucesso': False,
                       'mensagem': 'Batalha já foi aceita!'
                  })

        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Batalha não encontrada!'
            })


    except Exception as e:
        db.session.rollback()
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


"""
DELETE - /batalha/<idBatalha>/aluno - encerra a batalha informando que o aluno desistiu
"""
@mod_batalha_aluno.route('/batalha/<idBatalha>/aluno', methods=['DELETE'])
@token_required
def desistir_batalha_aluno(current_user, idBatalha):
    batalha = Batalha.query.filter_by(id=idBatalha).first()

    if batalha is not None:
        # Verifica se a batalha pode ser interrompida
        batalhaAluno = BatalhaAluno.query.filter_by(batalhaId=idBatalha, pessoaId=current_user.id,
                                                    statusBatalha=StatusBatalhaAluno.Aceito.value).first()
        
        if batalhaAluno is not None:
            # Busca a batalha para alterar
            alterarBatalha = BatalhaAluno.query.filter_by(id=batalhaAluno.id).first()

            # Altera a batalha e salva as mudanças na base
            alterarBatalha.statusBatalha = StatusBatalhaAluno.Desistiu.value
            db.session.merge(alterarBatalha)

            # Altera o status dos desafios que o aluno ainda não resolveu
            desafiosBatalha = BatalhaDesafio.query.filter_by(batalhaId=idBatalha).all()
            if desafiosBatalha is not None:
                for desafioBatalha in desafiosBatalha:
                    pessoaDesafio = PessoaDesafio.query.filter_by(pessoaId=current_user.id, desafioId=desafioBatalha.desafioId).first()
                    if pessoaDesafio.statusDesafioAluno == StatusDesafioAluno.Aceito.value:
                        pessoaDesafio.statusDesafioAluno = StatusDesafioAluno.Rejeitado.value
                        db.session.merge(pessoaDesafio)

            # Salva as alterações
            db.session.commit()

            # Registra a atividade do usuário
            registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.DesistiuBatalha.value, desafioId=None, observacao=None, batalhaId=idBatalha)
            
            # Registra nas atividades do usuário os desafios encerrados
            desafiosBatalha = BatalhaDesafio.query.filter_by(batalhaId=idBatalha).all()
            if desafiosBatalha is not None:
                for desafioBatalha in desafiosBatalha:
                    pessoaDesafio = PessoaDesafio.query.filter_by(pessoaId=current_user.id, desafioId=desafioBatalha.desafioId).first()
                    if pessoaDesafio.statusDesafioAluno == StatusDesafioAluno.Rejeitado.value:
                        registrar_atividade_usuario(escolaId=current_user.escolaId, pessoaId=current_user.id, conquistaId=None,
                                        acao=Acao.RejeitarDesafio.value, desafioId=desafioBatalha.desafioId, observacao=None, batalhaId=idBatalha)
            
            return jsonify({
                'sucesso': True,
                'mensagem': 'Batalha foi encerrada!'
            })
        
        else:
            return jsonify({
                'sucesso': False,
                'mensagem': 'Não é possível encerrar esta batalha!'
            })

    else:
        return jsonify({
            'sucesso': False,
            'mensagem': 'Batalha não encontrada!'
        })


"""
GET - /batalha/aluno/status/<status> - lista todas as batalhas realizadas pelo aluno por status
"""
#@mod_batalha_aluno.route('/batalha/aluno/status/<status>')
#@token_required
#def listar_batalhas_aluno_por_status(current_user, status):
#    pass


"""
Método privado que determina o status da batalha após a correção de um desafio pelo professor
Ações que o método será responsável:
- alterar o status da batalha;
- criar uma conquista caso a batalha tenha sido vencida;
- registrar no histórico de compra do aluno a conquista criada.
"""
#def finalizar_batalha(current_user, idDesafio):
#    pass