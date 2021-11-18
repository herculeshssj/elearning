# Define the application directory
import os

# Statement for enabling the development environment
DEBUG = True

BASE_DIR = os.path.abspath(os.path.dirname(__file__))

# Define the database - we are working with
# SQLite for this example
# SQLALCHEMY_DATABASE_URI = 'sqlite:///' + os.path.join(BASE_DIR, 'elearning.sqlite')
SQLALCHEMY_DATABASE_URI = 'postgresql://elearning:eL3*rn!ngE1e4rn$ng@elearning-db:5432/elearning'
DATABASE_CONNECT_OPTIONS = {}
SQLALCHEMY_TRACK_MODIFICATIONS = True

# Enable protection agains *Cross-site Request Forgery (CSRF)*
CSRF_ENABLED = True

# Use a secure, unique and absolutely secret key for
# signing the data. 
CSRF_SESSION_KEY = "5wt5ePYR6gp0Uc3g27G1HtzTSopjVhMHM9BTdqXL"

# Secret key for signing cookies
SECRET_KEY = "GZnSz28Mk5omI8fOlokXH32v2stBk8vsuTq3c6Uk"
