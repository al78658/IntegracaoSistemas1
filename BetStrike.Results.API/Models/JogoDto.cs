// ATENÇÃO: Se o teu projeto tiver outro nome, muda aqui! (Ex: namespace Solution1.Models)
namespace BetStrike.Results.API.Models
{
    public class JogoDto
    {
        // O "= string.Empty;" resolve os avisos de nulos nas propriedades de texto
        public string Codigo_Jogo { get; set; } = string.Empty;
        public DateTime Data_Jogo { get; set; }
        public TimeSpan Hora_Inicio { get; set; }
        public string Equipa_Casa { get; set; } = string.Empty;
        public string Equipa_Fora { get; set; } = string.Empty;
        public string Tipo_Competicao { get; set; } = string.Empty;
    }
}