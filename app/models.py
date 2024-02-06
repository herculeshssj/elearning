from app import db
import enum

"""
Classes que representam as entidades e estão mapeadas com as tabelas
da base de dados.
"""

class Vinculo(enum.Enum):
    Admin = 'ADMIN'
    Professor = 'PROFESSOR'
    Colaborador = 'COLABORADOR'
    Aluno = 'ALUNO'


class StatusDesafio(enum.Enum):
    Cadastrado = 'CADASTRADO'
    Publicado = 'PUBLICADO'
    Concluido = 'CONCLUIDO'
    Expirado = 'EXPIRADO'
    Excluido = 'EXCLUIDO'


class StatusDesafioAluno(enum.Enum):
    NaoAceito = 'NAO_ACEITO'
    Aceito = 'ACEITO'
    Corrigir = 'CORRIGIR'
    Concluido = 'CONCLUIDO'
    Rejeitado = 'REJEITADO'


class StatusBatalha(enum.Enum):
    Cadastrado = 'CADASTRADO'
    Ativo = 'ATIVO'
    Encerrado = 'ENCERRADO'
    Excluido = 'EXCLUIDO'


class StatusBatalhaAluno(enum.Enum):
    Aceito = 'ACEITO'
    Vencida = 'VENCEU'
    Perdida = 'PERDEU'
    Desistiu = 'DESISTIU'


class Acao(enum.Enum):
    Login = 'LOGIN'
    Logout = 'LOGOUT'
    VisualizarDesafio = 'VISUALIZAR_DESAFIO'
    AceitarDesafio = 'ACEITAR_DESAFIO'
    CorrigirDesafio = 'CORRIGIR_DESAFIO'
    ConcluirDesafio = 'CONCLUIR_DESAFIO'
    RejeitarDesafio = 'REJEITAR_DESAFIO'
    CadastrarDesafio = 'CADASTRAR_DESAFIO'
    AlterarDesafio = 'ALTERAR_DESAFIO'
    ExcluirDesafio = 'EXCLUIR_DESAFIO'
    PublicarDesafio = 'PUBLICAR_DESAFIO'
    ExpirarDesafio = 'EXPIRAR_DESAFIO'
    VisualizarNotificacao = 'VISUALIZAR_NOTIFICACAO'
    VisualizarConquistas = 'VISUALIZAR_CONQUISTAS'
    ConquistaAdicionar = 'CONQUISTA_ADICIONAR'
    ConquistaAlterar = 'CONQUISTA_ALTERAR'
    ConquistaRemover = 'CONQUISTA_REMOVER'
    VisualizarCarrinho = 'VISUALIZAR_CARRINHO'
    EfetuarCompra = 'EFETUAR_COMPRA'
    LimparCarrinho = 'LIMPAR_CARRINHO'
    VisualizarHistorico = 'VISUALIZAR_HISTORICO'
    VisualizarBatalha = 'VISUALIZAR_BATALHA'
    AceitarBatalha = 'ACEITAR_BATALHA'
    DesistiuBatalha = 'DESISTIR_BATALHA'
    VenceuBatalha = 'VENCEU_BATALHA'
    PerdeuBatalha = 'PERDEU_BATALHA'
    CadastrarBatalha = 'CADASTRAR_BATALHA'
    AlterarBatalha = 'ALTERAR_BATALHA'
    ExcluirBatalha = 'EXCLUIR_BATALHA'
    AdicionarDesafioBatalha = 'ADICIONAR_DESAFIO_BATALHA'
    RemoverDesafioBatalha = 'REMOVER_DESAFIO_BATALHA'
    AtivarBatalha = 'ATIVAR_BATALHA'
    EncerrarBatalha = 'ENCERRAR_BATALHA'
    FaseDesafio = 'FASE_DESAFIO'



class Escola(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)


