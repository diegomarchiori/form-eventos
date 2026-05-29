using form_eventos.Models;
using System;

namespace form_eventos
{
    public partial class ResumoPage : ContentPage
    {
        public ResumoPage(Evento evento)
        {
            InitializeComponent();
            BindingContext = evento;
        }

        private async void OnVoltarClicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
