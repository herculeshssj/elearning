-- :)

select * from escola e ;  -- ID acc8c152-3d10-4029-84f9-b691898784b7
select * from pessoa p where id_escola = 'acc8c152-3d10-4029-84f9-b691898784b7';

/* default school */
/*
 * Teacher: Loren
 * Subject: History
 * 
 * Students:
 * Cheri
 * Portu
 * Tuga
 * Cotton
 * Shine
 * Cloud
 * Marine 
 */


/*** Insert of the data ***/

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Loren',
	'111111',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	2,
	true
);

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Cheri',
	'222222',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	4,
	true
);

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Portu',
	'333333',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	4,
	true
);

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Tuga',
	'444444',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	4,
	true
);

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Cotton',
	'555555',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	4,
	true
);

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Shine',
	'666666',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	4,
	true
);

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Cloud',
	'777777',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	4,
	true
);

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Marine',
	'888888',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	4,
	true
);

insert into pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo) values (
	generate_uuid(),
	'Hercules',
	'999999',
	'acc8c152-3d10-4029-84f9-b691898784b7',
	'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86',
	3,
	true
);


select * from disciplina d where id_escola = 'acc8c152-3d10-4029-84f9-b691898784b7';

insert into disciplina (id, nome, id_escola) values (generate_uuid(), 'Literature', 'acc8c152-3d10-4029-84f9-b691898784b7');

select * from turma where id_escola = 'acc8c152-3d10-4029-84f9-b691898784b7';
insert into turma (id, nome, codigo, id_escola) values (
	generate_uuid(),
	'Pet Class',
	'PETCLASS1A',
	'acc8c152-3d10-4029-84f9-b691898784b7'	
);


select * from aluno_turma at2 ;

select generate_uuid(), nome from pessoa p ;

insert into aluno_turma (id, id_pessoa, id_turma)
	select generate_uuid(), p.id, '4508eada-2215-43b8-a8e4-afcfcd17ee23' from pessoa p where p.id_escola = 'acc8c152-3d10-4029-84f9-b691898784b7';



-- Escola
select * from escola e where id = 'acc8c152-3d10-4029-84f9-b691898784b7';

-- Pessoas
select * from pessoa p where p.id_escola = 'acc8c152-3d10-4029-84f9-b691898784b7';

-- Disciplinas
select * from disciplina d where d.id_escola = 'acc8c152-3d10-4029-84f9-b691898784b7';

-- Turmas
select * from turma t where t.id_escola = 'acc8c152-3d10-4029-84f9-b691898784b7';

-- Grade horária
-- Turma
-- Disciplina
-- Professor
-- DiaSemana
-- Horário

-- Presença
-- Pessoa
-- Dia/Hora
-- Presente (sim/não)


/*************************************************************/
select * from pessoa_atributo pa 
inner join pessoa p on p.id = pa.id_pessoa ;

update pessoa_atributo set valor_atributo = '100' where id = '82a4207f-6d7f-69f6-f5ce-b8a5458a0ff2';
update pessoa_atributo set valor_atributo = '200' where id = '38573d26-dbf1-042b-79cf-fa6fe676b485';
update pessoa_atributo set valor_atributo = '300' where id = '60918581-74a5-536d-f008-fb92a9fec8ab';

delete from pessoa_atributo where valor_atributo = '0';

/*************************************************************/

select * from turma t ;
'0ff65288-eadf-4ef1-858e-012d8d2f3d32'

select * from aluno_turma at2 ;
insert into aluno_turma (id, id_pessoa, id_turma) values (generate_uuid(), '04b5c085-bca6-4fd5-afda-8a184af91acf', '0ff65288-eadf-4ef1-858e-012d8d2f3d32');
insert into aluno_turma (id, id_pessoa, id_turma) values (generate_uuid(), '730e47ac-8283-4c68-9375-8e87e3ec787d', '0ff65288-eadf-4ef1-858e-012d8d2f3d32');
insert into aluno_turma (id, id_pessoa, id_turma) values (generate_uuid(), 'b6edb9d7-57e7-494a-a8e2-d5432f989675', '0ff65288-eadf-4ef1-858e-012d8d2f3d32');

/*************************************************************/

-- ProfessorTurma
select * from turma t ;
select * from pessoa p ;
select * from disciplina d ;

insert into professor_turma (id, id_pessoa, id_turma) values (generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', '0ff65288-eadf-4ef1-858e-012d8d2f3d32');
insert into professor_turma (id, id_pessoa, id_turma) values (generate_uuid(), 'd0873b7d-c866-4989-a603-24efa5e4c849', '0ff65288-eadf-4ef1-858e-012d8d2f3d32');

insert into professor_disciplina (id, id_pessoa, id_disciplina) values (generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 'fc60557c-0422-42d9-a770-7c870e760ad9');
insert into professor_disciplina (id, id_pessoa, id_disciplina) values (generate_uuid(), 'd0873b7d-c866-4989-a603-24efa5e4c849', '16062888-c923-425b-9aa2-6093474ea9e6');


/*************************************************************/

select * from aluno_turma at2 ;
select * from atividade a ;
select * from desafio d ;
select * from desafio_atributo da ;
select * from pessoa p ;
select * from disciplina d ;
select * from turma t ;

-- Desafios do professor Arnaldo da disciplina Português
-- professorId = dce14522-4789-4aa4-acce-f0028fa564fc
-- escolaId = 6f9f2771-43f7-414d-a5cf-b67eb7eec2b7
-- disciplinaId = fc60557c-0422-42d9-a770-7c870e760ad9
-- turmaId = 0ff65288-eadf-4ef1-858e-012d8d2f3d32


INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 2, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 1', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 1');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 2, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 2', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 2');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 2, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 3', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 3');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 2, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 4', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 4');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 2, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 5', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 5');


