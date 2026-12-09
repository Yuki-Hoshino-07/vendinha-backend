using System.ComponentModel.DataAnnotations;
using Microsoft.Data.Sqlite;
using Vendinha.Dados;
using Vendinha.Models;

namespace Vendinha.Negocio
{
    public class VendinhaNegocio
    {
        private readonly BancoDados _dados;

        public VendinhaNegocio(BancoDados dados)
        {
            _dados = dados;
        }

        public List<Cliente>? Listar(string? nome, int pagina, out int total)
        {
            total = 0;
            if (pagina < 1 || pagina > 214748364)
                return null;
            return _dados.ListarClientes(nome?.Trim() ?? "", pagina, out total);
        }

        public Cliente? Obter(int id)
        {
            return _dados.ObterCliente(id);
        }

        public Cliente? Salvar(Cliente cliente, out List<ValidationResult> erros, int id = 0)
        {
            if (!Validar(cliente, out erros, id))
                return null;
            cliente.Id = id;
            cliente.DataNascimento = cliente.DataNascimento.Date;
            cliente.NomeCompleto = cliente.NomeCompleto.Trim();
            try
            {
                if (!_dados.SalvarCliente(cliente))
                {
                    erros.Add(new ValidationResult("Cliente não encontrado."));
                    return null;
                }
            }
            catch (SqliteException erro)
            {
                if (erro.SqliteExtendedErrorCode != 2067)
                    throw;
                erros.Add(new ValidationResult("Já existe um cliente com este CPF.", new[] { "Cpf" }));
                return null;
            }
            return Obter(cliente.Id);
        }

        public bool Excluir(int id)
        {
            return _dados.ExcluirCliente(id);
        }

        public bool Validar(Cliente cliente, out List<ValidationResult> erros, int id = 0)
        {
            cliente.Cpf = cliente.Cpf?.Trim() ?? "";
            cliente.Email = string.IsNullOrWhiteSpace(cliente.Email) ? null : cliente.Email.Trim();
            erros = new List<ValidationResult>();
            // Reúne os erros dos campos antes de salvar.
            Validator.TryValidateObject(cliente, new ValidationContext(cliente), erros, true);
            bool formatoCpfValido = !erros.Any(e => e.MemberNames.Contains("Cpf"));
            if (formatoCpfValido)
            {
                cliente.Cpf = cliente.Cpf.Replace(".", "").Replace("-", "");
                if (!DigitosCpfValidos(cliente.Cpf))
                    erros.Add(new ValidationResult("Informe um CPF válido.", new[] { "Cpf" }));
                else if (_dados.ExisteCpf(cliente.Cpf, id))
                    erros.Add(new ValidationResult("Já existe um cliente com este CPF.", new[] { "Cpf" }));
            }
            if (cliente.DataNascimento.Date == DateTime.MinValue || cliente.DataNascimento.Date > DateTime.Today)
                erros.Add(new ValidationResult("Informe um nascimento válido (dia/mês/ano), que não esteja no futuro.", new[] { "DataNascimento" }));
            return erros.Count == 0;
        }

        private static bool DigitosCpfValidos(string cpf)
        {
            if (!cpf.Any(n => n != cpf[0]))
                return false;
            // Confere os dois dígitos verificadores do CPF.
            for (int tamanho = 9; tamanho <= 10; tamanho++)
            {
                int soma = 0;
                for (int i = 0; i < tamanho; i++)
                    soma += (cpf[i] - '0') * (tamanho + 1 - i);
                int resto = soma % 11;
                if (cpf[tamanho] - '0' != (resto < 2 ? 0 : 11 - resto))
                    return false;
            }
            return true;
        }
        public List<Divida>? ListarDividas(int clienteId)
        {
            if (_dados.ObterCliente(clienteId) == null)
                return null;
            return _dados.ListarDividas(clienteId);
        }

        public Divida? CriarDivida(int clienteId, decimal valor, out List<ValidationResult> erros)
        {
            erros = new List<ValidationResult>();
            if (valor < 0.01m || valor > 999999999.99m)
                erros.Add(new ValidationResult("O valor deve estar entre 0,01 e 999.999.999,99.", new[] { "Valor" }));
            if (decimal.Round(valor, 2) != valor)
                erros.Add(new ValidationResult("O valor deve ter no máximo duas casas decimais.", new[] { "Valor" }));
            if (_dados.ObterCliente(clienteId) == null)
                erros.Add(new ValidationResult("Cliente não encontrado.", new[] { "ClienteId" }));
            if (_dados.ExisteDividaAberta(clienteId))
                erros.Add(new ValidationResult("Este cliente já possui uma dívida em aberto.", new[] { "ClienteId" }));
            if (erros.Count > 0)
                return null;
            var divida = new Divida
            {
                ClienteId = clienteId, Valor = valor,
                DataCriacao = DateTime.UtcNow
            };
            try
            {
                _dados.InserirDivida(divida);
            }
            catch (SqliteException erro)
            {
                if (erro.SqliteExtendedErrorCode == 2067)
                    erros.Add(new ValidationResult("Este cliente já possui uma dívida em aberto."));
                else if (erro.SqliteExtendedErrorCode == 787)
                    erros.Add(new ValidationResult("Cliente não encontrado."));
                else
                    throw;
                return null;
            }
            return divida;
        }

        public Divida? PagarDivida(int clienteId, int dividaId)
        {
            return _dados.RegistrarPagamento(clienteId, dividaId, DateTime.UtcNow);
        }
    }
}
