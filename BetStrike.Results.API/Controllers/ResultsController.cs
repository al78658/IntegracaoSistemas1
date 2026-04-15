using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using BetStrike.Results.API.Models;

namespace BetStrike.Results.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultsController : ControllerBase
    {
        private readonly string _connectionString;

        public ResultsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        // ==========================================
        // 1. INSERIR JOGO (POST)
        // ==========================================
        [HttpPost("inserir")]
        public IActionResult InserirJogo([FromBody] JogoDto jogo)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_InserirJogo", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Codigo_Jogo", jogo.Codigo_Jogo);
                cmd.Parameters.AddWithValue("@Data_Jogo", jogo.Data_Jogo);
                cmd.Parameters.AddWithValue("@Hora_Inicio", jogo.Hora_Inicio);
                cmd.Parameters.AddWithValue("@Equipa_Casa", jogo.Equipa_Casa);
                cmd.Parameters.AddWithValue("@Equipa_Fora", jogo.Equipa_Fora);
                cmd.Parameters.AddWithValue("@Tipo_Competicao", jogo.Tipo_Competicao);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return Ok(new { mensagem = $"Jogo {jogo.Codigo_Jogo} inserido com sucesso!" });
                }
                catch (SqlException ex) { return BadRequest(new { erro = ex.Message }); }
            }
        }

        // ==========================================
        // 2. ATUALIZAR JOGO (PUT)
        // ==========================================
        [HttpPut("{codigoJogo}")]
        public IActionResult AtualizarJogo(string codigoJogo, [FromBody] AtualizarJogoDto atualizacao)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_AtualizarJogo", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Codigo_Jogo", codigoJogo);
                cmd.Parameters.AddWithValue("@Novo_Estado", atualizacao.Novo_Estado);
                cmd.Parameters.AddWithValue("@Golos_Casa", atualizacao.Golos_Casa.HasValue ? (object)atualizacao.Golos_Casa.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Golos_Fora", atualizacao.Golos_Fora.HasValue ? (object)atualizacao.Golos_Fora.Value : DBNull.Value);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return Ok(new { mensagem = $"Jogo {codigoJogo} atualizado com sucesso!" });
                }
                catch (SqlException ex) { return BadRequest(new { erro = ex.Message }); }
            }
        }

        // ==========================================
        // 3. LISTAR TODOS OS JOGOS (GET)
        // ==========================================
        [HttpGet]
        public IActionResult ListarJogos([FromQuery] DateTime? dataJogo, [FromQuery] int? estadoJogo)
        {
            List<JogoDetalheDto> listaJogos = new List<JogoDetalheDto>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarJogos", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Data_Jogo", dataJogo.HasValue ? (object)dataJogo.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@Estado_Jogo", estadoJogo.HasValue ? (object)estadoJogo.Value : DBNull.Value);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listaJogos.Add(new JogoDetalheDto
                        {
                            Codigo_Jogo = reader["Codigo_Jogo"].ToString() ?? "",
                            Data_Jogo = Convert.ToDateTime(reader["Data_Jogo"]),
                            Hora_Inicio = (TimeSpan)reader["Hora_Inicio"],
                            Equipa_Casa = reader["Equipa_Casa"].ToString() ?? "",
                            Equipa_Fora = reader["Equipa_Fora"].ToString() ?? "",
                            Tipo_Competicao = reader["Tipo_Competicao"].ToString() ?? "",
                            Estado_Jogo = Convert.ToInt32(reader["Estado_Jogo"])
                        });
                    }
                }
            }
            return Ok(listaJogos);
        }

        // ==========================================
        // 4. OBTER DETALHES DE UM JOGO (GET)
        // ==========================================
        [HttpGet("{codigoJogo}")]
        public IActionResult ObterJogo(string codigoJogo)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ObterJogo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo_Jogo", codigoJogo);

                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var jogo = new JogoDetalheDto
                            {
                                Codigo_Jogo = reader["Codigo_Jogo"].ToString() ?? "",
                                Data_Jogo = Convert.ToDateTime(reader["Data_Jogo"]),
                                Hora_Inicio = (TimeSpan)reader["Hora_Inicio"],
                                Equipa_Casa = reader["Equipa_Casa"].ToString() ?? "",
                                Equipa_Fora = reader["Equipa_Fora"].ToString() ?? "",
                                Tipo_Competicao = reader["Tipo_Competicao"].ToString() ?? "",
                                Estado_Jogo = Convert.ToInt32(reader["Estado_Jogo"]),
                                Golos_Casa = reader["Golos_Casa"] != DBNull.Value ? Convert.ToInt32(reader["Golos_Casa"]) : null,
                                Golos_Fora = reader["Golos_Fora"] != DBNull.Value ? Convert.ToInt32(reader["Golos_Fora"]) : null
                            };
                            return Ok(jogo);
                        }
                        return NotFound(new { erro = "Jogo não encontrado." });
                    }
                }
                catch (SqlException ex) { return BadRequest(new { erro = ex.Message }); }
            }
        }

        // ==========================================
        // 5. ELIMINAR JOGO (DELETE)
        // ==========================================
        [HttpDelete("{codigoJogo}")]
        public IActionResult EliminarJogo(string codigoJogo)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarJogo", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo_Jogo", codigoJogo);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return Ok(new { mensagem = $"Jogo {codigoJogo} removido com sucesso." });
                }
                catch (SqlException ex) { return BadRequest(new { erro = ex.Message }); }
            }
        }
    }
}