/*
    Script SQL que realiza o insert inicial dos dados na base
*/

-- Escolas
INSERT INTO public.escola
(id, nome)
VALUES('6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 'Escola padrao');
INSERT INTO public.escola
(id, nome)
VALUES('acc8c152-3d10-4029-84f9-b691898784b7', 'Escola exemplo');

-- Disciplinas
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('fc60557c-0422-42d9-a770-7c870e760ad9', 'Português', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('16062888-c923-425b-9aa2-6093474ea9e6', 'Matemática', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');

-- Pessoas
INSERT INTO public.pessoa
(id, nome, matricula, id_escola, senha, vinculo, ativo)
VALUES('6b55f280-707e-4073-ac22-05fc4cc8b1c2', 'Administrador', '123456', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 1, true);
INSERT INTO public.pessoa
(id, nome, matricula, id_escola, senha, vinculo, ativo)
VALUES('dce14522-4789-4aa4-acce-f0028fa564fc', 'Arnaldo - Português', '13579', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 2, true);
INSERT INTO public.pessoa
(id, nome, matricula, id_escola, senha, vinculo, ativo)
VALUES('d0873b7d-c866-4989-a603-24efa5e4c849', 'Bernardo - Matemática', '02468', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 2, true);
INSERT INTO public.pessoa
(id, nome, matricula, id_escola, senha, vinculo, ativo)
VALUES('04b5c085-bca6-4fd5-afda-8a184af91acf', 'Huguinho', '11111', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 4, true);
INSERT INTO public.pessoa
(id, nome, matricula, id_escola, senha, vinculo, ativo)
VALUES('730e47ac-8283-4c68-9375-8e87e3ec787d', 'Zezinho', '22222', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 4, true);
INSERT INTO public.pessoa
(id, nome, matricula, id_escola, senha, vinculo, ativo)
VALUES('b6edb9d7-57e7-494a-a8e2-d5432f989675', 'Luizinho', '33333', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 4, true);

-- Turmas
INSERT INTO public.turma
(id, nome, codigo, id_escola)
VALUES('0ff65288-eadf-4ef1-858e-012d8d2f3d32', '8a ano - Turma A', 'TURMA_8A', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
INSERT INTO public.turma
(id, nome, codigo, id_escola)
VALUES('3117b68e-31f2-4b90-a0ee-503054f2bdad', '8a ano - Turma B', 'TURMA_8B', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');



