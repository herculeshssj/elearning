-- Inclusão de um campo de detalhes da conquista para o aluno poder obter mais informações
alter table conquista add column detalhes text null;

-- Inclusão da coluna id_conquista na tabela atividade
alter table atividade add column id_conquista varchar(36) null;
alter table atividade add constraint fk_conquista_atividade foreign key(id_conquista) references conquista(id);

