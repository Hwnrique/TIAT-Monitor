# Monitoramento de Infraestrutura de TI

> Sistema de monitoramento e checagem de máquinas de uma empresa.
> Feito para auxiliar a equipe de Suporte de TI.

## Parte 1 - Criação do ITAgent

Para podermos criar um sistema/dashboard que exibe os computadores e suas informações
precisamos de um pequeno programa que nos consiga as informações e nos envie ao servidor.
Foi daí que surgiu a ideia do ITAgent.

### E como ele funciona?

Atualmente o ITAgent, ainda em desenvolvimento, coleta as informações através de um comando enviado
pelo terminal, dentro do código fonte do projeto:

  ```bash
dotnet run
```
Sendo ele o comando padrão para projetos em C#.

E com isso, ele nos coleta informações como:

* Criação de um ID próprio para cada máquina
* IP da máquina
* Hostname
* Memória RAM e seu consumo
* Memória em Disco
* Informações sobre seu sistema
* Status da CPU e seu consumo
* Informações sobre a Rede

## Parte 2 - Implementando o Docker ao Projeto

Tomei a decisão de usar PhP com Apache no backend para melhor comunicação com o servidor interno da empresa.
Com isso, implemento o Docker para melhorar o processo de desenvolvimento.
Atualmente eu programo o sistema em 3 máquinas diferentes.

* Meu computador pessoal
* Computador 01 do setor de Suporte
* Computador 03 do setor de Suporte

Aproveitando tudo isso para aperfeiçar conhecimentos em Docker e versionamento de código.

### Configurando o ambiente Docker

Após ter o repositório clonado e acessar a pasta TIAT-Monitor/, rode o comando:

```bash
docker compose build
```
Para construir a imagem do Docker. Ele irá ler o docker-compose.yml, localizar o Dockerfile e baixar a 
imagem PhP junto com o Apache.

Após isso, basta executar o ambiente em segundo plano:

```bash
docker compose up -d
```

E verificar se está funcionando corretamente:

```bash
docker compose ps
```

E pronto, terá acesso ao ambiente Docker conigurado para dar continuidade ao desenvolvimento.
Essa é a magia do Docker.

## Parte 3 - Criação do Backend

Com a criação do backend foi necessário algumas modificações nos seguintes arquivos:

- Dockerfile
- docker-compose.yml

Para deixar a pasta backend em total sintonia com o docker, sem a necessidade de atualizações manuais.

O backend segue em desenvolvimento numa branch separada.