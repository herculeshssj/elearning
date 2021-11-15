/* Criação do usuário e da base */

-- Criação do usuário
create user if not exists 'elearning'@'%' identified by 'elearning';

-- Criação da base
create database if not exists elearning character set = 'utf8mb4' collate 'utf8mb4_general_ci';

-- Concessão de acesso do usuário à base
grant all privileges on eleaningn.* to 'elearning'@'%';

-- Recarrega os privilégios
flush privileges;


/* Criação das tabelas */
