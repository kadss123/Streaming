using System.Collections.ObjectModel;
using CreatorApp.Models;
using CreatorApp.Services;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Controls;
using System.Net.Http.Json;

namespace CreatorApp.Views
{
    public partial class ManageContentPage : ContentPage
    {
        private ObservableCollection<ContentItem> _contents;
        private readonly ApiClient? _api;
        private readonly AuthService? _auth;

        // Existing constructor used by MainPage (now accepts api and auth)
        public ManageContentPage(ObservableCollection<ContentItem> contents, ApiClient? api = null, AuthService? auth = null)
        {
            InitializeComponent();
            _contents = contents;
            ContentList.ItemsSource = _contents;
            _api = api;
            _auth = auth;
        }

        // Parameterless constructor for designer / DI scenarios
        public ManageContentPage()
        {
            InitializeComponent();
            _contents = new ObservableCollection<ContentItem>();
            ContentList.ItemsSource = _contents;
            _api = null;
            _auth = null;
        }

        private async void OnDeleteInvoked(object sender, EventArgs e)
        {
            if (ContentList.SelectedItem is ContentItem sel)
            {
                var ok = await DisplayAlert("Confirmar", $"Excluir '{sel.Titulo}'?", "Sim", "Não");
                if (ok) _contents.Remove(sel);
            }
            else
            {
                await DisplayAlert("Aviso", "Selecione um item primeiro (toque no item).", "OK");
            }
        }

        private async void OnEditInvoked(object sender, EventArgs e)
        {
            if (ContentList.SelectedItem is ContentItem sel)
            {
                var title = await DisplayPromptAsync("Editar Conteúdo", "Título:", initialValue: sel.Titulo);
                if (!string.IsNullOrWhiteSpace(title)) sel.Titulo = title;
                // refresh
                ContentList.ItemsSource = null;
                ContentList.ItemsSource = _contents;
            }
            else
            {
                await DisplayAlert("Aviso", "Selecione um item primeiro (toque no item).", "OK");
            }
        }

        private async void OnAddContentClicked(object sender, EventArgs e)
        {
            var title = await DisplayPromptAsync("Adicionar Conteúdo", "Título:");
            if (string.IsNullOrWhiteSpace(title)) return;

            var options = new[] { "Video", "Music", "Podcast" };
            var choice = await DisplayActionSheet("Tipo", "Cancelar", null, options);
            if (choice == "Cancelar" || string.IsNullOrEmpty(choice)) return;

            var tipo = choice == "Video" ? "Video" : choice == "Music" ? "Musica" : "Podcast"; // map to API enum
            var nextId = _contents.Any() ? _contents.Max(c => c.Id) + 1 : 1;

            // Call API create content (StreamingAPI expects JSON POST to api/conteudo)
            if (_api != null)
            {
                var resp = await _api.CreateContentAsync(title, tipo);
                if (resp.IsSuccessStatusCode)
                {
                    await DisplayAlert("Sucesso", "Conteúdo criado em servidor.", "OK");
                    _contents.Add(new ContentItem { Id = nextId, Titulo = title, Tipo = tipo == "Video" ? ContentType.Video : tipo == "Musica" ? ContentType.Music : ContentType.Podcast, CriadorId = _auth?.CurrentCreator?.Id });
                    return;
                }
                else
                {
                    await DisplayAlert("Aviso", $"Criação no servidor falhou: {resp.StatusCode}", "OK");
                }
            }

            // fallback local add
            _contents.Add(new ContentItem { Id = nextId, Titulo = title, Tipo = tipo == "Video" ? ContentType.Video : tipo == "Musica" ? ContentType.Music : ContentType.Podcast, CriadorId = _auth?.CurrentCreator?.Id });
        }

        private async void OnDeleteSelectedClicked(object sender, EventArgs e)
        {
            if (ContentList.SelectedItem is ContentItem sel)
            {
                var ok = await DisplayAlert("Confirmar", $"Excluir conteúdo selecionado '{sel.Titulo}'?", "Sim", "Não");
                if (ok) _contents.Remove(sel);
            }
            else
            {
                await DisplayAlert("Aviso", "Selecione um item primeiro (toque no item).", "OK");
            }
        }

        private async void OnEditSelectedClicked(object sender, EventArgs e)
        {
            if (ContentList.SelectedItem is ContentItem sel)
            {
                // Ask for new title
                var title = await DisplayPromptAsync("Editar Conteúdo", "Título:", initialValue: sel.Titulo);
                if (string.IsNullOrWhiteSpace(title)) return;

                // Ask for new type
                var tipoChoice = await DisplayActionSheet("Tipo", "Cancelar", null, "Video", "Music", "Podcast");
                if (tipoChoice == "Cancelar" || string.IsNullOrEmpty(tipoChoice)) return;
                var tipo = tipoChoice == "Video" ? "Video" : tipoChoice == "Music" ? "Musica" : "Podcast";

                // Update locally
                sel.Titulo = title;
                sel.Tipo = tipoChoice == "Video" ? ContentType.Video : tipoChoice == "Music" ? ContentType.Music : ContentType.Podcast;

                // refresh UI
                ContentList.ItemsSource = null;
                ContentList.ItemsSource = _contents;

                // Persist to server if available
                if (_api != null)
                {
                    var payload = new { Id = sel.Id, Titulo = title, Genero = tipo };
                    var ok = await _api.UpdateContentAsync(sel.Id, payload);
                    if (!ok)
                    {
                        await DisplayAlert("Erro", "Falha ao atualizar conteúdo no servidor.", "OK");
                    }
                    else
                    {
                        await DisplayAlert("Sucesso", "Conteúdo atualizado no servidor.", "OK");
                    }
                }
            }
            else
            {
                await DisplayAlert("Aviso", "Selecione um item primeiro (toque no item).", "OK");
            }
        }

        private async void OnUploadClicked(object sender, EventArgs e)
        {
            if (_api == null)
            {
                await DisplayAlert("Erro", "API não configurada. Configure o cliente HTTP antes de usar upload.", "OK");
                return;
            }

            try
            {
                // Use default picker without explicit FileTypes to avoid platform-specific unsupported type errors
                var pick = await FilePicker.Default.PickAsync();

                if (pick == null) return;

                using var stream = await pick.OpenReadAsync();
                var tipo = await DisplayActionSheet("Tipo", "Cancelar", null, "Video", "Music", "Podcast");
                if (tipo == "Cancelar" || string.IsNullOrEmpty(tipo)) return;

                var response = await _api.UploadContentAsync(pick.FileName, tipo, stream, pick.FileName);
                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("Sucesso", "Upload realizado.", "OK");
                    // Optionally add to local list
                    var nextId = _contents.Any() ? _contents.Max(c => c.Id) + 1 : 1;
                    var ct = tipo == "Video" ? ContentType.Video : tipo == "Music" ? ContentType.Music : ContentType.Podcast;
                    _contents.Add(new ContentItem { Id = nextId, Titulo = pick.FileName, Tipo = ct, CriadorId = _auth?.CurrentCreator?.Id });
                }
                else
                {
                    await DisplayAlert("Erro", $"Upload falhou: {response.StatusCode}", "OK");
                }
            }
            catch (NotSupportedException)
            {
                await DisplayAlert("Erro", "Seleção de arquivo não é suportada nesta plataforma.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }
    }
}
