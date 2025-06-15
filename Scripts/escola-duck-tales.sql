/*** Usuários Escola Duck Tales ***/

/*
 * Todos os usuário tem senha '123456'.
 * 
 * Padrão de matrícula: 
 * A0001, A0002, A0003, etc. - padrão de matrícula dos alunos
 * P0001, P0002, P0003, etc. - padrão de matrícula dos professores
 * 
 * A criação da escola é via script Python, acessível via http://localhost:5000/usuario/inicializa
 */

select * from escola;
select * from pessoa p ;

select * from pessoa_atributo pa
select * from atributo a ;

select * from turma t ;
select * from aluno_turma at2 


select * from professor_turma pt ;
select * from disciplina d ;
select * from professor_disciplina pd ;


select * from professor_turma pt; 
select * from aluno_turma at2 ;


insert into public.professor_turma 
	select
		generate_uuid(),
		p.id,
		'c4804698-ce2d-40bb-ba78-93486cf6aaf7'
	from 
		public.pessoa p where p.vinculo = 'PROFESSOR' and p.id_escola = '12c8d180-5fe7-47df-a056-f19b56cac966' ;





INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('2fe69ba7-9865-401d-9faa-5eda6cbf6d52', '5abb09ce-2c63-48a6-a3ff-e91d4c55e5f2', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');
INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('8e41dbcc-c71f-4823-8194-0204f8674b2f', '54d9aac5-5e4f-4312-9e6d-83278103f954', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');
INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('cb553d9b-5a12-48bb-bb2f-ac18a589727a', 'cb4c963c-1580-460b-9704-4f7c1b002024', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');
INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('f3c6770e-0c9d-4bbd-8a85-6c3dd41833cc', '32c3cd78-7555-4c7b-847f-9ef75a66350e', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');
INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('4b118c63-0138-457e-982b-f6006b3d3560', '98e02254-c91d-4ea8-b639-4c950043a0f6', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');
INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('448e0fbf-d870-4ddc-bc42-01df096e573d', '10cbfe40-ab28-4e3b-9c72-0015a402f6a7', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');
INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('50a4939a-fd04-4925-824f-b6c81e5a17c1', '1e032d2e-2e3c-4b12-bbb5-4182c600d24a', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');
INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('9e4730f5-00bf-4bd2-bf2b-cd1e8dbcb943', 'b8ac0842-a124-420a-9e4a-c0e4b0bcd4b0', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');
INSERT INTO public.professor_turma
(id, id_pessoa, id_turma)
VALUES('913874f1-5d80-429a-88d5-345229c2b05c', '991926f5-8f34-4b21-9556-800de93692d1', 'c4804698-ce2d-40bb-ba78-93486cf6aaf7');

/**********************************************************/

select * from escola e;
select * from pessoa p ;

-- Professores - 9 professores - P0001 à P0009
select * from pessoa p where matricula like 'P%';
-- Alunos - 15 alunos - A0001 à A0015
select * from pessoa p where matricula like 'A%';

-- 9 disciplinas
select * from disciplina d 
inner join professor_disciplina pd on pd.id_disciplina = d.id 
inner join pessoa p on p.id = pd.id_pessoa 
where p.id_escola = '12c8d180-5fe7-47df-a056-f19b56cac966';

-- Turmas
select * from turma t ;
select * from professor_turma pt 
select * from aluno_turma at2 ;


-- Atributos
select * from atributo a ;
select * from pessoa_atributo pa ;


-- Desafios
select * from desafio d 



