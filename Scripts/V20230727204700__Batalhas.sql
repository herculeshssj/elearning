-- Criação de tabela 'Batalha'
create table batalha (
    id varchar(36) default generate_uuid(),
    descricao varchar(100) not null,
    status_batalha varchar(15) not null,
    primary key(id)
);

-- Criação da tabela 'BatalhaDesafio'
create table batalha_desafio(
    id varchar(36) default generate_uuid(),
    id_batalha varchar(36) not null,
    id_desafio varchar(36) not null,
    primary ley (id)
);

alter table batalha_desafio add constraint fk_batalha_desafio_batalha foreign key(id_batalha) references batalha(id);
alter table batalha_desafio add constraint fk_batalha_desafio_desafio foreign key(id_desafio) references desafio(id);

-- Criação da tabela 'BatalhaConquista'
create table batalha_conquista(
    id varchar(36) default generate_uuid(),
    id_batalha varchar(36) not null,
    id_conquista varchar(36) not null,
    primary ley (id)
);

alter table batalha_conquista add constraint fk_batalha_conquista_batalha foreign key(id_batalha) references batalha(id);
alter table batalha_conquista add constraint fk_batalha_conquista_conquista foreign key(id_conquista) references batalha(id);


-- Criação da tabela 'BatalhaAluno'
create table batalha_aluno(
    id varchar(36) default generate_uuid(),
    id_batalha varchar(36) not null,
    id_pessoa varchar(36) not null,
    status_batalha varchar(15) not null,
    primary ley (id)
);

alter table batalha_aluno add constraint fk_batalha_aluno_batalha foreign key(id_batalha) references batalha(id);
alter table batalha_aluno add constraint fk_batalha_aluno_pessoa foreign key(id_pessoa) references pessoa(id);

-- Inclusão da coluna id_batalha na tabela atividade
alter table atividade add column id_batalha varchar(36) null;
alter table atividade add constraint fk_batalha_atividade foreign key(id_batalha) references batalha(id);