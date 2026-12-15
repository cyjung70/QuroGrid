namespace Quro.Grid.Data.Tests;

/// <summary>
/// GS-115: row marks (A-83, QuroERP request G3). The app marks a whole row with a level and a message key; the grid shows it at the
/// front of the row. Like cell marks, a row mark is not a change, not in the undo history and gone after Load.
/// </summary>
public class GS_115_RowMarkTests
{
    private static QuroDataSet<PoLine> Lines()
    {
        var ds = new QuroDataSet<PoLine>();
        ds.Load([new PoLine { LineNo = 1, ItemCode = "A" }, new PoLine { LineNo = 2, ItemCode = "B" }]);
        return ds;
    }

    [Fact]
    public void GS_115_SetRowMark_GetAndClear()
    {
        var ds = Lines();
        var row = ds.RowKeys[0];
        var revision = ds.GetRevision(row);
        var mark = new CellMark(CellMarkLevel.Warning, "app.stock.low");

        ds.SetRowMark(row, mark);

        Assert.Equal(mark, ds.GetRowMark(row));
        Assert.Null(ds.GetRowMark(ds.RowKeys[1]));
        Assert.True(ds.GetRevision(row) > revision);   // the grid redraws only this row
        Assert.False(ds.HasChanges);
        Assert.False(ds.CanUndo);

        ds.SetRowMark(row, null);
        Assert.Null(ds.GetRowMark(row));
    }

    [Fact]
    public void GS_115_Load_ClearsRowMarks()
    {
        var ds = Lines();
        ds.SetRowMark(ds.RowKeys[0], new CellMark(CellMarkLevel.Error, "app.x"));

        ds.Load([new PoLine { LineNo = 1, ItemCode = "A" }]);

        Assert.Null(ds.GetRowMark(ds.RowKeys[0]));
    }

    [Fact]
    public void GS_115_UnknownRow_Throws()
    {
        var ds = Lines();

        Assert.Throws<KeyNotFoundException>(() => ds.SetRowMark(999, null));
        Assert.Throws<KeyNotFoundException>(() => ds.GetRowMark(999));
    }
}
