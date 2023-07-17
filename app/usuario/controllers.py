import traceback
from flask import jsonify, request, Blueprint
from app import db
from app.controllers import *
from app.models import *
from app.usuario.models import *
from datetime import datetime, timedelta


# Define the blueprint: 'usuario', set its url prefix: app.url/auth
mod_usuario = Blueprint('usuario', __name__, url_prefix='/elearning')


"""
Métodos REST para gerenciamento das informações do usuário
Recursos
- GET - /usuario
- POST - /usuario/disciplina
"""


# Salva as disciplinas favoritas do usuário
@mod_usuario.route('/usuario/disciplina', methods=['POST'])
@token_required
def salvar_disciplinas_favoritas(current_user):
    try:
        
        # Salva os dados do Json no VO
        disciplinasUsuario = DisciplinaUsuarioVO(request.get_json())
        
        # Obtém o ID dos atributos das disciplinas favoritas
        disciplina1Atributo = Atributo.query.filter_by(nome='DISCIPLINA_FAVORITA1').first()
        disciplina2Atributo = Atributo.query.filter_by(nome='DISCIPLINA_FAVORITA2').first()
        disciplina3Atributo = Atributo.query.filter_by(nome='DISCIPLINA_FAVORITA3').first()

        # Seta o valor da disciplina favorita 1
        pessoaAtributo = PessoaAtributo.query.filter_by(atributoId=disciplina1Atributo.id, pessoaId=current_user.id).first()
        if pessoaAtributo is not None:
            pessoaAtributo.valorAtributo = disciplinasUsuario.disciplina_favorita1
            db.session.merge(pessoaAtributo)
        else:
            pessoaAtributo = PessoaAtributo(id=str(uuid.uuid4()), 
                atributoId=disciplina1Atributo.id, 
                pessoaId=current_user.id, 
                valorAtributo=disciplinasUsuario.disciplina_favorita1)
            db.session.add(pessoaAtributo)


        # Seta o valor da disciplina favorita 2
        pessoaAtributo = PessoaAtributo.query.filter_by(atributoId=disciplina2Atributo.id, pessoaId=current_user.id).first()
        if pessoaAtributo is not None:
            pessoaAtributo.valorAtributo = disciplinasUsuario.disciplina_favorita2
            db.session.merge(pessoaAtributo)
        else:
            pessoaAtributo = PessoaAtributo(id=str(uuid.uuid4()), 
                atributoId=disciplina2Atributo.id, 
                pessoaId=current_user.id, 
                valorAtributo=disciplinasUsuario.disciplina_favorita2)
            db.session.add(pessoaAtributo)


        # Seta o valor da disciplina favorita 3
        pessoaAtributo = PessoaAtributo.query.filter_by(atributoId=disciplina3Atributo.id, pessoaId=current_user.id).first()
        if pessoaAtributo is not None:
            pessoaAtributo.valorAtributo = disciplinasUsuario.disciplina_favorita3
            db.session.merge(pessoaAtributo)
        else:
            pessoaAtributo = PessoaAtributo(id=str(uuid.uuid4()), 
                atributoId=disciplina3Atributo.id, 
                pessoaId=current_user.id, 
                valorAtributo=disciplinasUsuario.disciplina_favorita3)
            db.session.add(pessoaAtributo)


        # Persiste todas as mudanças na base
        db.session.commit()

        return jsonify({
                'sucesso': True,
                'mensagem': 'Disciplinas salvas com sucesso!',
            })

    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })


# Recupera as informações do usuário logado
@mod_usuario.route('/usuario', methods=['GET'])
@token_required
def recupera_usuario(current_user):

    try:

        # Verifica se o usuário possui o atributo PONTUACAO_GERAL_ALUNO
        atributo = Atributo.query.filter_by(nome='PONTUACAO_GERAL_ALUNO').first()
        pontuacao = PessoaAtributo.query.filter_by(pessoaId=current_user.id, atributoId=atributo.id).first()
        pontuacaoAluno = '0'
        if pontuacao is not None:
            pontuacaoAluno = str(pontuacao.valorAtributo)

        # Verifica a turma do aluno
        turma = None
        if current_user.vinculo == Vinculo.Aluno.value:
            alunoTurma = AlunoTurma.query.filter_by(alunoId=current_user.id).first()
            turma = Turma.query.filter_by(id=alunoTurma.turmaId).first()

        # Recupera o nome da escola do aluno
        escola = Escola.query.filter_by(id=current_user.escolaId).first()

        # Verifica a disciplina do professor
        disciplina = None
        if current_user.vinculo == Vinculo.Professor.value:
            professorDisciplina = ProfessorDisciplina.query.filter_by(professorId=current_user.id).first()
            disciplina = Disciplina.query.filter_by(id=professorDisciplina.disciplinaId).first()

        # Traz as disciplinas favoritas
        disciplinas_favoritas = []
        result = db.session.query(PessoaAtributo, Atributo).filter(PessoaAtributo.atributoId == Atributo.id,
                                                                    PessoaAtributo.pessoaId == current_user.id,
                                                                    Atributo.nome.ilike("%DISCIPLINA_FAVORITA%")).all()
        for singleresult in result:
            pessoaAtributo, atributo = singleresult
            # Adiciona as disciplinas favoritas no dicionário
            disciplinas_favoritas.append(pessoaAtributo.valorAtributo)


        # Traz as notificações do usuário
        last_seven_days = datetime.today() - timedelta(days=7)
        quantNotificacoes = Notificacao.query.filter(Notificacao.pessoaId == current_user.id, 
                                                     Notificacao.dataHora >= last_seven_days,
                                                     Notificacao.visualizado == False).count()

        usuario = Pessoa.query.filter_by(id=current_user.id).first()
        if usuario is not None:
            data = {
                "id": current_user.id,
                "nome": current_user.nome,
                "matricula": current_user.matricula,
                "escola": escola.nome,
                "escolaId": current_user.escolaId,
                "turmaId": turma.id if turma is not None else '',
                "turma": turma.nome if turma is not None else '',
                "vinculo": current_user.vinculo,
                "pontuacao": pontuacaoAluno,
                "disciplina": disciplina.nome if disciplina is not None else '',
                "disciplinas_favoritas": disciplinas_favoritas,
                "notificacao": quantNotificacoes
            }
            return jsonify({
                'sucesso': True,
                'mensagem': 'Usuário encontrado!',
                'usuario': data
            })

        return jsonify({
            'sucesso': False,
            'mensagem': 'Usuário não encontrado!'
        })

    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })
 
    
"""
Retorna a quantidade de notificações pendentes que o usuário possui.
"""
@mod_usuario.route('/usuario/notificacao', methods=['GET'])
@token_required
def buscar_quantidade_notificacoes_usuario(current_user):
    try:

        # Traz as notificações do usuário
        quantNotificacoes = Notificacao.query.filter_by(pessoaId=current_user.id, visualizado=False).count()

        data = {
            "quantidade": quantNotificacoes
        }

        return jsonify({
            'sucesso': True,
            'mensagem': 'Notificações encontradas!',
            'notificacoes': data
        })
        
    except Exception as e:
        traceback.print_exc()
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e.__str__()
        })    