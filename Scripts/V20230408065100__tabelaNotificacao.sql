create table notificacao (
	id varchar(36) default generate_uuid(),
	mensagem text not null,
	data_hora timestamp default now(),
	id_pessoa varchar(36) not null,
	visualizado boolean default false,
	primary key(id)
);

alter table notificacao add constraint fk_notificacao_pessoa foreign key(id_pessoa) references pessoa(id);

ALTER TABLE public.atividade ALTER COLUMN acao TYPE varchar(30) USING acao::varchar;
