# 📄 README.md: Estrutura do Projeto e Arquitetura



Este documento explica a arquitetura de pastas do projeto, definindo a responsabilidade de cada diretório. A estrutura segue o padrão de Separação de Preocupações (Separation of Concerns), comum em aplicações Web API modernas.

# 🖼️ Estrutura de Pastas
Para referência visual, a estrutura inicial do projeto é a seguinte:

![Estrutura de Pastas da Web API](/imagens/arquitetura-imagem.png)

# 📁 Responsabilidade de Cada Pasta/Arquivo

## Pasta/Arquivo	Responsabilidade e Lógica

### Controllers	Contém classes que lidam com as requisições HTTP (endpoints). São a porta de entrada da API, responsáveis por receber dados, chamar a lógica de negócios e retornar a resposta adequada.

### DTOs	(Data Transfer Objects) Contém classes usadas para transferir dados entre as camadas da aplicação, especialmente entre o Controller e o cliente (requisição/resposta). Ajuda a controlar quais dados são expostos.

### Data	Abriga classes e configurações relacionadas à persistência de dados, como Contextos de Banco de Dados (ex: DbContext no Entity Framework) e configurações de conexão. É a camada de acesso ao banco.

### Models	Contém as classes que representam as entidades centrais do domínio do projeto (ex: Task, User). Estas classes definem a estrutura de dados e as regras de negócio intrínsecas.

### Properties	Contém metadados e arquivos de configuração específicos do ambiente de desenvolvimento (como arquivos launchSettings.json). Geralmente não é alterado manualmente.

### Program.cs	Ponto de entrada da aplicação. É responsável por inicializar o Host da aplicação, configurar serviços (DI - Injeção de Dependência) e a pipeline de processamento de requisições.

### appsettings.json	Arquivo de configuração da aplicação. Armazena strings de conexão com banco de dados, chaves de API, configurações de logging e outras variáveis de ambiente.

### TaskApi.csproj	Arquivo de projeto do C#/.NET. Define quais pacotes (NuGet) o projeto usa e as configurações de compilação.