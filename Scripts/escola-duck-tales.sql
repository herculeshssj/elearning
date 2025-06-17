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


/************************************************************/
-- Criando uma nova turma
insert into turma (id, nome, codigo, id_escola) values (generate_uuid(), 'Patópolis - Turma B', 'PT0002', '12c8d180-5fe7-47df-a056-f19b56cac966');
select * from turma;

-- Atualizando a turma existente
update turma set nome = 'Patópolis - Turma A' where id = 'c4804698-ce2d-40bb-ba78-93486cf6aaf7';

-- Realocando os alunos entre as turmas
select * from aluno_turma at2 ;

update aluno_turma set id_turma = '862818d9-ca05-d01c-d81b-f69109ed5c29' where id in (
	select id from aluno_turma where id_turma = 'c4804698-ce2d-40bb-ba78-93486cf6aaf7' order by id_pessoa asc limit 7
);

select * from pessoa p where matricula ilike 'A%' or matricula ilike 'P%';

UPDATE public.pessoa SET nome='Mariana Santos' WHERE id='4dab76ca-521b-453b-bdfd-b8ec23af9fa9';
UPDATE public.pessoa SET nome='Felipe Almeida' WHERE id='3f8a19bc-1e68-47c0-b5d3-4fa2ac7e21fb';
UPDATE public.pessoa SET nome='Cláudia Mendes' WHERE id='205a838e-0c51-4d4e-9c2c-4e27d0de1f6f';
UPDATE public.pessoa SET nome='Roberto Lima' WHERE id='10e6f6dc-0f3b-4586-b744-a216fd27921d';
UPDATE public.pessoa SET nome='Sofia Costa' WHERE id='65ccc1fa-e485-45a2-9130-4587bc76e7ba';
UPDATE public.pessoa SET nome='Jorge e Ricardo' WHERE id='6b46ae0d-35a9-4dde-ae35-949e70887e23';
UPDATE public.pessoa SET nome='Lucas Pereira' WHERE id='45fb7b33-6a9b-4274-aa91-1446f1297d6f';
UPDATE public.pessoa SET nome='Renata Ribeiro' WHERE id='f886acc8-4a30-4fc3-af2a-517c275d7032';
UPDATE public.pessoa SET nome='Gustavo Soares' WHERE id='7e7340f7-13e0-4a5a-8f53-cc7024e24daa';
UPDATE public.pessoa SET nome='Fabricio Martins' WHERE id='63b85f52-3088-4d72-88d7-8dfee674c773';
UPDATE public.pessoa SET nome='Juliana Ferreira' WHERE id='6fcf9ceb-2b0a-44a7-8779-476072000398';
UPDATE public.pessoa SET nome='Vinícius da Silva' WHERE id='5944f1c1-9a2e-4083-8fe5-5dc35a6a5918';
UPDATE public.pessoa SET nome='Eliane Gonçalves' WHERE id='5253646c-c567-4a0c-99d7-a1d4ba34a294';
UPDATE public.pessoa SET nome='Tiago Rocha' WHERE id='7177f53a-d32d-4961-9578-0231f3480270';
UPDATE public.pessoa SET nome='Alberto Mendes' WHERE id='3d7c49df-9b6f-49e4-a36c-4fdf759b7405';
UPDATE public.pessoa SET nome='Beatriz Almeida' WHERE id='c52647e1-60f5-41ae-b4cc-5c5df8e3b3a2';
UPDATE public.pessoa SET nome='Carlos Afonso' WHERE id='efaab89a-9298-4e35-ab63-0e45be543c3f';
UPDATE public.pessoa SET nome='Larissa Nascimento' WHERE id='2e72345e-6acc-472c-8732-2939686aacd0';
UPDATE public.pessoa SET nome='Marcos Dias' WHERE id='e24f15e7-9ee0-4328-b9a3-02eaa6a3769d';
UPDATE public.pessoa SET nome='Isabela Cunha' WHERE id='5c2c4194-4e9d-4d19-ae33-f0611fdb3598';
UPDATE public.pessoa SET nome='Ricardo Santos' WHERE id='e9cc04a3-bd5d-426d-9496-4ebb615085e2';
UPDATE public.pessoa SET nome='Fernanda Oliveira' WHERE id='5ec1a80c-a738-4945-92ca-df6a1bd7de0e';
UPDATE public.pessoa SET nome='Eduardo Campos' WHERE id='3c31f98b-9041-47e9-ac8d-6fbfaaa5c0d8';
UPDATE public.pessoa SET nome='Flávia Rocha' WHERE id='c8d69e0f-4061-414b-88fc-449eadb0a4f9';

