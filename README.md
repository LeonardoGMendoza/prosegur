# ProsegurMonitor - Sistema de Monitoramento de Segurança

Este projeto foi desenvolvido para demonstrar competências técnicas avançadas durante o processo seletivo da Prosegur.

## Tecnologias Utilizadas
- **ASP.NET Core 10**: Framework web de alta performance.
- **RabbitMQ**: Sistema de mensageria para processamento assíncrono de alertas (Arquitetura orientada a eventos).
- **Docker**: Containerização do RabbitMQ e ambiente de desenvolvimento.
- **Clean Architecture**: Separação de responsabilidades em camadas (Domain, Application, Infrastructure, API).
- **MediatR**: Implementação do padrão Mediator e CQRS para desacoplamento.

## Estrutura do Projeto
- **ProsegurMonitor.Domain**: Contém as entidades de negócio (ex: `SecurityAlert`).
- **ProsegurMonitor.Application**: Contém as interfaces, comandos e handlers de MediatR.
- **ProsegurMonitor.Infrastructure**: Implementação do cliente RabbitMQ.
- **ProsegurMonitor.API**: Interface REST para recebimento de alertas.

## Como Executar
1. Certifique-se de ter o Docker Desktop instalado.
2. No diretório raiz, suba o RabbitMQ:
   ```bash
   docker-compose up -d
   ```
3. Execute a API:
   ```bash
   dotnet run --project ProsegurMonitor.API
   ```
4. Acesse o Swagger para testar o envio de alertas:
   `https://localhost:7111/swagger` (verifique a porta no console).

## Cenário de Uso (Entrevista)
"Neste projeto, simulei um gateway de segurança da Prosegur. Quando um dispositivo (como um sensor de alarme) envia um alerta via API, a aplicação valida o alerta e o publica em uma fila RabbitMQ. Isso garante que, mesmo em picos de eventos, nenhum alerta de segurança seja perdido e possa ser processado por outros serviços (como central de monitoramento ou acionamento policial) de forma escalável."
