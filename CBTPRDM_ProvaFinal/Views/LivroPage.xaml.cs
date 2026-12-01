// Autores: Adriano Junior de Souza Almeida e Arthur Lanzilotti Farjanes

using CBTPRDM_ProvaFinal.Models;

namespace CBTPRDM_ProvaFinal.Views
{
    public partial class LivroPage : ContentPage
    {
        private readonly Livro _livro;

        public LivroPage(Livro? livro = null)
        {
            InitializeComponent();
            _livro = livro ?? new Livro();

            if (_livro.Id != 0)
            {
                Title = "Editar Livro";
                lblTituloForm.Text = "Editar Livro";
                txtNomeLivro.Text = _livro.NomeLivro;
                txtNomeAutor.Text = _livro.NomeAutor;
                txtEmailAutor.Text = _livro.EmailAutor;
                txtIsbn.Text = _livro.Isbn;
            }
        }

        private async void OnSalvarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeLivro.Text) ||
                string.IsNullOrWhiteSpace(txtNomeAutor.Text) ||
                string.IsNullOrWhiteSpace(txtEmailAutor.Text) ||
                string.IsNullOrWhiteSpace(txtIsbn.Text))
            {
                await DisplayAlert("Atenção", "Preencha todos os campos obrigatórios.", "OK");
                return;
            }

            _livro.NomeLivro = txtNomeLivro.Text.Trim();
            _livro.NomeAutor = txtNomeAutor.Text.Trim();
            _livro.EmailAutor = txtEmailAutor.Text.Trim();
            _livro.Isbn = txtIsbn.Text.Trim();

            await App.Database.SaveLivroAsync(_livro);
            await Navigation.PopAsync();
        }

        private async void OnCancelarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}