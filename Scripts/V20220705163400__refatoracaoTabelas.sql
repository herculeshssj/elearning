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



/* SQL definitivo */