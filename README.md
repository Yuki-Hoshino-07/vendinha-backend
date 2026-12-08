# Vendinha

Cadastro de clientes e controle de compras fiadas em C#, com uma interface Windows Forms, API ASP.NET Core 8 e SQLite.

## Executar no Visual Studio

É necessário ter o Visual Studio com as cargas de trabalho **Desenvolvimento para ASP.NET e Web** e **Desenvolvimento para desktop com .NET**, além do SDK e runtime do .NET 8.

1. Abra `Vendinha.sln`.
2. Aguarde a restauração dos pacotes NuGet.
3. Selecione `Vendinha.Api` como projeto de inicialização.
4. Execute a API com **Ctrl+F5** e mantenha-a aberta.
5. No Gerenciador de Soluções, clique com o botão direito em `Vendinha.WinForms` e escolha **Definir como Projeto de Inicialização**.
6. Execute com **F5**. A janela de clientes será aberta.

A API precisa estar em execução em `http://localhost:5080` enquanto as janelas são usadas. Se abrir a janela antes da API, inicie a API e clique em **Buscar**. A primeira restauração dos pacotes precisa de internet.

O Swagger continua disponível em `http://localhost:5080/swagger` para testar a API diretamente.

Também é possível executar pelo terminal, na pasta da solução:

```sh
dotnet run --project Vendinha.Api --launch-profile Vendinha.Api
```

Em outro terminal, abra as janelas:

```sh
dotnet run --project Vendinha.WinForms
```

## Janelas

- **Clientes:** preencha os campos e clique em Salvar para cadastrar. Selecione uma linha para editar ou excluir. Novo / Limpar prepara outro cadastro. Buscar filtra pelo nome; Anterior e Próxima mudam a página.
- **Dívidas:** selecione um cliente e clique em Ver dívidas. Informe o valor para adicionar uma dívida. Selecione uma dívida aberta e clique em Registrar pagamento. Ao fechar, o saldo do cliente é atualizado na lista.

## Banco de dados

O arquivo `vendinha.db` é criado automaticamente na pasta `Vendinha.Api` ao executar pelo perfil do projeto. Não é preciso instalar um servidor de banco.

O script de criação está em [database/schema.sql](database/schema.sql) e é executado pela aplicação na inicialização. A conexão pode ser alterada em `Vendinha.Api/appsettings.json`.

## Organização

`Vendinha.WinForms` contém as janelas e `VendinhaApi.cs`, que faz as chamadas HTTP. Os arquivos `.Designer.cs` definem os controles e os arquivos dos formulários contêm os eventos dos botões.

Em `Vendinha.Api`:

- `Controllers`: rotas e respostas HTTP.
- `Negocio`: validações e regras de clientes e dívidas.
- `Dados`: conexões, comandos SQL parametrizados e transações.
- `Models`: classes Cliente e Divida.
- `Dtos`: dados de entrada e saída da API.

## Regras principais

O CPF deve ser válido e único. Cada cliente pode ter apenas uma dívida em aberto. Ao pagar, a dívida permanece no histórico e deixa de fazer parte do total devido.

A listagem permite buscar parte do nome, traz dez clientes por página e ordena pelo maior valor em aberto. A idade é calculada pela data de nascimento. Excluir um cliente também exclui suas dívidas.

## Documentação

- [Rotas, exemplos e regras da API](docs/API.md)
- [Roteiro de verificação](docs/VERIFICACAO.md)
- [Exemplos de requisições HTTP](requisicoes.http)


### Leonardo Portaluppi Ferreira - 2034186

### Luana Portellinha Marino - 2034925
