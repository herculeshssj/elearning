select * from escola e ;

select * from atividade a ;
select count(*) from atividade a ;

select * from desafio d ;
select * from pessoa p ; -- d0873b7d-c866-4989-a603-24efa5e4c849

select * from pessoa_desafio pd ;

alter table atividade add column id_desafio varchar(36) null;
alter table atividade add constraint fk_atividade_desafion foreign key (id_desafio) references desafio(id);

/*************************************************************/

alter table desafio add column data_expiracao timestamp null;

/*************************************************************/

alter table desafio add column url varchar(3000) null;
alter table pessoa_desafio add column url varchar(3000) null;

/*************************************************************/

alter table desafio add column nivel_dificuldade integer not null default 3;

/*************************************************************/