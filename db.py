from app import db
from app.models import *
from app.disciplina.models import Disciplina
from app.escola.models import Escola
from werkzeug.security import generate_password_hash
import uuid

"""
D E P R E C I A D O ! ! ! 
NÃO RODAR, UTILIZAR O SCRIPT SQL!!!
"""
def inicializa_db():
    # Exclui a base de dados
    db.drop_all()

    # Cria a base de dados
    db.create_all()

    # Gera o ID da escola
    # idEscola = str(uuid.uuid4())
    # idEscola congelado para poder facilitar nos testes com a API
    idEscola = '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7'

    # Gera o hash da senha do usuário admin. Senha: 123456
    hashed_password = generate_password_hash('123456', method='sha256')

    # Instancia a escola
    escola = Escola(id = idEscola, nome='Escola padrao')

    # Instancia o usuário administrador
    admin = Pessoa(id = str(uuid.uuid4()), nome='Administrador', matricula='123456', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Admin.value, ativo = True)

    db.session.add(escola) # Persiste a escola
    db.session.add(admin) # Persiste o usuário administrador

    # Cria mais uma escola de exemplo
    escolaExemplo = Escola(id = str(uuid.uuid4()), nome='Escola exemplo')
    db.session.add(escolaExemplo)

    # Salva as alterações na base
    db.session.commit()

    # Instancia duas disciplinas
    portugues = Disciplina(id = str(uuid.uuid4()), nome='Português', escolaId = idEscola)
    matematica = Disciplina(id = str(uuid.uuid4()), nome='Matemática', escolaId = idEscola)

    # Persiste as disciplinas
    db.session.add(portugues)
    db.session.add(matematica)    

    # Instancia duas turmas
    turmaA = Turma(id = str(uuid.uuid4()), nome = '8a ano - Turma A', codigo = 'TURMA_8A', escolaId = idEscola)
    turmaB = Turma(id = str(uuid.uuid4()), nome = '8a ano - Turma B', codigo = 'TURMA_8B', escolaId = idEscola)

    # Persiste as turmas
    db.session.add(turmaA)
    db.session.add(turmaB)

    # Instancia dois professores
    professorA = Pessoa(id = str(uuid.uuid4()), nome='Arnaldo - Português', matricula='13579', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Professor.value, ativo = True)
    professorB = Pessoa(id = str(uuid.uuid4()), nome='Bernardo - Matemática', matricula='02468', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Professor.value, ativo = True)

    # Persiste os professores
    db.session.add(professorA)
    db.session.add(professorB)

    # Instancia três alunos
    aluno1 = Pessoa(id = str(uuid.uuid4()), nome='Huguinho', matricula='11111', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Aluno.value, ativo = True)
    aluno2 = Pessoa(id = str(uuid.uuid4()), nome='Zezinho', matricula='22222', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Aluno.value, ativo = True)
    aluno3 = Pessoa(id = str(uuid.uuid4()), nome='Luizinho', matricula='33333', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Aluno.value, ativo = True)

    # Persiste os alunos
    db.session.add(aluno1)
    db.session.add(aluno2)
    db.session.add(aluno3)

    db.session.commit()
    print('Banco de dados inicializado!')


if __name__ == '__main__':
    inicializa_db()