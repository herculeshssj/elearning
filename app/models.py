from app import db
import enum


class Vinculo(enum.Enum):
    Admin = 1
    Professor = 2
    Colaborador = 3
    Aluno = 4


class StatusTarefa(enum.Enum):
    Cadastrado = 0
    Publicado = 1
    Concluido = 2


class Escola(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)


class Pessoa(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)
    matricula = db.Column(db.String(50), nullable=True)
    escolaId = db.Column(db.String(36), db.ForeignKey('escola.id'), nullable=False)
    senha = db.Column(db.String(100), nullable=False)
    vinculo = db.Column(db.Integer, nullable=False)
    ativo = db.Column(db.Boolean)


class Turma(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)
    codigo = db.Column(db.String(20), nullable=False)
    escolaId = db.Column(db.String(36), db.ForeignKey('escola.id'), nullable=False)


class Tarefa(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    professorId = db.Column(db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    status = db.Column(db.Integer, nullable=False)
    disciplinaId = db.Column(db.String(36), db.ForeignKey('disciplina.id'), nullable=False)
    titulo = db.Column(db.String(50), nullable=False)
    descricao = db.Column(db.String(100), nullable=False)
    turmaId = db.Column(db.String(36), db.ForeignKey('turma.id'), nullable=True)
