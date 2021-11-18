from app import db

class Escola(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable=False)