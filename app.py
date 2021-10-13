from flask import Flask, jsonify, make_response, request
from werkzeug.security import generate_password_hash,check_password_hash
from flask_sqlalchemy import SQLAlchemy
from functools import wraps
import uuid
import jwt
import datetime
import enum


app = Flask(__name__)
 
app.config['SECRET_KEY']='004f2af45d3a4e161a7dd2d17fdae47f'
app.config['SQLALCHEMY_DATABASE_URI']='sqlite:///elearning.sqlite'
app.config['SQLALCHEMY_TRACK_MODIFICATIONS'] = True
 
db = SQLAlchemy(app)

class Vinculo(enum.Enum):
    Admin = 1
    Professor = 2
    Colaborador = 3
    Aluno = 4


class Escola(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable = False)



class Disciplina(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable = False)


class Pessoa(db.Model):
    id = db.Column(db.String(36), primary_key=True)
    nome = db.Column(db.String(100), nullable = False)
    matricula = db.Column(db.String(50), nullable = True)
    escolaId = db.Column(db.String(36), db.ForeignKey('escola.id'), nullable = False)
    senha = db.Column(db.String(100), nullable = False)
    vinculo = db.Column(db.Integer, nullable = False)
    ativo = db.Column(db.Boolean)


class Users(db.Model):
   id = db.Column(db.Integer, primary_key=True)
   public_id = db.Column(db.Integer)
   name = db.Column(db.String(50))
   password = db.Column(db.String(50))
   admin = db.Column(db.Boolean)


class Books(db.Model):
   id = db.Column(db.Integer, primary_key=True)
   user_id = db.Column(db.Integer, db.ForeignKey('users.id'), nullable=False)
   name = db.Column(db.String(50), unique=True, nullable=False)
   Author = db.Column(db.String(50), unique=True, nullable=False)
   Publisher = db.Column(db.String(50), nullable=False)
   book_prize = db.Column(db.Integer)


def inicializa_db():
    # Gera o ID da escola
    idEscola = str(uuid.uuid4())

    # Gera o hash da senha do usuário admin. Senha: 123456
    hashed_password = generate_password_hash('123456', method='sha256')

    # Instancia a escola
    escola = Escola(id = idEscola, nome='Escola padrao')

    # Instancia o usuário administrador
    admin = Pessoa(id = str(uuid.uuid4()), nome='Administrador', matricula='123456789', escolaId = idEscola, senha = hashed_password, vinculo = Vinculo.Admin.value, ativo = True)

    db.session.add(escola) # Persiste a escola
    db.session.add(admin) # Persiste o usuário administrador
    db.session.commit()
    print('Banco de dados inicializado!')


def token_required(f):
   @wraps(f)
   def decorator(*args, **kwargs):
       token = None
       if 'x-access-tokens' in request.headers:
           token = request.headers['x-access-tokens']
 
       if not token:
           return jsonify({'message': 'Um token válida está ausente!'})
       try:
           data = jwt.decode(token, app.config['SECRET_KEY'], algorithms=["HS512"])
           current_user = Pessoa.query.filter_by(id=data['usuarioId']).first()
       except:
           return jsonify({'message': 'Token é inválido!'})
 
       return f(current_user, *args, **kwargs)
   return decorator



"""
Retorna a lista de escolas cadastradas
"""
@app.route('/elearning/escolas', methods=['GET'])
def buscar_todas_escolas():
    escolas = Escola.query.all()
    resultado = []
    for escola in escolas:
        dados = {}
        dados['id'] = escola.id
        dados['nome'] = escola.nome
        resultado.append(dados)

    return jsonify({'escolas': resultado})



"""
Efetua a autenticação do usuário
"""
@app.route('/elearning/autentica', methods=['POST']) 
def autenticar_usuario():
    auth = request.get_json()
    if not auth or not auth['matricula'] or not auth['senha'] or not auth['escola']:
       return make_response('Matrícula, escola e/ou senha vazios!', 401, {'Autenticacao': 'Autenticação requerida!"'})

    usuario = Pessoa.query.filter_by(matricula=auth['matricula'], escolaId = auth['escola'], ativo=True).first()
    if usuario is not None and check_password_hash(usuario.senha, auth['senha']):
        token = jwt.encode({'usuarioId' : usuario.id, 'exp' : datetime.datetime.utcnow() + datetime.timedelta(minutes=60)}, app.config['SECRET_KEY'], "HS512")
        return jsonify({'token': token})
    
    return make_response('Matrícula e/ou senha incorretos!', 401, {'Autenticacao': 'Autenticação requerida!'})
        


