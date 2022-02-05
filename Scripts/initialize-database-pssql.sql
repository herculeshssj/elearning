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


-- Atributos
INSERT INTO public.atributo (id, nome) VALUES('5523aac1-7265-4760-ecd2-c1a5754a69a8', 'PONTUACAO_GERAL_ALUNO');

INSERT INTO public.pessoa_atributo
(id, id_atributo, id_pessoa, valor_atributo)
VALUES('cc0d7cac-f0bd-6260-e752-c9c912b98c2d', '5523aac1-7265-4760-ecd2-c1a5754a69a8', '6b55f280-707e-4073-ac22-05fc4cc8b1c2', '0');
INSERT INTO public.pessoa_atributo
(id, id_atributo, id_pessoa, valor_atributo)
VALUES('bccb524b-8d3d-f934-7c11-6269922860e3', '5523aac1-7265-4760-ecd2-c1a5754a69a8', 'dce14522-4789-4aa4-acce-f0028fa564fc', '0');
INSERT INTO public.pessoa_atributo
(id, id_atributo, id_pessoa, valor_atributo)
VALUES('84fedd69-d63c-09ca-4781-512d16809120', '5523aac1-7265-4760-ecd2-c1a5754a69a8', 'd0873b7d-c866-4989-a603-24efa5e4c849', '0');
INSERT INTO public.pessoa_atributo
(id, id_atributo, id_pessoa, valor_atributo)
VALUES('82a4207f-6d7f-69f6-f5ce-b8a5458a0ff2', '5523aac1-7265-4760-ecd2-c1a5754a69a8', '04b5c085-bca6-4fd5-afda-8a184af91acf', '0');
INSERT INTO public.pessoa_atributo
(id, id_atributo, id_pessoa, valor_atributo)
VALUES('38573d26-dbf1-042b-79cf-fa6fe676b485', '5523aac1-7265-4760-ecd2-c1a5754a69a8', '730e47ac-8283-4c68-9375-8e87e3ec787d', '0');
INSERT INTO public.pessoa_atributo
(id, id_atributo, id_pessoa, valor_atributo)
VALUES('60918581-74a5-536d-f008-fb92a9fec8ab', '5523aac1-7265-4760-ecd2-c1a5754a69a8', 'b6edb9d7-57e7-494a-a8e2-d5432f989675', '0');


/* 2022-01-12 */

INSERT INTO public.atributo
(id, nome)
VALUES('9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'PONTUACAO_DESAFIO');

INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc7', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 1', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 1');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('d4c60497-c0e9-c515-32a4-69dce1592e4a', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 2', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 2');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('11ff6285-c306-9289-f800-2bc3a3d9f0c6', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 3', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 3');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('2a5beaf2-a7cc-db9f-1dff-c2f278daadff', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 4', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 4');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('b5777736-3909-d086-963b-abff5c5894e2', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 5', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 5');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('029a5094-8075-7faa-be8b-82f0f31b5dd6', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 1', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 1');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('28c381c3-6578-0276-48f0-5a2c1231648c', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 2', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 2');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('f23ecd9d-3d2b-c105-515d-3f85a410d949', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 3', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 3');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('5996ca79-78a7-d41a-97cd-edb5f0917b2c', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 4', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 4');
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo)
VALUES('b5fccf18-a501-984a-ec1e-ac240b9a65ee', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, '16062888-c923-425b-9aa2-6093474ea9e6', 'Descrição do desafio de matemática 5', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de matemática 5');

INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c6d', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc7', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('c767aa27-0376-a259-b967-a052daa69784', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'd4c60497-c0e9-c515-32a4-69dce1592e4a', '500');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b94a717f-c2b2-f533-71e2-72550843510e', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '11ff6285-c306-9289-f800-2bc3a3d9f0c6', '200');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('7da792e7-2415-93ca-4e88-f02f2a86a4d1', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '2a5beaf2-a7cc-db9f-1dff-c2f278daadff', '300');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('ee7520ea-2404-a85e-76d8-9e39e230868e', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'b5777736-3909-d086-963b-abff5c5894e2', '400');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('d402a72b-9df5-c77a-2785-ef35a166632b', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '029a5094-8075-7faa-be8b-82f0f31b5dd6', '400');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('9496943c-e007-3ed7-36a3-a244e54cb82b', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '28c381c3-6578-0276-48f0-5a2c1231648c', '200');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('417bb72c-6e4e-d4eb-c764-57bd2a2b15c8', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'f23ecd9d-3d2b-c105-515d-3f85a410d949', '600');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('184aeea9-93ac-d709-07c2-feeb651be2dc', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', '5996ca79-78a7-d41a-97cd-edb5f0917b2c', '800');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('fddc9031-c681-194d-623f-5425d2005bbb', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'b5fccf18-a501-984a-ec1e-ac240b9a65ee', '1000');


/* 2022-02-05 */
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc8', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 6', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 6', NULL, NULL);
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc9', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 7', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 7', NULL, NULL);
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548cca', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 8', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 8', NULL, NULL);
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548ccb', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 9', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 9', NULL, NULL);
INSERT INTO public.desafio
(id, id_pessoa, status_desafio, id_disciplina, descricao, id_turma, titulo, data_expiracao, url)
VALUES('ed6aeb8a-3bb7-2c35-5e00-49cbf1548ccc', 'dce14522-4789-4aa4-acce-f0028fa564fc', 1, 'fc60557c-0422-42d9-a770-7c870e760ad9', 'Descrição do desafio de português 10', '0ff65288-eadf-4ef1-858e-012d8d2f3d32', 'Desafio de português 10', NULL, NULL);

INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c63', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc8', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c6f', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548cc9', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c70', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548cca', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c71', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548ccb', '100');
INSERT INTO public.desafio_atributo
(id, id_atributo, id_desafio, valor_atributo)
VALUES('b104e311-6b29-9f98-f882-f4870f129c72', '9b4cf85f-4bba-7590-5481-b973ef1e6e5b', 'ed6aeb8a-3bb7-2c35-5e00-49cbf1548ccc', '100');



