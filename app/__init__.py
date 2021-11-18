from flask import Flask, jsonify, request
from flask_sqlalchemy import SQLAlchemy


app = Flask(__name__)

# Configurations
app.config.from_object('config')

db = SQLAlchemy(app)


# Import a module / component using its blueprint handler variable (mod_auth)
from app.disciplina.controllers import mod_disciplina
from app.escola.controllers import mod_escola

# Register blueprint(s)
app.register_blueprint(mod_disciplina)
app.register_blueprint(mod_escola)
