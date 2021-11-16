/* Criação do usuário e da base */

-- Criação do usuário
create user if not exists 'elearning'@'%' identified WITH mysql_native_password by 'eL3*rn!ngE1e4rn$ng';

-- Criação da base
create database if not exists elearning character set = 'utf8mb4' collate 'utf8mb4_general_ci';

-- Concessão de acesso do usuário à base
grant all privileges on elearning.* to 'elearning'@'%';

-- Recarrega os privilégios
flush privileges;


/* Criação das tabelas */

-- Escola
create table escola (
	id bigint auto_increment,
	nome varchar(100) not null,
	primary key(id)
);

-- Disciplina
create table disciplina (
	id bigint auto_increment,
	nome varchar(100) not null,
	id_escola bigint not null,
	primary key(id),
	constraint fk_disciplina_escola foreign key (id_escola) references escola(id)
);

-- Turma
create table turma (
	id bigint auto_increment,
	nome varchar(100) not null,
	codigo varchar(100) not null,
	id_escola bigint not null,
	primary key(id),
	constraint fk_turma_escola foreign key (id_escola) references escola(id)
);

-- Pessoa
create table pessoa (
	id bigint auto_increment,
	nome varchar(100) not null,
	matricula varchar(50) not null,
	id_escola bigint not null,
	senha varchar(64) not null,
	vinculo integer,
	ativo boolean,
	primary key(id),
	constraint fk_pessoa_escola foreign key (id_escola) references escola(id)
);

-- AlunoTurma
create table aluno_turma (
	id bigint auto_increment,
	id_pessoa bigint not null, 
	id_turma bigint not null,
	primary key (id),
	constraint fk_aluno_turma_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_aluno_turma_turma foreign key(id_turma) references turma(id)
);

-- Atributo
create table atributo (
	id bigint auto_increment,
	nome varchar(100) not null,
	primary key(id)
);

-- PessoaAtributo
create table pessoa_atributo (
	id bigint auto_increment,
	id_atributo bigint not null,
	id_pessoa bigint not null,
	valorAtributo varchar(100) not null,
	primary key(id),
	constraint fk_pessoa_atributo_atributo foreign key(id_atributo) references atributo(id),
	constraint fk_pessoa_atributo_pessoa foreign key(id_pessoa) references pessoa(id)
);

-- Desafio
create table desafio (
	id bigint auto_increment,
	id_pessoa bigint not null,
	status_desafio integer,
	id_disciplina bigint not null,
	descricao varchar(300) not null,
	id_turma bigint null,
	titulo varchar(100) not null,
	primary key(id),
	constraint fk_desafio_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_desafio_disciplina foreign key(id_disciplina) references disciplina(id),
	constraint fk_desafio_turma foreign key(id_turma) references turma(id)
);

-- DesafioAtributo
create table desafio_atributo (
	id bigint auto_increment,
	id_atributo bigint not null,
	id_desafio bigint not null,
	valor_atributo varchar(100) not null,
	primary key(id),
	constraint fk_desafio_atributo_atributo foreign key(id_atributo) references atributo(id),
	constraint fk_desafio_atributo_desafio foreign key(id_desafio) references desafio(id)
);

-- PessoaDesafio
create table pessoa_desafio (
	id bigint auto_increment,
	id_pessoa bigint not null,
	id_desafio bigint not null,
	status_desafio integer,
	primary key(id),
	constraint fk_pessoa_desafio_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_pessoa_desafio_desafio foreign key(id_desafio) references desafio(id)
);

-- Conquista
create table conquista (
	id bigint auto_increment,
	id_atributo bigint not null,
	valor varchar(20) not null,
	ativo boolean,
	primary key (id),
	constraint fk_conquista_atributo foreign key(id_atributo) references atributo(id)
);

-- Carrinho
create table carrinho (
	id bigint auto_increment,
	id_conquista bigint not null,
	quantidade integer,
	id_pessoa bigint not null,
	primary key(id),
	constraint fk_carrinho_conquista foreign key(id_conquista) references conquista(id),
	constraint fk_carrinho_pessoa foreign key(id_pessoa) references pessoa(id)
);

-- HistoricoCompra
create table historico_compra (
	id bigint auto_increment,
	id_conquista bigint not null,
	quantidade integer,
	valor varchar(20) not null,
	data_compra timestamp default now(),
	id_pessoa bigint,
	primary key(id),
	constraint fk_historico_compra_conquista foreign key(id_conquista) references conquista(id),
	constraint fk_historico_compra_pessoa foreign key(id_pessoa) references pessoa(id)
);

-- Vinculo
create table vinculo (
	id int not null unique,
	descricao varchar(15) not null
);

insert into vinculo (id, descricao) values (1, 'Admin');
insert into vinculo (id, descricao) values (2, 'Professor');
insert into vinculo (id, descricao) values (3, 'Colaborador');
insert into vinculo (id, descricao) values (4, 'Aluno');

create table status_desafio (
	id int not null unique,
	descricao varchar(15) not null
);

insert into status_desafio (id, descricao) values (0, 'Cadastrado');
insert into status_desafio (id, descricao) values (1, 'Publicado');
insert into status_desafio (id, descricao) values (2, 'Concluído');
insert into status_desafio (id, descricao) values (3, 'Aceito');
insert into status_desafio (id, descricao) values (4, 'Corrigir');