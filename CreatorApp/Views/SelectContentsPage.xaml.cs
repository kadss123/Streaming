using CreatorApp.Models;
using System.Threading.Tasks;

namespace CreatorApp.Views;

public partial class SelectContentsPage : ContentPage
{
    public class SelectItemViewModel
    {
        public ContentItem Item { get; set; }
        public bool Selected { get; set; }
    }

    private readonly List<SelectItemViewModel> _items = new();

    public TaskCompletionSource<List<int>> CompletionSource { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public SelectContentsPage(IEnumerable<ContentItem> available, IEnumerable<int>? initiallySelected = null)
    {
        InitializeComponent();
        var selectedSet = new HashSet<int>(initiallySelected ?? Enumerable.Empty<int>());
        foreach (var c in available)
        {
            _items.Add(new SelectItemViewModel { Item = c, Selected = selectedSet.Contains(c.Id) });
        }
        ItemsList.ItemsSource = _items;
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        CompletionSource.TrySetResult(new List<int>());
        await Navigation.PopModalAsync();
    }

    private async void OnConfirmClicked(object sender, EventArgs e)
    {
        var selectedIds = _items.Where(x => x.Selected).Select(x => x.Item.Id).ToList();
        CompletionSource.TrySetResult(selectedIds);
        await Navigation.PopModalAsync();
    }
}
