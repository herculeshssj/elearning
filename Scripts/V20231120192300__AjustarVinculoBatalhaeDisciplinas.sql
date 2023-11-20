/* Inclusão de mais três campo na tabela batalha */
ALTER TABLE batalha ADD COLUMN id_pessoa varchar(36) NULL;
ALTER TABLE batalha ADD COLUMN id_disciplina varchar(36) NULL;
ALTER TABLE batalha ADD COLUMN id_turma varchar(36) NULL;

/* Ajustando os dados */
update 
	batalha 
set 
	id_pessoa = (
		select 
			max(id) 
		from 
			pessoa 
		where 
			vinculo = 'PROFESSOR'
	)
;

update
	batalha
set 
	id_disciplina = (
		select
			max(d.id)
		from 
			disciplina d 
		inner join 
			professor_disciplina pd on pd.id_disciplina = d.id 
		inner join
			pessoa p on p.id = pd.id_pessoa and p.vinculo = 'PROFESSOR'
	)
;

update
	batalha
set 
	id_turma = (
		select
			max(t.id)
		from 
			turma t 
		inner join 
			professor_turma pd on pd.id_turma = t.id 
		inner join
			pessoa p on p.id = pd.id_pessoa and p.vinculo = 'PROFESSOR'
	)
;

/* Ajustando o tipo de dados das novas colunas */
ALTER TABLE batalha alter COLUMN id_pessoa set not NULL;
ALTER TABLE batalha alter COLUMN id_disciplina set not NULL;

/* Atribuindo as chaves estrangeiras */
ALTER TABLE batalha ADD constraint fk_batalha_pessoa foreign key (id_pessoa) references pessoa(id);
ALTER TABLE batalha ADD constraint fk_batalha_disciplina foreign key (id_disciplina) references disciplina(id);
ALTER TABLE batalha ADD constraint fk_batalha_turma foreign key (id_turma) references turma(id);