"""
Recupera as informações do usuário logado
"""
@app.route('/elearning/usuario', methods=['GET'])
@token_required
def recupera_usuario(current_user): 
    usuario = Pessoa.query.filter_by(id = current_user.id).first()
    if usuario is not None:
        data = []
        data.append(
            {
                "id": current_user.id,
                "nome": current_user.nome,
                "matricula": current_user.matricula,
                "escola": current_user.escolaId,
                "vinculo": current_user.vinculo
            }
        )
        return jsonify({'usuario': data})
    
    return jsonify({'message': 'Usuário não encontrado!'})




"""
Autenticação nos alunos, professores e colaboradores no sistema
"""
@app.route('/elearning/login', methods=['POST']) 
def login_user():
   auth = request.get_json() 
   if not auth or not auth['username'] or not auth['password']: 
       return make_response('Username and/or password empty', 401, {'Authentication': 'login required"'})   
 
   user = Users.query.filter_by(name=auth['username']).first()  
   if user is not None and check_password_hash(user.password, auth['password']):
       token = jwt.encode({'public_id' : user.public_id, 'exp' : datetime.datetime.utcnow() + datetime.timedelta(minutes=60)}, app.config['SECRET_KEY'], "HS512")
 
       return jsonify({'token' : token})
 
   return make_response('Username and/or password incorrect',  401, {'Authentication': '"login required"'})







"""
Rotina de teste - Listagem de usuários cadastrados
"""
@app.route('/elearning/users', methods=['GET'])
@token_required
def get_all_users(current_user): 
 
   users = Users.query.all()
   result = []  
   for user in users:  
       user_data = {}  
       user_data['public_id'] = user.public_id 
       user_data['name'] = user.name
       user_data['password'] = user.password
       user_data['admin'] = user.admin     
       result.append(user_data)  

   return jsonify({'users': result})


"""
@app.route('/elearning/register', methods=['POST'])
def signup_user(): 
   data = request.get_json() 
   hashed_password = generate_password_hash(data['password'], method='sha256')
 
   new_user = Users(public_id=str(uuid.uuid4()), name=data['name'], password=hashed_password, admin=False)
   db.session.add(new_user) 
   db.session.commit()   
   return jsonify({'message': 'registered successfully'})








@app.route('/book', methods=['POST'])
@token_required
def create_book(current_user):
 
   data = request.get_json()
 
   new_books = Books(name=data['name'], Author=data['Author'], Publisher=data['Publisher'], book_prize=data['book_prize'], user_id=current_user.id) 
   db.session.add(new_books)  
   db.session.commit() 
   return jsonify({'message' : 'new books created'})


@app.route('/books', methods=['GET'])
@token_required
def get_books(current_user):
 
   books = Books.query.filter_by(user_id=current_user.id).all()
   output = []
   for book in books:
       book_data = {}
       book_data['id'] = book.id
       book_data['name'] = book.name
       book_data['Author'] = book.Author
       book_data['Publisher'] = book.Publisher
       book_data['book_prize'] = book.book_prize
       output.append(book_data)
 
   return jsonify({'list_of_books' : output})


@app.route('/books/<book_id>', methods=['DELETE'])
@token_required
def delete_book(current_user, book_id): 
 
   book = Books.query.filter_by(id=book_id, user_id=current_user.id).first()  
   if not book:  
       return jsonify({'message': 'book does not exist'})  
 
   db.session.delete(book) 
   db.session.commit()  
   return jsonify({'message': 'Book deleted'})
 
"""

"""
Métodos REST para gerenciamento das disciplinas
"""
# Retorna todas as disciplinas da escola - método GET
def disciplina_listar():
    pass

# Retorna uma disciplina - método GET
def disciplina_visualizar():
    pass

# Salva uma disciplina - método POST
def disciplina_salvar():
    pass

# Altera uma disciplina - método PUT
def disciplina_alterar():
    pass

# Exclui uma disciplina - método DELETE
def disciplina_excluir():
    pass

# Retorna as disciplinas de acordo com parâmetros - método GET
def disciplina_buscar():
    pass



"""
Inicia a aplicação
"""
if  __name__ == '__main__': 
    app.run(debug=True, host='0.0.0.0')