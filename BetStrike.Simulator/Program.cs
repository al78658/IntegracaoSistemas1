using System.Net.Http.Json;

namespace BetStrike.Simulator
{
    class Program
    {
        // ⚠️ CONFIRMA O PORTO DA TUA API AQUI
        private const string ApiUrl = "https://localhost:7292/api/Results";

        private static readonly HttpClientHandler handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
        };
        private static readonly HttpClient client = new HttpClient(handler);
        private static readonly Random rnd = new Random();

        static async Task Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine(" BETSTRIKE SIMULATOR - INICIAR");
            Console.WriteLine("========================================\n");

            // --- FASE 1: GERAR JOGOS ---
            Console.WriteLine("A iniciar Fase 1: Agendar Jogos...\n");

            List<string> equipas = new List<string> {
                "FC Porto", "Benfica", "Sporting CP", "Braga", "Vitória SC",
                "Moreirense", "Arouca", "Famalicão", "Casa Pia", "Farense",
                "Rio Ave", "Gil Vicente", "Estoril", "Boavista", "Estrela Amadora",
                "Portimonense", "Chaves", "Vizela"
            };
            equipas = equipas.OrderBy(x => rnd.Next()).ToList();

            // Vamos guardar os códigos dos jogos que vão ser simulados
            List<string> codigosJogos = new List<string>();

            for (int i = 0; i < 9; i++)
            {
                string codigoJogo = $"FUT-2026-01{i + 1:D2}";
                codigosJogos.Add(codigoJogo); // Guardamos para a Fase 2

                var novoJogo = new
                {
                    Codigo_Jogo = codigoJogo,
                    Data_Jogo = DateTime.Now.ToString("yyyy-MM-dd"),
                    Hora_Inicio = "20:00:00",
                    Equipa_Casa = equipas[i * 2],
                    Equipa_Fora = equipas[(i * 2) + 1],
                    Tipo_Competicao = "Primeira Liga"
                };

                var response = await client.PostAsJsonAsync($"{ApiUrl}/inserir", novoJogo);
                if (response.IsSuccessStatusCode)
                    Console.WriteLine($"[AGENDADO] {codigoJogo}: {novoJogo.Equipa_Casa} vs {novoJogo.Equipa_Fora}");
                else
                    Console.WriteLine($"[AVISO] {codigoJogo} já existe na BD, pronto a simular!");
            }

            Console.WriteLine("\nFase 1 concluída. A arrancar os motores para os jogos...");
            await Task.Delay(3000); // Pausa de 3 segundos para respirar

            // --- FASE 2: SIMULAR JOGOS EM PARALELO ---
            Console.WriteLine("\n========================================");
            Console.WriteLine(" FASE 2: JOGOS EM CURSO (EM PARALELO)");
            Console.WriteLine("========================================\n");

            // Criar uma lista de "Tarefas" (Tasks) para os 9 jogos correrem ao mesmo tempo
            List<Task> simulacoes = new List<Task>();
            foreach (var codigo in codigosJogos)
            {
                simulacoes.Add(SimularJogoUnico(codigo));
            }

            // O programa vai esperar que as 9 simulações terminem!
            await Task.WhenAll(simulacoes);

            Console.WriteLine("\n========================================");
            Console.WriteLine(" FIM DA JORNADA! TODOS OS JOGOS TERMINADOS.");
            Console.WriteLine("========================================");
            Console.ReadLine();
        }

        // Função que simula o ciclo de vida de UM jogo
        static async Task SimularJogoUnico(string codigoJogo)
        {
            int golosCasa = 0;
            int golosFora = 0;

            // 1. O Jogo Arranca! Estado Em Curso (2)
            await AtualizarJogoApi(codigoJogo, 2, golosCasa, golosFora);
            Console.WriteLine($"[APITO INICIAL] {codigoJogo} arrancou!");

            // 2. Loop dos 90 minutos (9 intervalos de 10 segundos)
            for (int minuto = 10; minuto <= 90; minuto += 10)
            {
                await Task.Delay(10000); // Espera 10 segundos reais

                bool houveGolo = false;

                // Probabilidade de 15% de cada equipa marcar num intervalo de 10 mins
                if (rnd.NextDouble() < 0.15) { golosCasa++; houveGolo = true; }
                if (rnd.NextDouble() < 0.15) { golosFora++; houveGolo = true; }

                // Se houver golo, enviamos a atualização para a API
                if (houveGolo)
                {
                    await AtualizarJogoApi(codigoJogo, 2, golosCasa, golosFora);
                    Console.WriteLine($"[GOLO!] {codigoJogo} aos {minuto}' mins -> {golosCasa} - {golosFora}");
                }
            }

            // 3. Fim do Jogo! Estado Finalizado (3)
            await AtualizarJogoApi(codigoJogo, 3, golosCasa, golosFora);
            Console.WriteLine($"[APITO FINAL] {codigoJogo} terminou com {golosCasa} - {golosFora}!");
        }

        // Função auxiliar para chamar o PUT da tua API
        static async Task AtualizarJogoApi(string codigoJogo, int estado, int golosCasa, int golosFora)
        {
            var atualizacao = new
            {
                Novo_Estado = estado,
                Golos_Casa = golosCasa,
                Golos_Fora = golosFora
            };

            await client.PutAsJsonAsync($"{ApiUrl}/{codigoJogo}", atualizacao);
        }
    }
}