-- Desafios do professor Bernardo da disciplina Matemática
-- professorId = d0873b7d-c866-4989-a603-24efa5e4c849
-- escolaId = 6f9f2771-43f7-414d-a5cf-b67eb7eec2b7
-- disciplinaId = 16062888-c923-425b-9aa2-6093474ea9e6
-- turmaId = 0ff65288-eadf-4ef1-858e-012d8d2f3d32
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 1', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 1');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 2', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 2');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 3', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 3');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 4', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 4');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES(generate_uuid(), 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 5', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 5');


select * from desafio_atributo da ;
select * from atributo a ;

INSERT INTO public.atributo
(id, nome)
VALUES(generate_uuid(), 'PONTUACAO_DESAFIO');


select * from atributo a ;

-- atributoId = 9b4cf85f-4bba-7590-5481-b973ef1e6e5b
select * from desafio d ;
select * from disciplina d ;


/*
ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc7
d4c60497-c0e9-c515-32a4-69dce1592e4a
11ff6285-c306-9289-f800-2bc3a3d9f0c6
2a5beaf2-a7cc-db9f-1dff-c2f278daadff
b5777736-3909-d086-963b-abff5c5894e2
*/
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc7', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'd4c60497-c0e9-c515-32a4-69dce1592e4a', '500');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '11ff6285-c306-9289-f800-2bc3a3d9f0c6', '200');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '2a5beaf2-a7cc-db9f-1dff-c2f278daadff', '300');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'b5777736-3909-d086-963b-abff5c5894e2', '400');


update desafio set status_desafio = 1 where status_desafio = 2;


select * from desafio d;
select * from desafio_atributo da 
/*
029a5094-8075-7faa-be8b-82f0f31b5dd6
28c381c3-6578-0276-48f0-5a2c1231648c
f23ecd9d-3d2b-c105-515d-3f85a410d949
5996ca79-78a7-d41a-97cd-edb5f0917b2c
b5fccf18-a501-984a-ec1e-ac240b9a65ee
*/
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '029a5094-8075-7faa-be8b-82f0f31b5dd6', '400');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '28c381c3-6578-0276-48f0-5a2c1231648c', '200');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'f23ecd9d-3d2b-c105-515d-3f85a410d949', '600');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '5996ca79-78a7-d41a-97cd-edb5f0917b2c', '800');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES(generate_uuid(), '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'b5fccf18-a501-984a-ec1e-ac240b9a65ee', '1000');



/*************************************************************/

select * from pessoa_desafio pd ;

select * from pessoa_desafio pd 
join desafio d on d.id = pd.id_desafio
join pessoa p on p.id = d.id_pessoa 
where pd.status_desafio = 2;


select * from pessoa_desafio pd 
inner join desafio d on d.id = pd.id_desafio 
inner join pessoa p on p.id = pd.id_pessoa 
where pd.id = '0a837175-55be-41ee-9b5f-87275e77467f'

select * from pessoa_atributo pa where pa.id_pessoa = '04b5c085-bca6-4fd5-afda-8a184af91acf'


/*************************************************************/

alter table atividade add column id_desafio varchar(36) null;
alter table atividade add constraint fk_atividade_desafion foreign key (id_desafio) references desafio(id);

/*************************************************************/

select * from atividade a order by a.data_hora desc;

/*************************************************************/


alter table desafio add column data_expiracao timestamp null;


/*************************************************************/


alter table desafio add column url varchar(3000) null;
alter table pessoa_desafio add column url varchar(3000) null;


/*************************************************************/

select * from desafio d ;
select * from desafio_atributo da ;

INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc8', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 6', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 6', NULL, NULL);
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc9', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 7', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 7', NULL, NULL);
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548cca', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 8', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 8', NULL, NULL);
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548ccb', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 9', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 9', NULL, NULL);
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548ccc', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 10', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 10', NULL, NULL);

INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c63', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc8', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c6f', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc9', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c70', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548cca', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c71', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548ccb', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c72', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548ccc', '100');


/*************************************************************/

select * from desafio d ;
select * from pessoa_desafio pd ;
select * from atividade a order by a.data_hora desc;

alter table desafio add column nivel_dificuldade integer not null default 3;


/*************************************************************/


select * from desafio d 
inner join desafio_atributo da on d.id = da.id_desafio 
;

select * from atividade a order by a.data_hora desc;

select * from pessoa p where p.id = 'dce14522-4789-4aa4-acce-f0028fa564fc';


select * from professor_disciplina pd ;
select * from professor_turma pt ;

alter table atividade add column observacao varchar(5000) null;

/*************************************************************/

select * from professor_disciplina pd ;
'dce14522-4789-4aa4-acce-f0028fa564fc'
select * from desafio d ;

select count(*) from atividade a ;