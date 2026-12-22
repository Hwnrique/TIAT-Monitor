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

* IP da máquina
* Hostname
* Memória RAM e seu consumo
* Memória em Disco
* Informações sobre seu sistema

O próximo passo segue com a criação de uma API em PhP para a comunicação com o servidor da empresa.
Utlizando o MariaDB como banco de dados principal.
Além de tornar o ITAgent com coleta de dados automática, rodando individualmente em cada máquina.