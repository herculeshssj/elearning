/* SQL definitivo */

truncate atividade;

ALTER table atividade ALTER COLUMN acao TYPE varchar(20) USING acao::varchar;

ALTER TABLE pessoa ALTER COLUMN vinculo TYPE varchar(12) USING vinculo::varchar;

update pessoa set vinculo = 'ADMIN' where vinculo = '1';
update pessoa set vinculo = 'PROFESSOR' where vinculo = '2';
update pessoa set vinculo = 'COLABORADOR' where vinculo = '3';
update pessoa set vinculo = 'ALUNO' where vinculo = '4';

ALTER TABLE desafio ALTER COLUMN status_desafio TYPE varchar(10) USING status_desafio::varchar;

update desafio set status_desafio = 'CADASTRADO';

truncate pessoa_desafio ;

ALTER TABLE pessoa_desafio ALTER COLUMN status_desafio TYPE varchar(10) USING status_desafio::varchar;

-- Inclusão de disciplinas favoritas
INSERT INTO public.atributo
(id, nome)
VALUES('da1624b3-31f3-ee5d-94ce-a531563cb0d8', 'DISCIPLINA_FAVORITA1');
INSERT INTO public.atributo
(id, nome)
VALUES('e9148529-7064-a9b8-5a99-59a014b588f6', 'DISCIPLINA_FAVORITA2');
INSERT INTO public.atributo
(id, nome)
VALUES('d0f14bf5-d217-830c-3a82-97f9794296f3', 'DISCIPLINA_FAVORITA3');


-- Inclusão de mais disciplinas
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('94a8cb24-3314-a6b7-04ea-3f6436c0050a', 'História', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('33abcb79-286a-20f6-d2ea-dd0b5edfff3a', 'Geografia', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('f9c01b4b-7e58-a90e-8fd1-b57a6b55b1c1', 'Biologia', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('7c5225c4-e9f6-47ef-63dd-4d828c7cf7c8', 'Literatura', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('cbb51606-3fa8-54f3-7e12-abc8e0aebf3c', 'Filosofia', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('ae329bd8-7044-21a3-7df9-e4c6f10daca5', 'Física', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
INSERT INTO public.disciplina
(id, nome, id_escola)
VALUES('cfd4d110-ae48-ad42-f85f-0e3ab0cbfd7f', 'Química', '6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');




/* SQL definitivo */