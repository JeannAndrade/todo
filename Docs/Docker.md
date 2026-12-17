# Todo List em containers

O Compose sobe um MariaDB, aplica as migrations, inicia a API e serve o site estático em Nginx. Abra o site em `http://localhost:5001`. O navegador acessa a API pelo próprio site, e o Nginx encaminha essas requisições para a API na rede interna do Compose. Apenas o site publica uma porta no host; a API e o MariaDB não publicam portas.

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

A porta do site fica vinculada a `127.0.0.1`, para acesso apenas a partir do próprio computador. Para acessar a aplicação de outro computador, ajuste o endereço publicado no serviço `site`.
