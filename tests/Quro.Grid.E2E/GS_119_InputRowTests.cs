using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace Quro.Grid.E2E;

/// <summary>
/// GS-119 in the browser. Sample page /entry: rows Cherry · Apple, columns Id (read-only, set by OnRowAdding) · Name · Qty (Sum) · Note,
/// an input row with the hint "Type here to add a line", Enter moves down. Rows are counted in the grid: the page's own counter
/// is drawn when OnRowAdding runs, before the row exists.
/// </summary>
[Collection(SampleCollection.Name)]
public class GS_119_InputRowTests(SampleServer server) : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new() { Locale = "en-US" };

    private ILocator Rows => Page.Locator("[role=grid] .quro-body [role=row][data-row]");

    private ILocator DataRows => Page.Locator("[role=grid] .quro-body [role=row][data-row]:not([data-row='0'])");

    private ILocator InputRow => Page.Locator("[role=grid] .quro-body [role=row][data-row='0']");

    private async Task OpenAsync()
    {
        await Page.GotoAsync($"{server.BaseUrl}/entry");
        await Page.WaitForSelectorAsync("[role=grid][data-quro-grid]");
    }

    [Fact]
    public async Task GS_119_TypeInInputRow_AddsRow_ThenNextInputRow()
    {
        await OpenAsync();
        await Expect(InputRow.Locator("[data-field=Name] .quro-input-hint")).ToHaveTextAsync("Type here to add a line");

        await InputRow.Locator("[data-field=Name]").ClickAsync();
        await Page.Keyboard.TypeAsync("Kiwi");
        await Page.Keyboard.PressAsync("Tab");

        await Expect(DataRows).ToHaveCountAsync(3);
        var added = Rows.Nth(2);
        await Expect(added.Locator("[data-field=Name]")).ToHaveTextAsync("Kiwi");
        await Expect(added.Locator("[data-field=Id]")).ToHaveTextAsync("3");
        await Expect(added.Locator("[data-field=Qty]")).ToHaveCSSAsync("outline-style", "solid");   // Tab went on in the new row

        await Page.Keyboard.TypeAsync("5");
        await Page.Keyboard.PressAsync("Enter");   // Enter goes down to the new input row
        await Expect(Page.Locator("[data-footer-field=Qty]")).ToHaveTextAsync("35");
        await Expect(InputRow.Locator("[data-field=Qty]")).ToHaveCSSAsync("outline-style", "solid");

        await Page.Keyboard.TypeAsync("7");
        await Page.Keyboard.PressAsync("Enter");
        await Expect(DataRows).ToHaveCountAsync(4);
        await Expect(Rows.Nth(3).Locator("[data-field=Qty]")).ToHaveTextAsync("7");
    }

    [Fact]
    public async Task GS_119_EscOrBlank_AddsNothing()
    {
        await OpenAsync();
        await InputRow.Locator("[data-field=Note]").ClickAsync();
        await Page.Keyboard.TypeAsync("x");
        await Page.Keyboard.PressAsync("Escape");
        await InputRow.Locator("[data-field=Name]").ClickAsync();
        await Page.Keyboard.PressAsync("F2");
        await Expect(InputRow.Locator(".quro-editor")).ToHaveValueAsync("");   // the hint is not editor text
        await Page.Keyboard.PressAsync("Enter");

        await Expect(DataRows).ToHaveCountAsync(2);
        await Expect(InputRow).ToHaveCountAsync(1);
    }
}
