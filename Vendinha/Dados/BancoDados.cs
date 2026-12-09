using Microsoft.Data.Sqlite;
using Vendinha.Models;

namespace Vendinha.Dados
{
    public class BancoDados
    {
        private const string ConsultaClientes = @"
            SELECT c.Id, c.NomeCompleto, c.Cpf, c.DataNascimento, c.Email,
                COALESCE((SELECT SUM(d.ValorCentavos) FROM Dividas d
                    WHERE d.ClienteId = c.Id AND d.Paga = 0), 0) AS TotalCentavos
            FROM Clientes c";

        private const string ConsultaDividas = @"SELECT Id, ClienteId, ValorCentavos, Paga,
            DataCriacao, DataPagamento FROM Dividas";

        private readonly string _connectionString;

        public BancoDados(string? connectionString = null)
        {
            string bancoLocal = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
                "../../../../Vendinha.Api/vendinha.db"));
            var configuracao = new SqliteConnectionStringBuilder(connectionString ?? "Data Source=" + bancoLocal);
            configuracao.ForeignKeys = true;
            _connectionString = configuracao.ToString();
        }

        public SqliteConnection CriarConexao()
        {
            return new SqliteConnection(_connectionString);
        }

        public void CriarTabelas()
        {
            string caminho = Path.Combine(AppContext.BaseDirectory, "database", "schema.sql");
            string sql = File.ReadAllText(caminho);
            using var connection = CriarConexao();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                using var command = new SqliteCommand(sql, connection, transaction);
                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        public List<Cliente> ListarClientes(string nome, int pagina, out int totalClientes)
        {
            using var connection = CriarConexao();
            connection.Open();
            using var transaction = connection.BeginTransaction(deferred: true);

            try
            {
                string filtro = " WHERE instr(lower(c.NomeCompleto), lower(@Nome)) > 0";
                using var contador = new SqliteCommand("SELECT COUNT(*) FROM Clientes c" + filtro, connection, transaction);
                contador.Parameters.AddWithValue("@Nome", nome);
                totalClientes = Convert.ToInt32(contador.ExecuteScalar());

                string sql = ConsultaClientes + filtro + " ORDER BY TotalCentavos DESC, c.Id LIMIT 10 OFFSET @Inicio";
                using var command = new SqliteCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@Nome", nome);
                command.Parameters.AddWithValue("@Inicio", (pagina - 1) * 10);
                var clientes = new List<Cliente>();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clientes.Add(LerCliente(reader));
                    }
                }

                transaction.Commit();
                return clientes;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public Cliente? ObterCliente(int id)
        {
            using var connection = CriarConexao();
            connection.Open();
            using var command = new SqliteCommand(ConsultaClientes + " WHERE c.Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return LerCliente(reader);
            }
            return null;
        }

        public bool ExisteCpf(string cpf, int idIgnorado = 0)
        {
            string sql = "SELECT COUNT(*) FROM Clientes WHERE Cpf = @Cpf AND Id <> @Id";
            using var connection = CriarConexao();
            connection.Open();
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Cpf", cpf);
            command.Parameters.AddWithValue("@Id", idIgnorado);
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        public bool SalvarCliente(Cliente cliente)
        {
            bool novo = cliente.Id == 0;
            string sql = novo
                ? @"INSERT INTO Clientes (NomeCompleto, Cpf, DataNascimento, Email)
                    VALUES (@Nome, @Cpf, @Nascimento, @Email)"
                : @"UPDATE Clientes SET NomeCompleto = @Nome, Cpf = @Cpf,
                    DataNascimento = @Nascimento, Email = @Email WHERE Id = @Id";
            using var connection = CriarConexao();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                using var command = new SqliteCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@Nome", cliente.NomeCompleto);
                command.Parameters.AddWithValue("@Cpf", cliente.Cpf);
                command.Parameters.AddWithValue("@Nascimento", cliente.DataNascimento.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@Email", (object?)cliente.Email ?? DBNull.Value);
                if (!novo)
                    command.Parameters.AddWithValue("@Id", cliente.Id);
                int linhas = command.ExecuteNonQuery();
                if (novo)
                {
                    using var consultaId = new SqliteCommand("SELECT last_insert_rowid()", connection, transaction);
                    cliente.Id = Convert.ToInt32(consultaId.ExecuteScalar());
                }
                transaction.Commit();
                return linhas > 0;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool ExcluirCliente(int id)
        {
            using var connection = CriarConexao();
            connection.Open();
            using var command = new SqliteCommand("DELETE FROM Clientes WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);
            return command.ExecuteNonQuery() > 0;
        }

        private static Cliente LerCliente(SqliteDataReader reader)
        {
            return new Cliente
            {
                Id = reader.GetInt32(0),
                NomeCompleto = reader.GetString(1),
                Cpf = reader.GetString(2),
                DataNascimento = reader.GetDateTime(3),
                Email = reader.IsDBNull(4) ? null : reader.GetString(4),
                TotalDividas = reader.GetInt64(5) / 100m
            };
        }
        public List<Divida> ListarDividas(int clienteId)
        {
            string sql = ConsultaDividas + " WHERE ClienteId = @ClienteId ORDER BY DataCriacao DESC, Id DESC";
            using var connection = CriarConexao();
            connection.Open();
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@ClienteId", clienteId);
            using var reader = command.ExecuteReader();
            var dividas = new List<Divida>();
            while (reader.Read())
            {
                dividas.Add(LerDivida(reader));
            }
            return dividas;
        }

        public bool ExisteDividaAberta(int clienteId)
        {
            string sql = "SELECT COUNT(*) FROM Dividas WHERE ClienteId = @ClienteId AND Paga = 0";
            using var connection = CriarConexao();
            connection.Open();
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@ClienteId", clienteId);
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        public void InserirDivida(Divida divida)
        {
            string sql = @"INSERT INTO Dividas (ClienteId, ValorCentavos, Paga, DataCriacao, DataPagamento)
                VALUES (@ClienteId, @Valor, @Paga, @Criacao, @Pagamento)";
            using var connection = CriarConexao();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                using var command = new SqliteCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@ClienteId", divida.ClienteId);
                // Guarda o valor em centavos inteiros.
                command.Parameters.AddWithValue("@Valor", (long)(divida.Valor * 100m));
                command.Parameters.AddWithValue("@Paga", divida.Paga);
                command.Parameters.AddWithValue("@Criacao", divida.DataCriacao);
                command.Parameters.AddWithValue("@Pagamento", (object?)divida.DataPagamento ?? DBNull.Value);
                command.ExecuteNonQuery();
                using var consultaId = new SqliteCommand("SELECT last_insert_rowid()", connection, transaction);
                divida.Id = Convert.ToInt32(consultaId.ExecuteScalar());
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public Divida? RegistrarPagamento(int clienteId, int dividaId, DateTime dataPagamento)
        {
            using var connection = CriarConexao();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Mantém a data original se a dívida já estiver paga.
                string sql = @"UPDATE Dividas SET Paga = 1, DataPagamento = @Pagamento
                    WHERE Id = @Id AND ClienteId = @ClienteId AND Paga = 0";
                using var command = new SqliteCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@Pagamento", dataPagamento);
                command.Parameters.AddWithValue("@Id", dividaId);
                command.Parameters.AddWithValue("@ClienteId", clienteId);
                command.ExecuteNonQuery();

                string consulta = ConsultaDividas + " WHERE Id = @Id AND ClienteId = @ClienteId";
                using var select = new SqliteCommand(consulta, connection, transaction);
                select.Parameters.AddWithValue("@Id", dividaId);
                select.Parameters.AddWithValue("@ClienteId", clienteId);
                Divida? divida = null;
                using (var reader = select.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        divida = LerDivida(reader);
                    }
                }
                transaction.Commit();
                return divida;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private static Divida LerDivida(SqliteDataReader reader)
        {
            return new Divida
            {
                Id = reader.GetInt32(0),
                ClienteId = reader.GetInt32(1),
                Valor = reader.GetInt64(2) / 100m,
                Paga = reader.GetBoolean(3),
                DataCriacao = DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc),
                DataPagamento = reader.IsDBNull(5) ? null : DateTime.SpecifyKind(reader.GetDateTime(5), DateTimeKind.Utc)
            };
        }
    }
}
