using System.ComponentModel.DataAnnotations;

namespace Quro.Grid.Data.Tests;

/// <summary>
/// GS-118: length and decimal-place limits, and validation marks (A-86, QuroERP request G6).
/// A value longer than the column's MaxLength or with more decimals than its Scale is kept, and the cell gets an Error mark the data set
/// owns. Validate reports both. With AutoMarkErrors on, Validate also marks every error cell and clears the marks it set that no longer
/// apply; editing a cell with such a mark checks that cell again. Marks the app set with SetCellMark are never touched.
/// </summary>
public class GS_118_LimitMarksTests
{
    public sealed class Line
    {
        public int Id { get; set; }
        [MaxLength(3)] public string? Code { get; set; }
        [Required] public string? Name { get; set; }
        public decimal Price { get; set; }
        public decimal? Qty { get; set; }
    }

    private static QuroDataSet<Line> Lines()
    {
        var ds = new QuroDataSet<Line>();
        ds.Load([new Line { Id = 1, Code = "AB", Name = "Apple", Price = 1.5m }]);
        ds.SetColumn(ds.GetColumn("Price") with { Scale = 2 });
        return ds;
    }

    [Fact]
    public void GS_118_TooLong_KeptAndMarked()
    {
        var ds = Lines();
        var row = ds.RowKeys[0];

        ds.SetValue(row, "Code", "ABCD");

        Assert.Equal("ABCD", ds.GetValue(row, "Code"));
        Assert.Equal(new CellMark(CellMarkLevel.Error, ValidationKeys.MaxLength), ds.GetCellMark(row, "Code"));

        ds.SetValue(row, "Code", "ABC");
        Assert.Null(ds.GetCellMark(row, "Code"));
    }

    [Fact]
    public void GS_118_TooManyDecimals_Marked_TrailingZerosAllowed()
    {
        var ds = Lines();
        var row = ds.RowKeys[0];

        ds.SetValue(row, "Price", 1.234m);
        Assert.Equal(new CellMark(CellMarkLevel.Error, ValidationKeys.Scale), ds.GetCellMark(row, "Price"));

        ds.SetValue(row, "Price", 1.2300m);
        Assert.Null(ds.GetCellMark(row, "Price"));
    }

    [Fact]
    public void GS_118_Validate_ReportsLimits()
    {
        var ds = Lines();
        var row = ds.RowKeys[0];
        ds.SetValue(row, "Code", "ABCD");
        ds.SetValue(row, "Price", 0.001m);

        Assert.Equal(
            [new ValidationError(row, "Code", ValidationKeys.MaxLength), new ValidationError(row, "Price", ValidationKeys.Scale)],
            ds.Validate().Errors.OrderBy(e => e.Field));
    }

    [Fact]
    public void GS_118_AppMark_NotTouched()
    {
        var ds = Lines();
        var row = ds.RowKeys[0];
        var app = new CellMark(CellMarkLevel.Warning, "app.code");
        ds.SetCellMark(row, "Code", app);

        ds.SetValue(row, "Code", "ABCD");
        Assert.Equal(app, ds.GetCellMark(row, "Code"));
        ds.SetValue(row, "Code", "A");
        Assert.Equal(app, ds.GetCellMark(row, "Code"));
    }

    [Fact]
    public void GS_118_Undo_RechecksMark()
    {
        var ds = Lines();
        var row = ds.RowKeys[0];
        ds.SetValue(row, "Code", "ABCD");

        Assert.True(ds.Undo());
        Assert.Null(ds.GetCellMark(row, "Code"));
        Assert.True(ds.Redo());
        Assert.Equal(ValidationKeys.MaxLength, ds.GetCellMark(row, "Code")?.MessageKey);

        ds.RevertRow(row);
        Assert.Null(ds.GetCellMark(row, "Code"));
    }

    [Fact]
    public void GS_118_AutoMarkErrors_Off_ValidateMarksNothing()
    {
        var ds = Lines();
        var row = ds.RowKeys[0];
        ds.SetValue(row, "Name", "");

        Assert.False(ds.AutoMarkErrors);
        Assert.False(ds.Validate().IsValid);
        Assert.Null(ds.GetCellMark(row, "Name"));
    }

    [Fact]
    public void GS_118_AutoMarkErrors_ValidateMarksAndClears()
    {
        var ds = Lines();
        ds.AutoMarkErrors = true;
        var row = ds.RowKeys[0];
        var added = ds.AddRow(new Line { Id = 2, Name = "Pear" });
        ds.SetRule("Qty", new FieldRule { Min = 1 });
        ds.SetValue(row, "Name", "");
        ds.SetValue(added, "Qty", 0m);

        ds.Validate();
        Assert.Equal(new CellMark(CellMarkLevel.Error, ValidationKeys.Required), ds.GetCellMark(row, "Name"));
        Assert.Equal(new CellMark(CellMarkLevel.Error, ValidationKeys.Min), ds.GetCellMark(added, "Qty"));

        ds.SetValue(added, "Qty", 1m);   // a marked cell is checked again when it changes
        Assert.Null(ds.GetCellMark(added, "Qty"));

        ds.RevertRow(row);               // no longer a change: the next Validate clears its marks
        Assert.True(ds.Validate().IsValid);
        Assert.Null(ds.GetCellMark(row, "Name"));
    }

    [Fact]
    public void GS_118_AutoMarkErrors_FixingUnmarkedOtherCell_NoNewMark()
    {
        var ds = Lines();
        ds.AutoMarkErrors = true;
        var row = ds.RowKeys[0];

        ds.SetValue(row, "Name", "");   // not marked until Validate
        Assert.Null(ds.GetCellMark(row, "Name"));

        ds.Validate();
        ds.SetValue(row, "Name", " ");   // still empty: the mark stays
        Assert.Equal(ValidationKeys.Required, ds.GetCellMark(row, "Name")?.MessageKey);
        ds.SetValue(row, "Name", "Kiwi");
        Assert.Null(ds.GetCellMark(row, "Name"));
    }

    [Fact]
    public void GS_118_AutoMarkErrors_AppMarkWins()
    {
        var ds = Lines();
        ds.AutoMarkErrors = true;
        var row = ds.RowKeys[0];
        var app = new CellMark(CellMarkLevel.Warning, "app.name");
        ds.SetValue(row, "Name", "");
        ds.SetCellMark(row, "Name", app);

        ds.Validate();

        Assert.Equal(app, ds.GetCellMark(row, "Name"));
    }
}
