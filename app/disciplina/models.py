from app import db


class Disciplina(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)
    escolaId = db.Column('id_escola', db.String(36), db.ForeignKey('escola.id'), nullable=False)
