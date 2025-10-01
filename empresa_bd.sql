CREATE DATABASE empresa_db;
USE empresa_db;

CREATE TABLE empresa(
id_emp INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
razaoSocial_emp VARCHAR(50) NOT NULL,
nomeFantasia_emp VARCHAR(100) NOT NULL,
cnpj_emp VARCHAR(14) NOT NULL UNIQUE,
inscricaoEstadual_emp VARCHAR(50) NULL,
telefone_emp VARCHAR(20) NOT NULL,
email_emp VARCHAR(50) NOT NULL,
cidade_emp VARCHAR(50) NOT NULL,
estado_emp VARCHAR(50) NOT NULL,
cep_emp VARCHAR(50) NOT NULL,
dataCadastro_emp DATETIME
);

INSERT INTO empresa (razaoSocial_emp, nomeFantasia_emp, cnpj_emp, inscricaoEstadual_emp, telefone_emp, email_emp, cidade_emp, estado_emp, cep_emp, dataCadastro_emp) VALUES
('Alfa Comércio LTDA', 'Alfa', '11111111000101', 'IS123456', '(11) 99999-1111', 'alfa@comercio.com', 'São Paulo', 'SP', '01001-000', NOW()),
('Beta Serviços ME', 'BetaServ', '22222222000102', 'IS234567', '(21) 98888-2222', 'contato@betaserv.com', 'Rio de Janeiro', 'RJ', '20020-000', NOW()),
('Gama Indústria SA', 'Gama', '33333333000103', 'IS345678', '(31) 97777-3333', 'gama@industria.com', 'Belo Horizonte', 'MG', '30130-000', NOW()),
('Delta Solutions EPP', 'DeltaSol', '44444444000104', 'IS456789', '(41) 96666-4444', 'delta@solutions.com', 'Curitiba', 'PR', '80040-000', NOW());

SELECT * from empresa;