using System.Windows;
using System.Windows.Controls;

namespace Svoyak;

internal static class QuestionBoard
{
    public static void Reset(Grid grid, IReadOnlyList<Topic> topics, int topicWidth, int questionMinWidth, int rowHeight)
    {
        grid.Children.Clear();
        grid.ColumnDefinitions.Clear();
        grid.RowDefinitions.Clear();
        if (topics.Count == 0) return;

        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(topicWidth) });
        int questionColumns = topics.Max(topic => topic.Questions.Count);
        for (int column = 0; column < questionColumns; column++)
            grid.ColumnDefinitions.Add(new ColumnDefinition { MinWidth = questionMinWidth });
        for (int row = 0; row < topics.Count; row++)
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(rowHeight) });
    }

    public static void AddCell(Grid grid, UIElement cell, int column, int row)
    {
        Grid.SetColumn(cell, column);
        Grid.SetRow(cell, row);
        grid.Children.Add(cell);
    }
}
