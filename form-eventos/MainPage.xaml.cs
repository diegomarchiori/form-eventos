using form_eventos.Models;
using System;

namespace form_eventos
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new Evento();
        }

        private async void OnConcluirClicked(object? sender, EventArgs e)
        {
            var evento = (Evento)BindingContext;

            if (string.IsNullOrWhiteSpace(evento.Nome))
            {
                await DisplayAlertAsync("Validação", "Por favor, informe o nome do evento.", "OK");
                return;
            }

            if (evento.DataTermino < evento.DataInicio)
            {
                await DisplayAlertAsync("Validação", "A data de término não pode ser anterior à data de início.", "OK");
                return;
            }

            if (evento.NumeroParticipantes <= 0)
            {
                await DisplayAlertAsync("Validação", "O número de participantes deve ser maior que zero.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(evento.Local))
            {
                await DisplayAlertAsync("Validação", "Por favor, informe o local do evento.", "OK");
                return;
            }

            if (evento.CustoParticipante < 0)
            {
                await DisplayAlertAsync("Validação", "O custo por participante não pode ser negativo.", "OK");
                return;
            }

            // Ir para a tela de Resumo
            await Navigation.PushAsync(new ResumoPage(evento));
        }
    }
}
