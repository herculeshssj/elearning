select * from disciplina d where id_escola = '12c8d180-5fe7-47df-a056-f19b56cac966';

Química:
update disciplina set descricao = 'Explodir Mentos com Coca-Cola? Pintar o cabelo de rosa? Nada disso seria possível sem a Química! É a matéria que te mostra como as coisas se transformam, criando misturas malucas e reações incríveis. Vista seu jaleco e venha fazer suas próprias experiências!' where id = '075c0f77-f9f8-44b2-9c4f-a7de9a05b9f9';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-quimica.jpg' where id = '075c0f77-f9f8-44b2-9c4f-a7de9a05b9f9';

---

Matemática:
update disciplina set descricao = 'Você sabia que os números já foram vistos como deuses? A Matemática é muito mais que só contas chatas. Ela está por trás dos seus games favoritos, da tecnologia que você usa e até da música que você ouve. Vem nessa viagem lógica e descubra o poder dos padrões e dos enigmas!' where id = '02baef25-af13-4033-bf77-a43072a3cb29';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-matematica.jpg' where id = '02baef25-af13-4033-bf77-a43072a3cb29';

---

Física:
update disciplina set descricao = 'O que jogar no celular e trollar um amigo no TikTok têm em comum? Física! Sim, é a ciência que explica o movimento, a energia, a luz, o som... Tudo que faz o mundo girar! Prepare-se para explodir sua mente e entender como a realidade funciona.' where id = '03357dfe-a7b2-4231-a173-14c1b998b865';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-fisica.jpg'  where id = '03357dfe-a7b2-4231-a173-14c1b998b865';

---

História:
update disciplina set descricao = 'Você e seus amigos têm suas próprias histórias... Mas e se eu te disser que o mundo também tem as dele? Descubra o que rolou no passado, como a galera vivia e as aventuras épicas que moldaram tudo até hoje. É tipo viajar no tempo sem sair do lugar!' where id = '2ccce7f5-b359-41be-8828-142e6ca8b04d';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-historia.jpg' where id = '2ccce7f5-b359-41be-8828-142e6ca8b04d';

---

Geografia:
update disciplina set descricao = 'Sabe onde as grandes batalhas aconteceram ou onde nasceram as civilizações mais antigas? A Geografia é o mapa dessas intrigas! Explore os cenários, entenda como o espaço influencia a vida e desvende os segredos do nosso planeta. Prepare-se para desbravar continentes e mares!' where id = '0b5c2036-c72f-4ec8-a888-4caef8d05b3a';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-geografia.jpg' where id = '0b5c2036-c72f-4ec8-a888-4caef8d05b3a';
---

Artes:
update disciplina set descricao = 'Já parou pra pensar que desde as cavernas até o seu artista favorito no Spotify, a galera se expressa? Artes é sua licença pra soltar a imaginação, criar mundos com cores, sons e movimentos. Prepare-se para virar um mestre da expressão e deixar sua marca!' where id = '20fab861-a879-4801-a7ca-e2002692671b';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-artes.jpg' where id = '20fab861-a879-4801-a7ca-e2002692671b';
---

Português:
update disciplina set descricao = 'Sabe o poder das palavras? Com o Português, você não só entende o que lê e ouve, mas também vira um ninja da comunicação! Desvende os segredos da língua, crie textos incríveis e conquiste seus objetivos. Sua voz é sua maior arma, use-a!' where id = '36af976f-b6ba-4b28-ba9a-7a336bcebe0c';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-portugues.jpg' where id = '36af976f-b6ba-4b28-ba9a-7a336bcebe0c';

---

Redação:
update disciplina set descricao = 'Pensou que só ler e escrever era o suficiente? Em Redação, você vira o arquiteto das ideias! É o treino para organizar seus pensamentos, construir argumentos imbatíveis e expressar suas opiniões de um jeito que todo mundo presta atenção. Prepare-se para ter voz ativa e impactar!' where id = '7f33cc71-51ea-41df-a779-c675eb453b43';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-redacao.jpg' where id = '7f33cc71-51ea-41df-a779-c675eb453b43';

---

Inglês:
update disciplina set descricao = 'Quer viajar o mundo, assistir suas séries favoritas sem legenda ou jogar online com gringos? O Inglês é o seu passaporte para o universo! Desbloqueie novas culturas, faça amigos em qualquer lugar e descubra que se comunicar em inglês é mais fácil e divertido do que você imagina. Let`s go!' where id = 'cb76b98e-b2f6-42fd-a247-690d02bef21a';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-ingles.jpg' where id = 'cb76b98e-b2f6-42fd-a247-690d02bef21a';
---

-- Inclusão de novas disciplinas
SELECT * from disciplina d ;
insert into disciplina (id, nome, id_escola) values (generate_uuid(), 'Biologia', '12c8d180-5fe7-47df-a056-f19b56cac966');
insert into disciplina (id, nome, id_escola) values (generate_uuid(), 'Sociologia', '12c8d180-5fe7-47df-a056-f19b56cac966');
insert into disciplina (id, nome, id_escola) values (generate_uuid(), 'Filosofia', '12c8d180-5fe7-47df-a056-f19b56cac966');

