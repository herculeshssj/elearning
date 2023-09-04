/* Exclusão das disciplinas desnecessárias */
delete from disciplina where id = '33abcb79-286a-20f6-d2ea-dd0b5edfff3a';
delete from disciplina where id = 'f9c01b4b-7e58-a90e-8fd1-b57a6b55b1c1';
delete from disciplina where id = '7c5225c4-e9f6-47ef-63dd-4d828c7cf7c8';
delete from disciplina where id = 'cbb51606-3fa8-54f3-7e12-abc8e0aebf3c';
delete from disciplina where id = 'ae329bd8-7044-21a3-7df9-e4c6f10daca5';
delete from disciplina where id = 'cfd4d110-ae48-ad42-f85f-0e3ab0cbfd7f';
delete from disciplina where id = '94a8cb24-3314-a6b7-04ea-3f6436c0050a';


/* Inclusão das colunas imagem e descrição na tabela disciplina */
alter table disciplina add column descricao varchar(1000) null;
alter table disciplina add column imagem varchar(1000) null;


/* Atualização das disciplinas existentes */
UPDATE 
	disciplina
SET 
	nome='Português', 
	id_escola='6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 
	descricao='Já pararou pra pensar que por conta das redes sociais, escrevemos mais que falamos… Então venha melhorar a forma de mandar suas mensagens!', 
	imagem=null
WHERE 
	id='fc60557c-0422-42d9-a770-7c870e760ad9';

UPDATE 
	disciplina
SET 
	nome='Matemática', 
	id_escola='6f9f2771-43f7-414d-a5cf-b67eb7eec2b7', 
	descricao='Você sabia que os números já foram considerados deuses? A matemática é muito mais que só número… Vem nessa viagem!', 
	imagem='https://hssj.dev.br/wp-content/uploads/2023/09/elearning-matematica.png'
WHERE id='16062888-c923-425b-9aa2-6093474ea9e6';
 

/* Cadastro das demais disciplinas e suas respectivas imagens e descrições */
INSERT INTO disciplina (id, nome, descricao, imagem, id_escola) VALUES(
	generate_uuid(), 
	'História', 
	'Você e seus amigos possuem histórias… Explore também as histórias do mundo!',
	'https://hssj.dev.br/wp-content/uploads/2023/09/elearning-historia.png',
	'6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');

INSERT INTO disciplina (id, nome, descricao, imagem, id_escola) VALUES(
	generate_uuid(), 
	'Geografia', 
	'Onde a histórias ganha contornos… Explore onde e como as intrigas mundo a fora acorreram!',
	'https://hssj.dev.br/wp-content/uploads/2023/09/elearning-geografia.png',
	'6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');

INSERT INTO disciplina (id, nome, descricao, imagem, id_escola) VALUES(
	generate_uuid(), 
	'Física', 
	'Sabe o que tem em comum entre jogar no celular e trollar um amigo no TikTok? Sim, física! Venha explorar esse novo universo...',
	'https://hssj.dev.br/wp-content/uploads/2023/09/elearning-fisica.png',
	'6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');

INSERT INTO disciplina (id, nome, descricao, imagem, id_escola) VALUES(
	generate_uuid(), 
	'Química', 
	'Explodir mentos com coca-cola ou pintar o cabelo de rosa… Nada disso seria possível em química. Venha fazer experiências também!',
	'https://hssj.dev.br/wp-content/uploads/2023/09/elearning-quimica.png',
	'6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
	

INSERT INTO disciplina (id, nome, descricao, imagem, id_escola) VALUES(
	generate_uuid(), 
	'Artes', 
	'Sabe aquele filme legal, aquele jogo ou série que você adora? Tudo isso é uma forma de arte. Venha conhecer todas!',
	null,
	'6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
	

INSERT INTO disciplina (id, nome, descricao, imagem, id_escola) VALUES(
	generate_uuid(), 
	'Inglês', 
	'Sabe aqueles jogos que demoram a vir com tradução para o Brasil. Falando inglês isso não será mais um problema. Vem entender a língua do mundo!',
	null,
	'6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');
	
INSERT INTO disciplina (id, nome, descricao, imagem, id_escola) VALUES(
	generate_uuid(), 
	'Redação', 
	'Todo mundo vai fazer um textão no facebook um dia… Você já sabe como fazer o seu? Aqui você irá aprender a elaborar melhor os seus textos.',
	null,
	'6f9f2771-43f7-414d-a5cf-b67eb7eec2b7');