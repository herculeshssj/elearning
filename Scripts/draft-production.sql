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

/*************************************************************/

alter table conquista add column descricao varchar(100) null;
alter table conquista add column recorrente boolean default false;

/*************************************************************/

INSERT INTO public.atributo
(id, nome)
VALUES('470add97-5810-e9fb-7c84-c34884c2766e', 'ESPECIALISTA_PORTUGUES_NIVEL_1');
INSERT INTO public.atributo
(id, nome)
VALUES('cf4a6843-3b96-c7da-c637-d89e5c320bef', 'ESPECIALISTA_PORTUGUES_NIVEL_2');
INSERT INTO public.atributo
(id, nome)
VALUES('334a20e7-2510-a67d-4777-cf949dfd9991', 'ESPECIALISTA_PORTUGUES_NIVEL_3');
INSERT INTO public.atributo
(id, nome)
VALUES('75e5012f-a274-74ac-a37a-f2f806fae9e7', 'ESPECIALISTA_PORTUGUES_NIVEL_4');
INSERT INTO public.atributo
(id, nome)
VALUES('cf4bea86-20f5-8570-5c22-b4ccd6f09944', 'ESPECIALISTA_PORTUGUES_NIVEL_5');
INSERT INTO public.atributo
(id, nome)
VALUES('1036964c-6527-f529-9734-682340f4c8e3', 'ESPECIALISTA_MATEMATICA_NIVEL_1');
INSERT INTO public.atributo
(id, nome)
VALUES('03a5e1b3-8729-a798-21f4-e80b1c4ea109', 'ESPECIALISTA_MATEMATICA_NIVEL_2');
INSERT INTO public.atributo
(id, nome)
VALUES('dcf78d66-dea8-e370-a5cc-923694268813', 'ESPECIALISTA_MATEMATICA_NIVEL_3');
INSERT INTO public.atributo
(id, nome)
VALUES('cb084997-720b-b682-3f50-265fd40684ca', 'ESPECIALISTA_MATEMATICA_NIVEL_4');
INSERT INTO public.atributo
(id, nome)
VALUES('a06ef0d1-c795-2b90-1a2d-9dd4a8280168', 'FOLGA_SEXTA');
INSERT INTO public.atributo
(id, nome)
VALUES('b889bddb-3708-32f4-6773-03cfde614811', 'ABONO_FALTA');
INSERT INTO public.atributo
(id, nome)
VALUES('bdd61476-f019-3a0d-438a-12887755a822', 'PONTO_MEDIA');
INSERT INTO public.atributo
(id, nome)
VALUES('7056f808-c60a-458a-bdf9-5d172265a967', 'DISPENSA_AVALIACAO');


INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('e7e9e6d3-b166-07d3-cc3b-212ca2c59813', '470add97-5810-e9fb-7c84-c34884c2766e', '5000', true, 'Especialista em Língua Portuguesa - Nível I', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('dbc0e4f6-11ae-2f4b-5d7a-f8ccf58e5952', 'cf4a6843-3b96-c7da-c637-d89e5c320bef', '15000', true, 'Especialista em Língua Portuguesa - Nível II', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('c37612f8-d5c0-56fa-c23d-660b82749515', '334a20e7-2510-a67d-4777-cf949dfd9991', '25000', true, 'Especialista em Língua Portuguesa - Nível III', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('b4103c67-7392-900c-685f-765144fe14d7', '75e5012f-a274-74ac-a37a-f2f806fae9e7', '50000', true, 'Especialista em Língua Portuguesa - Nível IV', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('fe4e75db-2a9e-050e-716f-a2760875fe3a', 'cf4bea86-20f5-8570-5c22-b4ccd6f09944', '100000', true, 'Especialista em Língua Portuguesa - Nível V', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('3d1406b0-6695-726c-8f35-77c2ff37abac', '1036964c-6527-f529-9734-682340f4c8e3', '10000', true, 'Especialista em Exatas - Nível I', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('cacdaa06-f0f4-3c72-3246-2935d355f9f0', '03a5e1b3-8729-a798-21f4-e80b1c4ea109', '25000', true, 'Especialista em Exatas - Nível II', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('91fa6055-18d3-8308-e293-c687675051c7', 'dcf78d66-dea8-e370-a5cc-923694268813', '50000', true, 'Especialista em Exatas - Nível III', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('d1dbc869-2a27-b32e-bd4d-149888eba41e', 'cb084997-720b-b682-3f50-265fd40684ca', '100000', true, 'Especialista em Exatas - Nível IV', false);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('c71fee64-f4ac-1e0a-fc11-81ef4c98ab6d', 'a06ef0d1-c795-2b90-1a2d-9dd4a8280168', '10000', true, 'Folga na sexta', true);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('2fc63356-d2c3-f23e-2b79-7b83dbe740a1', 'b889bddb-3708-32f4-6773-03cfde614811', '25000', true, 'Abono de falta', true);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('fec8bb1a-5e76-cd75-2f88-e1695cc11c14', 'bdd61476-f019-3a0d-438a-12887755a822', '50000', true, 'Ponto para média', true);
INSERT INTO public.conquista
(id, id_atributo, valor, ativo, descricao, recorrente)
VALUES('e6e8c20b-6269-fc79-6914-435c11091fa7', '7056f808-c60a-458a-bdf9-5d172265a967', '100000', true, 'Dispensa de avaliação', true);


/*************************************************************/

