from app import app, dispatcher
from werkzeug.serving import run_simple

"""
Inicia a aplicação
"""
if __name__ == '__main__':
    run_simple(hostname="0.0.0.0", port=5000, application=dispatcher)
    # app.run(debug=True, host='0.0.0.0')
