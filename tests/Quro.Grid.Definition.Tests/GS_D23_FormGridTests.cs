namespace Quro.Grid.Definition.Tests;

// GS-D23: form layout up to 12 columns (A-87, QuroERP request G7). cols is a divisor of 12 (1, 2, 3, 4, 6, 12) and span is 0 to cols,
// as before. The loader fills FieldDef.GridSpan, the span on a 12-column grid (span × 12 / cols; 0 for hidden fields), so a
// consumer lays out every form on 12 columns. Old definitions (cols 1-4) load unchanged. Other cols are V-03 at the cols line.
public class GS_D23_FormGridTests
{
    private const string Screen = "sd/sd.so.entry.screen.toon";

    private static (string Text, DefinitionResult<ScreenDef> Result) Load(string cols, Func<string, string>? change = null)
    {
        var text = Golden.Read(Screen).Replace("  cols: 3", $"  cols: {cols}");
        if (change is not null)
            text = change(text);
        return (text, ScreenDefLoader.Load(Golden.PathOf(Screen), text));
    }

    [Fact]
    public void GS_D23_Cols3_GridSpanIsSpanTimesFour()
    {
        var form = Golden.Load(Screen).Value!.Form!;

        Assert.Equal(3, form.Cols);
        Assert.All(form.Fields, f => Assert.Equal(f.Span * 4, f.GridSpan));
        Assert.Contains(form.Fields, f => f.Type == FieldType.Hidden && f.GridSpan == 0);
    }

    [Theory]
    [InlineData("2", 6)]
    [InlineData("4", 3)]
    [InlineData("6", 2)]
    [InlineData("12", 1)]
    public void GS_D23_EveryDivisorOf12_Loads(string cols, int perSpan)
    {
        var (_, result) = Load(cols);

        Assert.Empty(result.Errors);
        var shown = result.Value!.Form!.Fields.Where(f => f.Span == 1).ToList();
        Assert.NotEmpty(shown);
        Assert.All(shown, f => Assert.Equal(perSpan, f.GridSpan));
    }

    [Fact]
    public void GS_D23_Cols12_SpanUpTo12()
    {
        var (_, result) = Load("12", t => t.Replace("remarks,sd.so.remarks,text,opt,200,\"\",\"\",\"\",2,", "remarks,sd.so.remarks,text,opt,200,\"\",\"\",\"\",12,"));

        Assert.Empty(result.Errors);
        Assert.Equal(12, result.Value!.Form!.Fields.Single(f => f.Id == "remarks").GridSpan);
    }

    [Theory]
    [InlineData("5")]
    [InlineData("8")]
    [InlineData("13")]
    [InlineData("0")]
    public void GS_D23_OtherCols_V03AtColsLine(string cols)
    {
        var (text, result) = Load(cols);

        Assert.Null(result.Value);
        Assert.Contains(result.Errors, e => e.Code == "V-03" && e.Line == Golden.LineIn(text, $"cols: {cols}"));
    }

    [Fact]
    public void GS_D23_SpanOverCols_StillV03()
    {
        var (text, result) = Load("2", t => t.Replace("remarks,sd.so.remarks,text,opt,200,\"\",\"\",\"\",2,", "remarks,sd.so.remarks,text,opt,200,\"\",\"\",\"\",3,"));

        Assert.Null(result.Value);
        Assert.Contains(result.Errors, e => e.Code == "V-03" && e.Line == Golden.LineIn(text, "remarks,sd.so.remarks"));
    }
}
