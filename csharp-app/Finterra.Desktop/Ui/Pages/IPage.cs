using System.Windows;

namespace Finterra.Desktop.Ui.Pages;

/// <summary>
/// Rebuild — структурное изменение (добавили/удалили строку): полностью пересобрать разметку.
/// RecomputeOnly — поменялось значение поля: обновить только производные подписи, не трогая
/// поля ввода, чтобы не терять фокус/позицию курсора во время печати.
/// </summary>
public interface IPage
{
    FrameworkElement Root { get; }
    void Rebuild();
    void RecomputeOnly();
}
