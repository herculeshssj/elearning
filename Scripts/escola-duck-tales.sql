/*** Usuários Escola Duck Tales ***/

/*** Escola ***/
INSERT INTO public.escola (id, nome) VALUES(generate_uuid(), 'Escola Duck Tales');
select * from escola e ;

/*** Pessoas ***/

/*
 * Todos os usuário tem senha '123456'.
 * 
 * Padrão de matrícula: 
 * A0001, A0002, A0003, etc. - padrão de matrícula dos alunos
 * P0001, P0002, P0003, etc. - padrão de matrícula dos professores
 */

/* Alunos */
INSERT INTO public.pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo)
VALUES(generate_uuid(), '', 'A0001', 'adf5f104-7186-b241-7290-d8f2609e696e', '', 'ALUNO', true);

/* Professores */
INSERT INTO public.pessoa (id, nome, matricula, id_escola, senha, vinculo, ativo)
VALUES(generate_uuid(), '', 'P0001', 'adf5f104-7186-b241-7290-d8f2609e696e', '', 'PROFESSOR', true);


