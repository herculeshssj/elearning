/*** Relatórios ***/


/*** Interação dos alunos com a disciplina do professor ***/
select
	a.acao,
	df.nivel_dificuldade,
	d.nome as disciplina,
	p1.nome as aluno,
	p2.nome as professor,
	e.nome as escola
from
	atividade a 
inner join
	desafio df on df.id = a.id_desafio 
inner join 
	disciplina d on d.id = df.id_disciplina
inner join	escola e on e.id = d.id_escola 
left join 
	pessoa p1 on p1.id = a.id_pessoa and p1.vinculo = 'ALUNO'
left join 
	pessoa p2 on p2.id = df.id_pessoa
where 
	p1.vinculo = 'ALUNO'
;


/*** Fã-clube da disciplina ***/

select
	a.acao,
	df.nivel_dificuldade,
	d.nome as disciplina,
	p1.nome as aluno,
	e.nome as escola
from 
	atividade a
inner join
	desafio df on df.id = a.id_desafio 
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
	) F on F.id_disciplina = df.id_disciplina 
inner join 
	disciplina d on d.id = F.id_disciplina
inner join 
	escola e on e.id = d.id_escola 
inner join
	pessoa p1 on p1.id = a.id_pessoa
where 
	p1.vinculo = 'ALUNO'
;
