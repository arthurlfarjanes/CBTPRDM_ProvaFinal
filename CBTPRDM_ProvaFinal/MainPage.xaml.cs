// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using CBTPRDM_ProvaFinal.Models;
using CBTPRDM_ProvaFinal.Views;

namespace CBTPRDM_ProvaFinal
{
    public partial class MainPage : ContentPage
    {
        private Location? _ultimaLocalizacao;

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CarregarLivrosAsync();
        }

        private async Task CarregarLivrosAsync()
        {
            cvLivros.ItemsSource = await App.Database.GetLivrosAsync();
        }

        private async void OnNovoLivroClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new LivroPage());
        }

        private async void OnEditarClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Livro livro)
            {
                await Navigation.PushAsync(new LivroPage(livro));
            }
        }

        private async void OnExcluirClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Livro livro)
            {
                bool confirmar = await DisplayAlert(
                    "Excluir Livro",
                    $"Deseja realmente excluir \"{livro.NomeLivro}\"?",
                    "Sim", "Não");

                if (confirmar)
                {
                    await App.Database.DeleteLivroAsync(livro);
                    await CarregarLivrosAsync();
                }
            }
        }

        private async void OnObterLocalizacaoClicked(object sender, EventArgs e)
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                }

                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permissão Negada", "Autorize o acesso à localização para usar este recurso.", "OK");
                    return;
                }

                cardLocalizacao.IsVisible = true;
                lblCoordenadas.Text = "Buscando coordenadas...";

                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                _ultimaLocalizacao = await Geolocation.Default.GetLocationAsync(request)
                                     ?? await Geolocation.Default.GetLastKnownLocationAsync();

                if (_ultimaLocalizacao != null)
                {
                    lblCoordenadas.Text =
                        $"Latitude: {_ultimaLocalizacao.Latitude:F6}\n" +
                        $"Longitude: {_ultimaLocalizacao.Longitude:F6}\n" +
                        $"Precisão: {(_ultimaLocalizacao.Accuracy?.ToString("F1") ?? "-")} m";
                }
                else
                {
                    lblCoordenadas.Text = "Não foi possível obter a localização atual.";
                }
            }
            catch (FeatureNotSupportedException)
            {
                await DisplayAlert("Erro", "GPS não suportado neste dispositivo.", "OK");
            }
            catch (FeatureNotEnabledException)
            {
                await DisplayAlert("GPS Desativado", "Ative a localização do dispositivo e tente novamente.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Falha ao obter localização: {ex.Message}", "OK");
            }
        }

        private async void OnAbrirMapaClicked(object sender, EventArgs e)
        {
            if (_ultimaLocalizacao == null) return;

            var options = new MapLaunchOptions { Name = "Minha Localização Atual" };
            await Map.Default.OpenAsync(_ultimaLocalizacao, options);
        }
    }
}