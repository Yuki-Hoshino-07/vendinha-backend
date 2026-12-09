# Vendinha

Cadastro de clientes e compras fiadas em C#, Windows Forms, ASP.NET Core e SQLite.

## Executar

Abra `Vendinha.sln` no Visual Studio, defina `Vendinha.WinForms` como projeto de inicialização e pressione **F5**.

São necessários o SDK/runtime .NET 8 e as cargas **Desenvolvimento para desktop com .NET** e **Desenvolvimento para ASP.NET e Web**.

A janela não depende da API aberta. À esquerda ficam os clientes; selecionar uma linha mostra os dados e as dívidas à direita. **Novo / Limpar** prepara outro cadastro. Marque o calendário e escolha o nascimento. **Salvar** cadastra ou altera; os erros aparecem juntos. **Buscar**, **Anterior** e **Próxima** controlam a lista.

Com um cliente selecionado, informe o valor e clique em **Adicionar dívida**. Para pagar, selecione uma dívida aberta e use **Registrar pagamento**. O histórico é mantido. Excluir um cliente remove também suas dívidas.

## Arquivos C#

| Arquivo | Função |
| --- | --- |
| `Vendinha/Models/Cliente.cs` | Cliente, atributos de validação e idade. |
| `Vendinha/Models/Divida.cs` | Dados da dívida. |
| `Vendinha/Dados/BancoDados.cs` | Conexões e operações SQL. |
| `Vendinha/Negocio/VendinhaNegocio.cs` | Regras e validação conjunta. |
| `Vendinha.Api/Controllers/ClientesController.cs` | Rotas de clientes e suas dívidas. |
| `Vendinha.Api/Program.cs` | Inicialização da API. |
| `Vendinha.WinForms/Program.cs` | Inicialização do aplicativo. |
| `Vendinha.WinForms/VendinhaForm.Designer.cs` | Montagem dos controles. |
| `Vendinha.WinForms/VendinhaForm.cs` | Eventos e operações da janela única. |


O banco padrão continua em `Vendinha.Api/vendinha.db`.

Para usar somente a API, execute `Vendinha.Api` e abra `http://localhost:5080/swagger`.

- [Rotas e regras](docs/API.md)
- [Requisições de exemplo](requisicoes.http)

### Leonardo Portaluppi Ferreira - 2034186

### Luana Portellinha Marino - 2034925