Biologia:
update disciplina set descricao = 'Seu corpo é uma máquina surreal e o planeta um ecossistema gigante cheio de vida! Em Biologia, você vai desvendar os mistérios da natureza, entender como as plantas respiram, os animais se comportam e como a gente funciona. Prepare-se para se surpreender com o ciclo da vida!' where id = 'd4d53490-dfb4-1ff8-f984-999dc0537511';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-biologia.jpg' where id = 'd4d53490-dfb4-1ff8-f984-999dc0537511';

---

Sociologia:
update disciplina set descricao = 'Por que as pessoas se juntam em grupos? Como a internet mudou o nosso jeito de viver? Em Sociologia, você vai desvendar os mistérios das relações humanas, entender como a sociedade funciona e descobrir seu papel nesse tabuleiro gigante. Prepare-se para analisar o mundo ao seu redor!' where id = '3c700076-5780-a312-f6c8-62278a6283f3';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-sociologia.jpg' where id = '3c700076-5780-a312-f6c8-62278a6283f3';
---

Filosofia:
update disciplina set descricao = 'Já se perguntou "Por quê?" para tudo? O que é a felicidade? Qual o sentido da vida? Em Filosofia, você não recebe respostas prontas, mas sim as ferramentas para pensar por si mesmo! Embarque numa jornada de questionamentos, amplie sua mente e descubra novas formas de ver o mundo. Prepare-se para uma aventura cerebral!' where id = 'bef8a6f6-43ec-977e-37cd-607f958d80b6';

update disciplina set imagem = 'https://hssj.dev.br/wp-content/uploads/2025/06/duck-tales-filosofia.jpg' where id = 'bef8a6f6-43ec-977e-37cd-607f958d80b6';

/********************************************************/
-- Associação de novos professores para ministrar as novas disciplinas
select * from escola e ; -- 12c8d180-5fe7-47df-a056-f19b56cac966
select * from pessoa p ;
insert into pessoa (id, nome, matricula, senha, vinculo, ativo, id_escola)
values (generate_uuid(), 'Victor Damasceno', 'P0010', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 'PROFESSOR', true,'12c8d180-5fe7-47df-a056-f19b56cac966');
insert into pessoa (id, nome, matricula, senha, vinculo, ativo, id_escola)
values (generate_uuid(), 'Gláucia Figueiredo', 'P0011', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 'PROFESSOR', true, '12c8d180-5fe7-47df-a056-f19b56cac966');
insert into pessoa (id, nome, matricula, senha, vinculo, ativo, id_escola)
values (generate_uuid(), 'Roberto Silva', 'P0012', 'sha256$W7AnBYSa26vjksei$ef66b3021af926eee24eb9409ac8d7bf8b10a2d725707aab5e5cca4843092c86', 'PROFESSOR', true, '12c8d180-5fe7-47df-a056-f19b56cac966');

select * from professor_turma pt ;
select * from turma;
-- Turma A - c4804698-ce2d-40bb-ba78-93486cf6aaf7
-- Turma B - 862818d9-ca05-d01c-d81b-f69109ed5c29

-- Alocando os professores que faltam na turma A
insert into professor_turma (id, id_pessoa, id_turma) values (generate_uuid(), 'e2956892-1605-a4d2-99f7-513780c192ae','c4804698-ce2d-40bb-ba78-93486cf6aaf7');
insert into professor_turma (id, id_pessoa, id_turma) values (generate_uuid(), '72cd23bd-aa1a-7dc3-c6a7-93c9d39d267b','c4804698-ce2d-40bb-ba78-93486cf6aaf7');
insert into professor_turma (id, id_pessoa, id_turma) values (generate_uuid(), 'e2e69644-4cc6-d6d8-f897-f6c6615016f6','c4804698-ce2d-40bb-ba78-93486cf6aaf7');

-- Alocando todos os professores na turma B
insert into professor_turma (id, id_pessoa, id_turma)
	select
	generate_uuid(),
	id_pessoa,
	'862818d9-ca05-d01c-d81b-f69109ed5c29'
	from professor_turma 
	where 
	id_turma = 'c4804698-ce2d-40bb-ba78-93486cf6aaf7';
	

-- Alocando os professores novos nas suas disciplinas
select * from professor_disciplina pd ;
select * from disciplina d ;

insert into professor_disciplina (id, id_pessoa, id_disciplina) values (generate_uuid(),'e2956892-1605-a4d2-99f7-513780c192ae','d4d53490-dfb4-1ff8-f984-999dc0537511');
insert into professor_disciplina (id, id_pessoa, id_disciplina) values (generate_uuid(),'72cd23bd-aa1a-7dc3-c6a7-93c9d39d267b','3c700076-5780-a312-f6c8-62278a6283f3');
insert into professor_disciplina (id, id_pessoa, id_disciplina) values (generate_uuid(),'e2e69644-4cc6-d6d8-f897-f6c6615016f6','bef8a6f6-43ec-977e-37cd-607f958d80b6');
