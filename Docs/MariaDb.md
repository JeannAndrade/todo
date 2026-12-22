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

## Acessando pelo terminal, sem alterar nada

Na pasta do Compose (onde está o `.env`):

`docker compose exec db sh -c 'mariadb -u"$MARIADB_USER" -p"$MARIADB_PASSWORD" "$MARIADB_DATABASE"'`

As aspas simples fazem as variáveis serem lidas **dentro do container**, então você não precisa digitar a senha.

Para entrar como root:

`docker compose exec db sh -c 'mariadb -uroot -p"$MARIADB_ROOT_PASSWORD"'`

## Acessando por um cliente gráfico (DBeaver, extensão do VS Code etc.)

Crie um arquivo `compose.debug.yaml` ao lado do principal:

```yaml
services:
  db:
    networks: [data, dbaccess]
    ports:
      - "127.0.0.1:3307:3306"

networks:
  dbaccess: {}
```

A rede extra é necessária porque só adicionar `ports` não basta quando o container está apenas em uma rede interna.

Suba o banco com os dois arquivos (ajuste `compose.yaml` se o seu tiver outro nome):

```bash
docker compose -f compose.yaml -f compose.debug.yaml up -d db
```

Depois conecte com:

| Campo | Valor |
| --- | --- |
| Host | `127.0.0.1` |
| Porta | `3307` |
| Banco | valor de `TODO_DB_NAME` |
| Usuário | valor de `TODO_DB_USER` |
| Senha | valor de `TODO_DB_PASS` |

Quando terminar, feche o acesso recriando o container só com o arquivo principal:

```bash
docker compose up -d db
```

O `db` é recriado nas duas operações, então a API perde a conexão por alguns segundos. Os dados continuam no volume `db-data`.

Usei a porta 3307 para não conflitar com um MariaDB ou MySQL local, e o `127.0.0.1` impede que o banco fique exposto para a sua rede.

## Para exibir o resultado

Para ver as tabelas criadas:

`SHOW TABLES;`

Para ver as colunas de uma tabela:

`DESCRIBE MinhaTabela;`
