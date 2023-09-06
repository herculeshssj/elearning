from flask import jsonify, request, Blueprint
from app import db
from app.controllers import token_required
from app.models import Disciplina, ProfessorDisciplina
import uuid

# Define the blueprint: 'disciplina', set its url prefix: app.url/auth
mod_disciplina = Blueprint('disciplina', __name__, url_prefix='/elearning')

"""
Métodos REST para gerenciamento das disciplinas

Recursos
- GET - /disciplina -> lista todas as disciplinas disponíveis na escola do usuário
- GET - /disciplina/<idDisciplina> -> visualiza a disciplina informada
- POST - /disciplina -> salva os dados da disciplina
- PUT - /disciplina/<idDisciplina> -> altera os dados da disciplina
- DELETE - /disciplina/<idDisciplina> -> exclui a disciplina informada
"""


# Retorna todas as disciplinas da escola - método GET
@mod_disciplina.route('/disciplina', methods=['GET'])
@token_required
def disciplina_listar(current_user):
    disciplinas = Disciplina.query.filter_by(escolaId=current_user.escolaId).all()
    resultado = []
    for disciplina in disciplinas:

        # Verifica se a disciplina contém professor
        """
        O código abaixo ficará comentado até chegar a fase de entrada em produção do sistema.
        """
        """
        professorDisciplina = ProfessorDisciplina.query.filter_by(disciplinaId=disciplina.id).first()
        if professorDisciplina is None:
            continue
        """

        resultado.append(
            {
                "id": disciplina.id,
                "nome": disciplina.nome,
                "descricao": disciplina.descricao,
                "imagem": disciplina.imagem
            }
        )

    return jsonify({'disciplinas': resultado})


# Retorna uma disciplina - método GET
@mod_disciplina.route('/disciplina/<idDisciplina>', methods=['GET'])
@token_required
def disciplina_visualizar(current_user, idDisciplina):
    disciplina = Disciplina.query.filter_by(id=idDisciplina, escolaId=current_user.escolaId).first()
    if disciplina is not None:
        data = []
        data.append(
            {
                "id": disciplina.id,
                "nome": disciplina.nome,
                "descricao": disciplina.descricao,
                "imagem": disciplina.imagem
            }
        )
        return jsonify({'disciplina': data})
    else:
        return jsonify({'mensagem': 'Disciplina não encontrada!'})


# Salva uma disciplina - método POST
@mod_disciplina.route('/disciplina', methods=['POST'])
@token_required
def disciplina_salvar(current_user):
    data = request.get_json()
    disciplina = Disciplina(id=str(uuid.uuid4()), nome=data['nome'], descricao=data['descricao'], imagem=data['imagem'], escolaId=current_user.escolaId)
    db.session.add(disciplina)
    db.session.commit()
    return jsonify({'mensagem': 'Disciplina cadastrada!'})


# Altera uma disciplina - método PUT
@mod_disciplina.route('/disciplina/<idDisciplina>', methods=['PUT'])
@token_required
def disciplina_alterar(current_user, idDisciplina):
    data = request.get_json()
    disciplina = Disciplina.query.filter_by(id=idDisciplina, escolaId=current_user.escolaId).first()
    if disciplina is not None:
        disciplina.nome = data['nome']
        disciplina.descricao = data['descricao']
        disciplina.imagem = data['imagem']
        db.session.merge(disciplina)
        db.session.commit()
        return jsonify({'mensagem': 'Disciplina alterada!'})
    else:
        return jsonify({'mensagem': 'Disciplina não encontrada!'})


# Exclui uma disciplina - método DELETE
@mod_disciplina.route('/disciplina/<idDisciplina>', methods=['DELETE'])
@token_required
def disciplina_excluir(current_user, idDisciplina):
    disciplina = Disciplina.query.filter_by(id=idDisciplina, escolaId=current_user.escolaId).first()
    if disciplina is not None:
        db.session.delete(disciplina)
        db.session.commit()
        return jsonify({'mensagem': 'Disciplina excluída!'})
    else:
        return jsonify({'mensagem': 'Disciplina não encontrada!'})


# Retorna as disciplinas de acordo com parâmetros - método GET
def disciplina_buscar():
    pass
