# Sobre o uso do MariaDb

Este documento descreve o banco **local de desenvolvimento** (usado com `dotnet run`, porta 3308).
Para subir o sistema inteiro em containers, veja [Docker.md](Docker.md); o compose tem o seu próprio banco, que não publica porta.

## Como criar o container local

O container do MariaDb deve ser criado adicionando as variáveis de ambiente que criarão o banco de dados e o usuário transacional.
O diretório de dados da imagem é `/var/lib/mysql`; é nele que o volume precisa ser montado.

```bash
docker run --name todo-local \
  -e MARIADB_ROOT_PASSWORD=$TODO_DB_ROOT \
  -e MARIADB_DATABASE=$TODO_DB_NAME \
  -e MARIADB_USER=$TODO_DB_USER \
  -e MARIADB_PASSWORD=$TODO_DB_PASS \
  -p 3308:3306 \
  -v todo-db-data:/var/lib/mysql \
  -d mariadb:12.3.3
```

Criado o banco já com o usuário, já é possível atualizar o banco com o Migration.

## Verificando banco via docker

```bash
docker exec -it todo-local mariadb -u$TODO_DB_USER -p$TODO_DB_PASS $TODO_DB_NAME
```

## Para exibir o resultado

Para ver as tabelas criadas:

`SHOW TABLES;`

Para ver as colunas de uma tabela:

`DESCRIBE MinhaTabela;`
