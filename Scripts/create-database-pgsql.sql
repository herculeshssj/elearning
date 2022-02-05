/* Criação do usuário e da base */

-- Criação do usuário
create user elearning with encrypted password 'eL3*rn!ngE1e4rn$ng';

-- Criação da base
create database elearning with owner elearning encoding 'UTF-8';

-- Função para gerar do UUID
CREATE or replace FUNCTION generate_uuid () RETURNS varchar AS
$$
DECLARE
	output VARCHAR;
begin
	
	select uuid_in(md5(random()::text || clock_timestamp()::text)::cstring) into output;
	
	RETURN output;   
END
$$ LANGUAGE plpgsql;

select generate_uuid();


/* Criação das tabelas */

-- Escola
create table escola (
	id varchar(36) default generate_uuid(),
	nome varchar(100) not null,
	primary key(id)
);

-- Disciplina
create table disciplina (
	id varchar(36) default generate_uuid(),
	nome varchar(100) not null,
	id_escola varchar(36) not null,
	primary key(id),
	constraint fk_disciplina_escola foreign key (id_escola) references escola(id)
);

-- Turma
create table turma (
	id varchar(36) default generate_uuid(),
	nome varchar(100) not null,
	codigo varchar(100) not null,
	id_escola varchar(36) not null,
	primary key(id),
	constraint fk_turma_escola foreign key (id_escola) references escola(id)
);

-- Pessoa
create table pessoa (
	id varchar(36) default generate_uuid(),
	nome varchar(100) not null,
	matricula varchar(50) not null,
	id_escola varchar(36) not null,
	senha varchar(96) not null,
	vinculo integer,
	ativo boolean,
	primary key(id),
	constraint fk_pessoa_escola foreign key (id_escola) references escola(id)
);

-- AlunoTurma
create table aluno_turma (
	id varchar(36) default generate_uuid(),
	id_pessoa varchar(36) not null, 
	id_turma varchar(36) not null,
	primary key (id),
	constraint fk_aluno_turma_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_aluno_turma_turma foreign key(id_turma) references turma(id)
);

-- Atributo
create table atributo (
	id varchar(36) default generate_uuid(),
	nome varchar(100) not null,
	primary key(id)
);

-- PessoaAtributo
create table pessoa_atributo (
	id varchar(36) default generate_uuid(),
	id_atributo varchar(36) not null,
	id_pessoa varchar(36) not null,
	valor_atributo varchar(100) not null,
	primary key(id),
	constraint fk_pessoa_atributo_atributo foreign key(id_atributo) references atributo(id),
	constraint fk_pessoa_atributo_pessoa foreign key(id_pessoa) references pessoa(id)
);

-- Desafio
create table desafio (
	id varchar(36) default generate_uuid(),
	id_pessoa varchar(36) not null,
	status_desafio integer,
	id_disciplina varchar(36) not null,
	descricao varchar(300) not null,
	id_turma varchar(36) null,
	titulo varchar(100) not null,
	data_expiracao timestamp null,
	url varchar(3000) null,
	nivel_dificuldade integer not null default 3,
	primary key(id),
	constraint fk_desafio_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_desafio_disciplina foreign key(id_disciplina) references disciplina(id),
	constraint fk_desafio_turma foreign key(id_turma) references turma(id)
);

-- DesafioAtributo
create table desafio_atributo (
	id varchar(36) default generate_uuid(),
	id_atributo varchar(36) not null,
	id_desafio varchar(36) not null,
	valor_atributo varchar(100) not null,
	primary key(id),
	constraint fk_desafio_atributo_atributo foreign key(id_atributo) references atributo(id),
	constraint fk_desafio_atributo_desafio foreign key(id_desafio) references desafio(id)
);

-- PessoaDesafio
create table pessoa_desafio (
	id varchar(36) default generate_uuid(),
	id_pessoa varchar(36) not null,
	id_desafio varchar(36) not null,
	status_desafio integer,
	url varchar(3000),
	primary key(id),
	constraint fk_pessoa_desafio_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_pessoa_desafio_desafio foreign key(id_desafio) references desafio(id)
);

-- Conquista
create table conquista (
	id varchar(36) default generate_uuid(),
	id_atributo varchar(36) not null,
	valor varchar(20) not null,
	ativo boolean,
	primary key (id),
	constraint fk_conquista_atributo foreign key(id_atributo) references atributo(id)
);

-- Carrinho
create table carrinho (
	id varchar(36) default generate_uuid(),
	id_conquista varchar(36) not null,
	quantidade integer,
	id_pessoa varchar(36) not null,
	primary key(id),
	constraint fk_carrinho_conquista foreign key(id_conquista) references conquista(id),
	constraint fk_carrinho_pessoa foreign key(id_pessoa) references pessoa(id)
);

-- HistoricoCompra
create table historico_compra (
	id varchar(36) default generate_uuid(),
	id_conquista varchar(36) not null,
	quantidade integer,
	valor varchar(20) not null,
	data_compra timestamp default now(),
	id_pessoa varchar(36),
	primary key(id),
	constraint fk_historico_compra_conquista foreign key(id_conquista) references conquista(id),
	constraint fk_historico_compra_pessoa foreign key(id_pessoa) references pessoa(id)
);

-- Atividade
create table atividade (
	id varchar(36) default generate_uuid(),
	id_pessoa varchar(36) not null,
	id_escola varchar(36) not null,
	data_hora timestamp default now(),
	id_desafio varchar(36) null,
	acao integer,
	primary key(id),
	constraint fk_atividade_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_atividade_escola foreign key(id_escola) references escola(id),
	constraint fk_atividade_desafio foreign key(id_desafio) references desafio(id)
);

-- ProfessorTurma
create table professor_turma (
	id varchar(36) default generate_uuid(),
	id_pessoa varchar(36) not null, 
	id_turma varchar(36) not null,
	primary key (id),
	constraint fk_professor_turma_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_professor_turma_turma foreign key(id_turma) references turma(id)
);

-- ProfessorDiscipina
create table professor_disciplina (
	id varchar(36) default generate_uuid(),
	id_pessoa varchar(36) not null, 
	id_disciplina varchar(36) not null,
	primary key (id),
	constraint fk_professor_disciplina_pessoa foreign key(id_pessoa) references pessoa(id),
	constraint fk_professor_disciplina_disciplina foreign key(id_disciplina) references disciplina(id)
);

/*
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
*/