class Atividade(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    escolaId = db.Column('id_escola', db.String(36), db.ForeignKey('escola.id'), nullable=False)
    pessoaId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    dataHora = db.Column('data_hora', db.DateTime, nullable=False)
    desafioId = db.Column('id_desafio', db.String(36), db.ForeignKey('desafio.id'), nullable=True)
    acao = db.Column(db.String(20), nullable=False)
    observacao = db.Column('observacao', db.String(5000), nullable=True)
    conquistaId = db.Column('id_conquista', db.String(36), db.ForeignKey('conquista.id'), nullable=True)
    batalhaId = db.Column('id_batalha', db.String(36), db.ForeignKey('batalha.id'), nullable=True)


class Disciplina(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)
    descricao = db.Column(db.String(1000), nullable=True)
    imagem = db.Column(db.String(1000), nullable=True)
    escolaId = db.Column('id_escola', db.String(36), db.ForeignKey('escola.id'), nullable=False)


class Pessoa(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)
    matricula = db.Column(db.String(50), nullable=True)
    escolaId = db.Column('id_escola', db.String(36), db.ForeignKey('escola.id'), nullable=False)
    senha = db.Column(db.String(96), nullable=False)
    vinculo = db.Column(db.String(12), nullable=False)
    ativo = db.Column(db.Boolean)


class Turma(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)
    codigo = db.Column(db.String(100), nullable=False)
    escolaId = db.Column('id_escola', db.String(36), db.ForeignKey('escola.id'), nullable=False)


class Desafio(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    professorId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    statusDesafio = db.Column('status_desafio', db.String(10), nullable=False)
    disciplinaId = db.Column('id_disciplina', db.String(36), db.ForeignKey('disciplina.id'), nullable=False)
    titulo = db.Column(db.String(100), nullable=False)
    descricao = db.Column(db.String(300), nullable=False)
    turmaId = db.Column('id_turma', db.String(36), db.ForeignKey('turma.id'), nullable=True)
    dataExpiracao = db.Column('data_expiracao', db.DateTime, nullable=True)
    url = db.Column(db.String(3000), nullable=True)
    nivelDificuldade = db.Column('nivel_dificuldade', db.Integer, nullable=False)


class AlunoTurma(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    alunoId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    turmaId = db.Column('id_turma', db.String(36), db.ForeignKey('turma.id'), nullable=False)


class Atributo(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)


class DesafioAtributo(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    atributoId = db.Column('id_atributo', db.String(36), db.ForeignKey('atributo.id'), nullable=False)
    desafioId = db.Column('id_desafio', db.String(36), db.ForeignKey('desafio.id'), nullable=False)
    valorAtributo = db.Column('valor_atributo', db.String(100), nullable=False)


class PessoaAtributo(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    atributoId = db.Column('id_atributo', db.String(36), db.ForeignKey('atributo.id'), nullable=False)
    pessoaId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    valorAtributo = db.Column('valor_atributo', db.String(100), nullable=False)


class PessoaDesafio(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    pessoaId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    desafioId = db.Column('id_desafio', db.String(36), db.ForeignKey('desafio.id'), nullable=False)
    statusDesafioAluno = db.Column('status_desafio', db.String(10), nullable=False)
    url = db.Column(db.String(3000), nullable=True)


class Conquista(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    atributoId = db.Column('id_atributo', db.String(36), db.ForeignKey('atributo.id'), nullable=False)
    descricao = db.Column(db.String(100), nullable=False)
    detalhes = db.Column(db.String(1000), nullable=True)
    recorrente = db.Column(db.Boolean)
    valor = db.Column(db.String(20), nullable=False)
    ativo = db.Column(db.Boolean)


class Carrinho(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    conquistaId = db.Column('id_conquista', db.String(36), db.ForeignKey('conquista.id'), nullable=False)
    quantidade = db.Column(db.Integer, nullable=False)
    pessoaId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)


class HistoricoCompra(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    conquistaId = db.Column('id_conquista', db.String(36), db.ForeignKey('conquista.id'), nullable=False)
    quantidade = db.Column(db.Integer, nullable=False)
    valor = db.Column(db.String(20), nullable=False)
    dataCompra = db.Column('data_compra', db.DateTime, nullable=False)
    pessoaId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)


class ProfessorTurma(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    professorId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    turmaId = db.Column('id_turma', db.String(36), db.ForeignKey('turma.id'), nullable=False)


class ProfessorDisciplina(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    professorId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    disciplinaId = db.Column('id_disciplina', db.String(36), db.ForeignKey('disciplina.id'), nullable=False)


class Notificacao(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    pessoaId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    mensagem = db.Column(db.String(10000), nullable=False)
    dataHora = db.Column('data_hora', db.DateTime, nullable=False)
    visualizado = db.Column(db.Boolean)


class Batalha(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    descricao = db.Column(db.String(100), nullable=False)
    statusBatalha = db.Column('status_batalha', db.String(15), nullable=False)
    professorId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    disciplinaId = db.Column('id_disciplina', db.String(36), db.ForeignKey('disciplina.id'), nullable=False)
    turmaId = db.Column('id_turma', db.String(36), db.ForeignKey('turma.id'), nullable=True)


class BatalhaDesafio(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    batalhaId = db.Column('id_batalha', db.String(36), db.ForeignKey('batalha.id'), nullable=False)
    desafioId = db.Column('id_desafio', db.String(36), db.ForeignKey('desafio.id'), nullable=False)


class BatalhaConquista(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    batalhaId = db.Column('id_batalha', db.String(36), db.ForeignKey('batalha.id'), nullable=False)
    conquistaId = db.Column('id_conquista', db.String(36), db.ForeignKey('conquista.id'), nullable=False)


class BatalhaAluno(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    batalhaId = db.Column('id_batalha', db.String(36), db.ForeignKey('batalha.id'), nullable=False)
    pessoaId = db.Column('id_pessoa', db.String(36), db.ForeignKey('pessoa.id'), nullable=False)
    statusBatalha = db.Column('status_batalha', db.String(15), nullable=False)