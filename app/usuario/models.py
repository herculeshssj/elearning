from app import db

class DisciplinaUsuarioVO:
    
    # Construtor
    def __init__(self, json_data):
        self.disciplina_favorita1 = json_data['disciplina_favorita1']
        self.disciplina_favorita2 = json_data['disciplina_favorita2']
        self.disciplina_favorita3 = json_data['disciplina_favorita3']