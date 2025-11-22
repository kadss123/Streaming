using System.Collections.ObjectModel;
using CreatorApp.Models;

namespace CreatorApp.Views
{
    public partial class AnalyticsPage : ContentPage
    {
        private ObservableCollection<Playlist> _playlists;
        private ObservableCollection<ContentItem> _contents;

        public AnalyticsPage(ObservableCollection<Playlist> playlists, ObservableCollection<ContentItem> contents)
        {
            InitializeComponent();
            _playlists = playlists;
            _contents = contents;
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            var totalPlaylists = _playlists.Count;
            var totalContents = _contents.Count;
            // Simulated metrics — increase simulated views per content
            var views = _contents.Count * 100000; // 100k views per content

            SummaryLabel.Text = $"Total de playlists: {totalPlaylists}";
            ContentsCountLabel.Text = $"Total de conteúdos: {totalContents}";
            ViewsLabel.Text = $"Total de visualizações: {views:N0}";
            RecentLabel.Text = $"Conteúdo mais recente: {_contents.LastOrDefault()?.Titulo ?? "-"}";
        }
    }
}
