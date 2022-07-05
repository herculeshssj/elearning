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


/* SQL definitivo */


select * from pessoa p ;
select * from desafio d ;
select * from pessoa_desafio pd ;
