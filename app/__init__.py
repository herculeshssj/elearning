from flask import Flask, jsonify, request
from flask_sqlalchemy import SQLAlchemy
from flask_cors import CORS

app = Flask(__name__)

CORS(app)

# Configurations
app.config.from_object('config')

db = SQLAlchemy(app)


# Import a module / component using its blueprint handler variable (mod_auth)
from app.disciplina.controllers import mod_disciplina
from app.escola.controllers import mod_escola
from app.desafio_professor.controllers import mod_desafio_professor
from app.desafio_corrigir.controllers import mod_desafio_corrigir
from app.peso_medida.controllers import mod_peso_medida
from app.usuario.controllers import mod_usuario
from app.desafio.controllers import mod_desafio
from app.conquista.controllers import mod_conquista
from app.notificacao.controllers import mod_notificacao
from app.batalha.controllers import mod_batalha
from app.batalha_aluno.controllers import mod_batalha_aluno

# Register blueprint(s)
app.register_blueprint(mod_disciplina)
app.register_blueprint(mod_escola)
app.register_blueprint(mod_desafio_professor)
app.register_blueprint(mod_desafio_corrigir)
app.register_blueprint(mod_peso_medida)
app.register_blueprint(mod_usuario)
app.register_blueprint(mod_desafio)
app.register_blueprint(mod_conquista)
app.register_blueprint(mod_notificacao)
app.register_blueprint(mod_batalha)
app.register_blueprint(mod_batalha_aluno)

# Monitoring via Prometheus

from flask_prometheus_metrics import register_metrics
from prometheus_client import make_wsgi_app
from werkzeug.middleware.dispatcher import DispatcherMiddleware

# provide app's version and deploy environment/config name to set a gauge metric
register_metrics(app, app_version="v0.1", app_config="staging")

# Plug metrics WSGI app to your main app with dispatcher
dispatcher = DispatcherMiddleware(app.wsgi_app, {"/metrics": make_wsgi_app()})