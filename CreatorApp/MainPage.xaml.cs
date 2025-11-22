using System.Collections.ObjectModel;
using CreatorApp.Models;
using CreatorApp.Views;
using Microsoft.Maui.ApplicationModel;
using System.Linq;

namespace CreatorApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        // Simple in-memory view model for UI demo
        public ObservableCollection<Playlist> Playlists { get; set; } = new();
        public ObservableCollection<ContentItem> Contents { get; set; } = new();

        private readonly Services.ApiClient? _api;
        private readonly Services.AuthService? _auth;

        public MainPage(Services.ApiClient? api = null, Services.AuthService? auth = null)
        {
            InitializeComponent();
            BindingContext = this;
            _api = api;
            _auth = auth;

            // Load data but don't block UI thread
            _ = InitializeDataAsync();
        }

        private async Task InitializeDataAsync()
        {
            if (_api != null)
            {
                var anyLoaded = false;

                try
                {
                    // If logged in as creator, load playlists for that creator
                    if (_auth?.CurrentCreator != null)
                    {
                        var remotePlaylists = await _api.GetPlaylistsForCreatorAsync(_auth.CurrentCreator.Id);
                        if (remotePlaylists != null)
                        {
                            Playlists.Clear();
                            foreach (var p in remotePlaylists)
                                Playlists.Add(new Playlist { Id = p.Id, Nome = p.Nome });
                            anyLoaded = true;
                        }
                    }
                    else
                    {
                        var remotePlaylists = await _api.GetPlaylistsAsync();
                        if (remotePlaylists != null)
                        {
                            Playlists.Clear();
                            foreach (var p in remotePlaylists)
                                Playlists.Add(new Playlist { Id = p.Id, Nome = p.Nome });
                            anyLoaded = true;
                        }
                    }

                    var remoteContents = await _api.GetContentsAsync();
                    if (remoteContents != null)
                    {
                        Contents.Clear();

                        // filter contents to only those created by the logged-in creator when available
                        var filtered = remoteContents;
                        if (_auth?.CurrentCreator != null)
                        {
                            filtered = filtered.Where(c => c.CriadorId == _auth.CurrentCreator.Id).ToList();
                        }

                        foreach (var c in filtered.OrderBy(c => c.Id))
                            Contents.Add(c);

                        anyLoaded = true;
                    }
                }
                catch
                {
                    // ignore exceptions; treat as not loaded
                }

                if (!anyLoaded)
                {
                    // API unreachable or returned no data: notify and load local fallback
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await DisplayAlert("Aviso", "Não foi possível conectar ao StreamingAPI. Usando dados locais de demonstração.", "OK");
                    });

                    // local fallback seed
                    Playlists.Clear();
                    Playlists.Add(new Playlist { Id = 1, Nome = "Minha Playlist" });
                    Playlists.Add(new Playlist { Id = 2, Nome = "Favoritos" });

                    Contents.Clear();
                    Contents.Add(new ContentItem { Id = 1, Titulo = "Vídeo de Teste", Tipo = ContentType.Video });
                    Contents.Add(new ContentItem { Id = 2, Titulo = "Música X", Tipo = ContentType.Music });
                }

                return;
            }

            // No API configured: use local seed
            Playlists.Add(new Playlist { Id = 1, Nome = "Minha Playlist" });
            Playlists.Add(new Playlist { Id = 2, Nome = "Favoritos" });

            Contents.Add(new ContentItem { Id = 1, Titulo = "Vídeo de Teste", Tipo = ContentType.Video });
            Contents.Add(new ContentItem { Id = 2, Titulo = "Música X", Tipo = ContentType.Music });
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            // Remove references to removed CounterBtn control
            // No action required
        }

        private async void OnManagePlaylistsClicked(object sender, EventArgs e)
        {
            // Open a simple page that lists playlists; pass available contents so selection modal shows items
            await Navigation.PushAsync(new ManagePlaylistsPage(Playlists, Contents, _api, _auth));
        }

        private async void OnCreatePlaylistClicked(object sender, EventArgs e)
        {
            var result = await DisplayPromptAsync("Criar Playlist", "Nome da playlist:");
            if (!string.IsNullOrWhiteSpace(result))
            {
                var nextId = Playlists.Any() ? Playlists.Max(p => p.Id) + 1 : 1;
                var p = new Playlist { Id = nextId, Nome = result };
                Playlists.Add(p);
                await DisplayAlert("Sucesso", "Playlist criada.", "OK");

                // Persist on server if logged in as creator
                if (_api != null && _auth?.CurrentCreator != null)
                {
                    var resp = await _api.CreatePlaylistAsync(result, _auth.CurrentCreator.Id);
                    // optional: handle resp and refresh list
                }
            }
        }

        private async void OnAnalyticsClicked(object sender, EventArgs e)
        {
            // Show simulated analytics
            await Navigation.PushAsync(new AnalyticsPage(Playlists, Contents));
        }

        private async void OnManageContentClicked(object sender, EventArgs e)
        {
            // Pass ApiClient and AuthService so upload works
            await Navigation.PushAsync(new ManageContentPage(Contents, _api, _auth));
        }
    }
}
