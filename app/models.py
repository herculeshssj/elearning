from app import db
import enum


class Vinculo(enum.Enum):
    Admin = 1
    Professor = 2
    Colaborador = 3
    Aluno = 4


class StatusDesafio(enum.Enum):
    Cadastrado = 0
    Publicado = 1
    Concluido = 2
    Aceito = 3
    Corrigir = 4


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


class Desafio(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    professorId = db.Column(db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    statusDesafio = db.Column(db.Integer, nullable=False)
    disciplinaId = db.Column(db.String(36), db.ForeignKey('disciplina.id'), nullable=False)
    titulo = db.Column(db.String(50), nullable=False)
    descricao = db.Column(db.String(100), nullable=False)
    turmaId = db.Column(db.String(36), db.ForeignKey('turma.id'), nullable=True)


class AlunoTurma(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    alunoId = db.Column(db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    turmaId = db.Column(db.String(36), db.ForeignKey('turma.id'), nullable=False)


class Atributo(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(50), nullable=False)


class DesafioAtributo(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    atributoId = db.Column(db.String(36), db.ForeignKey('atributo.id'), nullable=False)
    desafioId = db.Column(db.String(36), db.ForeignKey('desafio.id'), nullable=False)
    valorAtributo = db.Column(db.String(100), nullable=False)


class PessoaAtributo(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    atributoId = db.Column(db.String(36), db.ForeignKey('atributo.id'), nullable=False)
    pessoaId = db.Column(db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    valorAtributo = db.Column(db.String(100), nullable=False)


class PessoaDesafio(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    pessoaId = db.Column(db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    desafioId = db.Column(db.String(36), db.ForeignKey('desafio.id'), nullable=False)
    statusDesafio = db.Column(db.Integer, nullable=False)


class Conquista(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    atributoId = db.Column(db.String(36), db.ForeignKey('atributo.id'), nullable=False)
    valor = db.Column(db.String(100), nullable=False)
    ativo = db.Column(db.Boolean)


class Carrinho(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    conquistaId = db.Column(db.String(36), db.ForeignKey('conquista.id'), nullable=False)
    quantidade = db.Column(db.Integer, nullable=False)
    pessoaId = db.Column(db.String(36), db.ForeignKey('pessoa.id'), nullable=False)


class HistoricoCompra(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    conquistaId = db.Column(db.String(36), db.ForeignKey('conquista.id'), nullable=False)
    quantidade = db.Column(db.Integer, nullable=False)
    valor = db.Column(db.String(100), nullable=False)
    dataCompra = db.Column(db.DateTime, nullable=False)
    pessoaId = db.Column(db.String(36), db.ForeignKey('pessoa.id'), nullable=False)