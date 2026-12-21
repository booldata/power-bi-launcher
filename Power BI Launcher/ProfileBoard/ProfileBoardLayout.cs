using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace PowerBILauncher;

/// <summary>
/// Equal-width profile card grid (max 5 columns) inside a ScrollViewer host.
/// Cards grow from <see cref="CardMinWidth"/> up to <see cref="CardMaxWidth"/>;
/// the board itself stops at <see cref="MaxContentWidth"/>.
/// </summary>
public static class ProfileBoardLayout
{
    public const double CardMinWidth = 240;
    public const double CardMaxWidth = 340;
    public const double CardGap = 16;
    public const int MaxColumns = 5;
    public const double CardMinHeight = 120;

    /// <summary>
    /// Widest board: five <see cref="CardMaxWidth"/> cards plus the gaps between them.
    /// </summary>
    public static double MaxContentWidth =>
        (MaxColumns * CardMaxWidth) + ((MaxColumns - 1) * CardGap);

    /// <summary>
    /// How many equal-width columns fit in <paramref name="availableWidth"/>
    /// (<c>n*CardMinWidth + (n-1)*CardGap &lt;= availableWidth</c>).
    /// </summary>
    public static int ColumnsThatFit(double availableWidth)
    {
        if (availableWidth <= 0)
        {
            return 1;
        }

        return System.Math.Max(
            1,
            (int)System.Math.Floor((availableWidth + CardGap) / (CardMinWidth + CardGap)));
    }

    /// <summary>
    /// Content width used for column math: the scroller width, capped at
    /// <see cref="MaxContentWidth"/>.
    /// </summary>
    public static double LayoutWidth(double availableWidth) =>
        System.Math.Min(System.Math.Max(0, availableWidth), MaxContentWidth);

    public static int ColumnCount(int cardCount, double availableWidth)
    {
        double layoutWidth = LayoutWidth(availableWidth);
        int count = System.Math.Max(cardCount, 1);
        return System.Math.Min(MaxColumns, System.Math.Min(count, ColumnsThatFit(layoutWidth)));
    }

    public static double CardWidth(int columns, double availableWidth)
    {
        if (columns <= 0)
        {
            return 0;
        }

        double layoutWidth = LayoutWidth(availableWidth);
        double fill = (layoutWidth - ((columns - 1) * CardGap)) / columns;
        if (ColumnsThatFit(layoutWidth) == 1)
        {
            // Compact window: a lone column fills it, in line with the header above.
            return System.Math.Max(0, fill);
        }

        return System.Math.Min(CardMaxWidth, System.Math.Max(0, fill));
    }

    /// <summary>
    /// Width the card grid occupies after capping card and board size.
    /// </summary>
    public static double GridWidth(int cardCount, double availableWidth)
    {
        if (cardCount <= 0)
        {
            return LayoutWidth(availableWidth);
        }

        int columns = ColumnCount(cardCount, availableWidth);
        return (columns * CardWidth(columns, availableWidth)) + ((columns - 1) * CardGap);
    }

    /// <summary>
    /// Width shared by the page header and the card grid. Never below two cards, so a
    /// board with one profile keeps its header actions and starts at the title's left edge.
    /// </summary>
    public static double StageWidth(int cardCount, double availableWidth) =>
        GridWidth(System.Math.Max(2, cardCount), availableWidth);

    public static void Apply(Grid board, IReadOnlyList<Button> cards, double availableWidth)
    {
        if (availableWidth <= 0 || board is null)
        {
            return;
        }

        int count = cards.Count;
        board.Width = GridWidth(count, availableWidth);
        board.HorizontalAlignment = HorizontalAlignment.Left;

        if (count == 0)
        {
            if (board.ColumnDefinitions.Count > 0 || board.RowDefinitions.Count > 0)
            {
                board.ColumnDefinitions.Clear();
                board.RowDefinitions.Clear();
            }

            return;
        }

        int cols = ColumnCount(count, availableWidth);
        int rows = (count + cols - 1) / cols;

        // Avoid ColumnDefinitions.Clear on every resize pixel - that thrash native-crashes WinUI
        // (0xc0000409) when SizeChanged fires in a tight loop.
        bool structureChanged =
            board.ColumnDefinitions.Count != cols ||
            board.RowDefinitions.Count != rows;


        if (structureChanged)
        {
            board.ColumnDefinitions.Clear();
            board.RowDefinitions.Clear();

            for (int c = 0; c < cols; c++)
            {
                board.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(1, GridUnitType.Star)
                });
            }

            for (int r = 0; r < rows; r++)
            {
                board.RowDefinitions.Add(new RowDefinition
                {
                    Height = GridLength.Auto
                });
            }
        }

        for (int i = 0; i < count; i++)
        {
            Button card = cards[i];
            int row = i / cols;
            int col = i % cols;
            Grid.SetRow(card, row);
            Grid.SetColumn(card, col);

            double left = col == 0 ? 0 : CardGap / 2;
            double right = col == cols - 1 ? 0 : CardGap / 2;
            double top = row == 0 ? 0 : CardGap / 2;
            double bottom = row == rows - 1 ? 0 : CardGap / 2;
            card.Margin = new Thickness(left, top, right, bottom);
            card.MinHeight = CardMinHeight;
            card.HorizontalAlignment = HorizontalAlignment.Stretch;
        }

    }
}
