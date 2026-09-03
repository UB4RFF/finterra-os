using System.Windows;
using System.Windows.Controls;
using Finterra.Desktop.Core;

namespace Finterra.Desktop.Ui.Pages;

public sealed class ClientsPage : IPage
{
    private readonly FirmStore _store;
    private readonly ContentControl _container = new();
    private List<ClientCardView> _cards = new();

    public ClientsPage(FirmStore store)
    {
        _store = store;
        Rebuild();
    }

    public FrameworkElement Root => _container;

    public void RecomputeOnly()
    {
        foreach (var card in _cards) card.Recompute();
    }

    public void Rebuild()
    {
        var state = _store.State;
        _cards = new List<ClientCardView>();

        var root = new StackPanel();

        var header = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
        var addBtn = Theme.PrimaryButton("+ Добавить клиента", (_, _) => _store.AddClient());
        DockPanel.SetDock(addBtn, Dock.Right);
        header.Children.Add(addBtn);
        header.Children.Add(new TextBlock
        {
            Text = $"Клиенты ({state.Clients.Count})",
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            Foreground = Theme.TextMuted,
            VerticalAlignment = VerticalAlignment.Center,
        });
        root.Children.Add(header);

        if (state.Clients.Count == 0)
        {
            root.Children.Add(new Border
            {
                BorderBrush = Theme.TextFaint,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(16),
                Child = new TextBlock
                {
                    Text = "Пока нет клиентов. Добавьте клиента и распределите на него часы сотрудников.",
                    Foreground = Theme.TextMuted,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap,
                },
            });
        }

        foreach (var c in state.Clients)
        {
            var card = new ClientCardView(_store, c);
            _cards.Add(card);
            root.Children.Add(card.Root);
        }

        root.Children.Add(new TextBlock
        {
            Text = "Себестоимость часа сотрудника берётся из его плановой загрузки (вкладка «Сотрудники»). Ставка по умолчанию — ставка сотрудника, но её можно переопределить индивидуально для клиента.",
            FontSize = 11,
            Foreground = Theme.TextFaint,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 0),
        });

        var scroll = new ScrollViewer { Content = root, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _container.Content = scroll;
    }
}