/**********************************************************************/

select p.nome as Aluno, p.matricula as Matricula, t.nome as Turma from aluno_turma at2
inner join turma t on t.id = at2.id_turma 
inner join pessoa p on p.id = at2.id_pessoa 
where p.matricula ilike 'A%' or p.matricula ilike 'P%'
order by t.nome, p.matricula;



/***********************************************************************/


select * from pessoa p ; -- dce14522-4789-4aa4-acce-f0028fa564fc - Arnaldo - Português
select * from pessoa p ; -- d0873b7d-c866-4989-a603-24efa5e4c849 - Bernardo - Matemática

-- Disciplina do professor Arnaldo
select * from disciplina d 
inner join professor_disciplina pd on pd.id_disciplina = d.id 
inner join pessoa p on p.id = pd.id_pessoa 
where 
p.id = 'dce14522-4789-4aa4-acce-f0028fa564fc'
;


-- Desafios do professor Arnaldo
select * from desafio
where 
id_disciplina in (
select d.id from disciplina d 
inner join professor_disciplina pd on pd.id_disciplina = d.id 
inner join pessoa p on p.id = pd.id_pessoa 
where 
p.id = 'dce14522-4789-4aa4-acce-f0028fa564fc'
);


-- Atividades
-- Atividades dos desafios da disciplina do professor Arnaldo
select * from atividade a 
where 
a.id_desafio in (
select ds.id from desafio ds
where 
id_disciplina in (
select d.id from disciplina d 
inner join professor_disciplina pd on pd.id_disciplina = d.id 
inner join pessoa p on p.id = pd.id_pessoa 
where 
p.id = 'd0873b7d-c866-4989-a603-24efa5e4c849'
)
);


/*******************************************************************/
-- Disciplinas favoritas
select * from atributo a where a.nome ilike '%favorita%';

-- IDs das disciplinas favoritas
select * from pessoa_atributo pa where pa.id_atributo in (select id from atributo a where a.nome ilike '%favorita%');

-- Aluno e disciplina favorita
select * from (
select pa.id_atributo, pa.id_pessoa, pa.valor_atributo as id_disciplina from pessoa_atributo pa where pa.id_atributo in (select id from atributo a where a.nome ilike '%favorita%')
) F
inner join pessoa p on p.id = F.id_pessoa
inner join disciplina d on d.id = F.id_disciplina
;

-- Desafios das disciplinas favoritas dos alunos
select * from desafio d 
where 
d.id_disciplina in (
select F.id_disciplina from (
select pa.id_atributo, pa.id_pessoa, pa.valor_atributo as id_disciplina from pessoa_atributo pa where pa.id_atributo in (select id from atributo a where a.nome ilike '%favorita%')
) F
inner join pessoa p on p.id = F.id_pessoa
inner join disciplina d on d.id = F.id_disciplina
);


-- Atividades das disciplinas favoritas dos alunos
select
	a.id,
	a.id_pessoa,
	a.id_escola,
	a.acao,
	a.id_desafio,
	d.id_pessoa as id_professor,
	d.status_desafio,
	d.id_disciplina,
	d.id_turma,
	d.titulo,
	d.nivel_dificuldade,
	d2.*,
	p1.*
from 
	atividade a
inner join
	desafio d on d.id = a.id_desafio 
inner join 
	(
	select
		pa.id_atributo,
		pa.id_pessoa,
		pa.valor_atributo as id_disciplina
	from
		pessoa_atributo pa
	where
		pa.id_atributo in (
			select
				id
			from
				atributo a
			where
				a.nome ilike '%favorita%'
		)
	) F on F.id_disciplina = d.id_disciplina 
inner join 
	disciplina d2 on d2.id = F.id_disciplina
inner join
	pessoa p1 on p1.id = a.id_pessoa
;
	
	
	
