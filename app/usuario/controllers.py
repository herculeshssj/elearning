from flask import jsonify, request, Blueprint
from app import db
from app.controllers import *
from app.models import *


# Define the blueprint: 'usuario', set its url prefix: app.url/auth
mod_usuario = Blueprint('usuario', __name__, url_prefix='/elearning')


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
                                                                    Atributo.nome.ilike("%DISCIPLINA_FAVORITA%")).all()
        for singleresult in result:
            pessoaAtributo, atributo = singleresult
            # Adiciona as disciplinas favoritas no dicionário
            disciplinas_favoritas.append(pessoaAtributo.valorAtributo)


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
                "disciplinas_favoritas": disciplinas_favoritas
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
        return jsonify({
            'sucesso': False,
            'mensagem': 'Erro: ' + e
        })