using System.Collections.ObjectModel;
using CreatorApp.Models;
using CreatorApp.Services;
using System.Net.Http.Json;
using CreatorApp.Views;

namespace CreatorApp.Views
{
    public partial class ManagePlaylistsPage : ContentPage
    {
        private ObservableCollection<Playlist> _playlists;
        private readonly ObservableCollection<ContentItem> _availableContents;
        private readonly ApiClient? _api;
        private readonly AuthService? _auth;

        public ManagePlaylistsPage(ObservableCollection<Playlist> playlists, ObservableCollection<ContentItem>? availableContents = null, ApiClient? api = null, AuthService? auth = null)
        {
            InitializeComponent();
            _playlists = playlists;
            PlaylistsList.ItemsSource = _playlists;
            _availableContents = availableContents ?? new ObservableCollection<ContentItem>();
            _api = api;
            _auth = auth;
        }

        private async void OnCreatePlaylistClicked(object sender, EventArgs e)
        {
            var name = await DisplayPromptAsync("Criar Playlist", "Nome da playlist:");
            if (string.IsNullOrWhiteSpace(name)) return;

            // open modal selection page
            var available = _availableContents.ToList();
            var modal = new SelectContentsPage(available);
            await Navigation.PushModalAsync(modal);

            // await modal completion
            var idsToAdd = await modal.CompletionSource.Task;

            // map ids to titles for display
            var titles = _availableContents.Where(c => idsToAdd.Contains(c.Id)).Select(c => c.Titulo).ToList();

            // create playlist locally and on server if possible
            var nextId = _playlists.Any() ? _playlists.Max(p => p.Id) + 1 : 1;
            var pl = new Playlist { Id = nextId, Nome = name, ConteudoIds = idsToAdd, ConteudoTitulos = titles };

            if (_api != null && _auth?.CurrentCreator != null)
            {
                // Use create-with-items endpoint and pass selected content ids
                var resp = await _api.CreatePlaylistAsync(name, _auth.CurrentCreator.Id, idsToAdd);
                if (resp.IsSuccessStatusCode)
                {
                    var created = await resp.Content.ReadFromJsonAsync<Models.Playlist>();
                    if (created != null)
                    {
                        pl.Id = created.Id;
                        _playlists.Add(pl);
                        return;
                    }
                    else
                    {
                        var content = await resp.Content.ReadAsStringAsync();
                        await DisplayAlert("Erro", $"Criação no servidor falhou (payload inválido): {content}", "OK");
                        return;
                    }
                }

                var errorText = await resp.Content.ReadAsStringAsync();
                await DisplayAlert("Erro", $"Falha ao criar playlist no servidor: {resp.StatusCode} - {errorText}", "OK");
                return;
            }

            _playlists.Add(pl);
        }

        private async void OnDeleteInvoked(object sender, EventArgs e)
        {
            if (PlaylistsList.SelectedItem is Playlist sel)
            {
                var ok = await DisplayAlert("Confirmar", $"Excluir '{sel.Nome}'?", "Sim", "Não");
                if (ok)
                {
                    if (_api != null)
                    {
                        var success = await _api.DeletePlaylistAsync(sel.Id);
                        if (!success)
                        {
                            await DisplayAlert("Erro", "Falha ao deletar playlist no servidor.", "OK");
                            return;
                        }
                    }
                    _playlists.Remove(sel);
                }
            }
            else
            {
                await DisplayAlert("Aviso", "Selecione uma playlist primeiro (toque no item).", "OK");
            }
        }

        private async void OnEditInvoked(object sender, EventArgs e)
        {
            // rename handler kept for swipe edit
            if (PlaylistsList.SelectedItem is Playlist sel)
            {
                var name = await DisplayPromptAsync("Editar Playlist", "Novo nome:", initialValue: sel.Nome);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    if (_api != null)
                    {
                        var ok = await _api.UpdatePlaylistAsync(sel.Id, name);
                        if (!ok)
                        {
                            await DisplayAlert("Erro", "Falha ao atualizar playlist no servidor.", "OK");
                            return;
                        }
                    }
                    sel.Nome = name;
                    PlaylistsList.ItemsSource = null;
                    PlaylistsList.ItemsSource = _playlists;
                }
            }
            else
            {
                await DisplayAlert("Aviso", "Selecione uma playlist primeiro (toque no item).", "OK");
            }
        }

        private async void OnEditSelectedClicked(object sender, EventArgs e)
        {
            if (PlaylistsList.SelectedItem is Playlist sel)
            {
                // Prompt: ask whether user wants to rename or edit items
                var choice = await DisplayActionSheet("Editar playlist", "Cancelar", null, "Renomear", "Editar itens");
                if (choice == "Cancelar" || string.IsNullOrEmpty(choice)) return;

                if (choice == "Renomear")
                {
                    var name = await DisplayPromptAsync("Editar Playlist", "Novo nome:", initialValue: sel.Nome);
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        if (_api != null)
                        {
                            var ok = await _api.UpdatePlaylistAsync(sel.Id, name);
                            if (!ok) await DisplayAlert("Erro", "Falha ao atualizar playlist no servidor.", "OK");
                        }
                        sel.Nome = name;
                        PlaylistsList.ItemsSource = null;
                        PlaylistsList.ItemsSource = _playlists;
                    }
                    return;
                }

                // Edit items flow
                var available = _availableContents.ToList();
                var modal = new SelectContentsPage(available, sel.ConteudoIds);
                await Navigation.PushModalAsync(modal);
                var ids = await modal.CompletionSource.Task;

                // compute diffs against previous selection
                var previous = sel.ConteudoIds?.ToList() ?? new List<int>();
                var added = ids.Except(previous).ToList();
                var removed = previous.Except(ids).ToList();

                // Update playlist local data
                sel.ConteudoIds = ids;
                sel.ConteudoTitulos = _availableContents.Where(c => ids.Contains(c.Id)).Select(c => c.Titulo).ToList();

                // Persist changes incrementally
                if (_api != null)
                {
                    if (added.Any())
                    {
                        var okAdd = await _api.AddItemsToPlaylistAsync(sel.Id, added);
                        if (!okAdd)
                        {
                            await DisplayAlert("Erro", "Falha ao adicionar itens no servidor.", "OK");
                        }
                    }

                    if (removed.Any())
                    {
                        foreach (var rid in removed)
                        {
                            var okRem = await _api.RemoveItemFromPlaylistAsync(sel.Id, rid);
                            if (!okRem)
                            {
                                await DisplayAlert("Erro", $"Falha ao remover item {rid} no servidor.", "OK");
                            }
                        }
                    }
                }

                PlaylistsList.ItemsSource = null;
                PlaylistsList.ItemsSource = _playlists;
            }
            else
            {
                await DisplayAlert("Aviso", "Selecione uma playlist primeiro (toque no item).", "OK");
            }
        }

        private async void OnRemoveSelectedClicked(object sender, EventArgs e)
        {
            if (PlaylistsList.SelectedItem is Playlist sel)
            {
                var ok = await DisplayAlert("Confirmar", $"Remover a playlist '{sel.Nome}'?", "Sim", "Não");
                if (ok)
                {
                    if (_api != null)
                    {
                        var success = await _api.DeletePlaylistAsync(sel.Id);
                        if (!success)
                        {
                            await DisplayAlert("Erro", "Falha ao deletar playlist no servidor.", "OK");
                            return;
                        }
                    }
                    _playlists.Remove(sel);
                }
            }
            else
            {
                await DisplayAlert("Aviso", "Selecione uma playlist primeiro (toque no item).", "OK");
            }
        }
    }
}
