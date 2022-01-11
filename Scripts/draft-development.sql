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



