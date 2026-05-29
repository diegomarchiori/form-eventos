using System;

namespace form_eventos.Models
{
    public class Evento
    {
        public string Nome { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime DataTermino { get; set; } = DateTime.Today.AddDays(1);
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; } = string.Empty;
        public decimal CustoParticipante { get; set; }

        public int DuracaoDias
        {
            get
            {
                TimeSpan diferenca = DataTermino - DataInicio;
                return diferenca.Days;
            }
        }

        public decimal CustoTotal
        {
            get
            {
                return NumeroParticipantes * CustoParticipante;
            }
        }
    }
}
