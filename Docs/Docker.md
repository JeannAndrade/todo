# Todo List em containers

O Compose sobe um MariaDB, aplica as migrations, inicia a API e serve o site estático em Nginx. Abra o site em `http://localhost:8081`; ele chama a API em `http://localhost:5003`. O MariaDB não publica porta no host.

## Iniciar

Copie `.env.example` para `.env` e defina senhas próprias. Depois execute na raiz do repositório:

```sh
docker compose up --build -d
```

O serviço `migrations` executa o bundle de migrations gerado no Dockerfile. A API só inicia depois que o banco estiver saudável e as migrations terminarem com sucesso. O site só inicia depois que a API estiver saudável. Os dados do MariaDB e os logs da API ficam em volumes Docker.

Para acompanhar os serviços:

```sh
docker compose ps
docker compose logs -f api
docker compose logs -f site
```

Para encerrar os containers, mantendo os dados:

```sh
docker compose down
```

Para remover também os dados persistidos, execute `docker compose down --volumes`.

As portas do site e da API ficam vinculadas a `127.0.0.1`, para acesso apenas a partir do próprio computador. Para acessar a aplicação de outro computador, ajuste o endereço publicado e a URL configurada no site.
