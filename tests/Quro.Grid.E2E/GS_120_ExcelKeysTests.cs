namespace Quro.Grid.E2E;

/// <summary>
/// GS-120: Excel-style keys (A-89, QuroERP request G9). Shift+Enter commits and moves up (Enter down) or back (Enter right);
/// Ctrl+D fills down from the row above, or from the first row of a selected range, in one server call.
/// Sample /po-lines: rows 1..3, ItemCode A1001·A1002·A1003, Qty 10·5·3.
/// </summary>
public class GS_120_ExcelKeysTests(SampleServer server) : GridPageTest(server)
{
    [Fact]
    public async Task GS_120_ShiftEnter_DownMode_MovesUp()
    {
        await OpenAsync("?enter=down");
        await Cell(2, "Qty").ClickAsync();

        await Page.Keyboard.TypeAsync("7");
        await Page.Keyboard.PressAsync("Shift+Enter");

        await Expect(Cell(2, "Qty")).ToHaveTextAsync("7");
        await ExpectActiveAsync(1, "Qty");

        await Page.Keyboard.PressAsync("Shift+Enter");   // first row: stays
        await Page.WaitForTimeoutAsync(200);
        await ExpectActiveAsync(1, "Qty");
    }

    [Fact]
    public async Task GS_120_ShiftEnter_RightMode_MovesBack()
    {
        await OpenAsync();
        await Cell(1, "Qty").ClickAsync();

        await Page.Keyboard.TypeAsync("4");
        await Page.Keyboard.PressAsync("Shift+Enter");

        await Expect(Cell(1, "Qty")).ToHaveTextAsync("4");
        await ExpectActiveAsync(1, "ItemCode");
    }

    [Fact]
    public async Task GS_120_CtrlD_CopiesRowAbove_OneCall()
    {
        await OpenAsync();
        await Cell(2, "ItemCode").ClickAsync();
        await Page.WaitForTimeoutAsync(300);
        var before = InvokeFrames;

        await Page.Keyboard.PressAsync("Control+d");

        await Expect(Cell(2, "ItemCode")).ToHaveTextAsync("A1001");
        await Page.WaitForTimeoutAsync(300);
        Assert.Equal(1, InvokeFrames - before);
        await ExpectActiveAsync(2, "ItemCode");

        await Page.Keyboard.PressAsync("Control+z");
        await Expect(Cell(2, "ItemCode")).ToHaveTextAsync("A1002");
    }

    [Fact]
    public async Task GS_120_CtrlD_Range_FillsFromFirstRow()
    {
        await OpenAsync();
        await Cell(1, "ItemCode").ClickAsync();
        await Cell(3, "Qty").ClickAsync(new() { Modifiers = [Microsoft.Playwright.KeyboardModifier.Shift] });

        await Page.Keyboard.PressAsync("Control+d");

        await Expect(Cell(3, "ItemCode")).ToHaveTextAsync("A1001");
        await Expect(Cell(2, "ItemCode")).ToHaveTextAsync("A1001");
        await Expect(Cell(3, "Qty")).ToHaveTextAsync("10");
        await Expect(Cell(2, "Qty")).ToHaveTextAsync("10");
        await Expect(Cell(1, "LineNo")).ToHaveTextAsync("1");   // read-only, outside the range anyway
    }

    [Fact]
    public async Task GS_120_CtrlD_FirstRow_Nothing()
    {
        await OpenAsync();
        await Cell(1, "ItemCode").ClickAsync();
        await Page.WaitForTimeoutAsync(300);
        var before = InvokeFrames;

        await Page.Keyboard.PressAsync("Control+d");

        await Page.WaitForTimeoutAsync(300);
        Assert.Equal(0, InvokeFrames - before);
        await Expect(Status("changes")).ToHaveTextAsync("0");
    }
}
