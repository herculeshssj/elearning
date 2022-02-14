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

select * from desafio d ;
select * from desafio_atributo da ;
select * from atividade a order by a.data_hora desc;
select count(*) from atividade a ;

select * from pessoa p where p.id = 'dce14522-4789-4aa4-acce-f0028fa564fc';


select * from professor_disciplina pd ;
select * from professor_turma pt ;


alter table atividade add column observacao varchar(5000) null;

select * from desafio d 
inner join desafio_atributo da on d.id = da.id_desafio 
;
select * from atividade a order by a.data_hora desc;

select * from desafio d where d.id = 'ce58ef99-189d-43e5-9d9b-5df37fd70d8c';