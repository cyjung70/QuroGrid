using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace Quro.Grid.E2E;

/// <summary>
/// GS-114..GS-118, GS-121 in the browser. Sample page /review: rows Cherry · (no name) · Banana · Date · Elder · Fig, columns
/// Name (required) · Kind (MaxLength 3) · Qty (Scale 2, Sum) · Note (read-only) · Open (Button, enabled when Active; row 2 is not active).
/// Row 2 has a Warning badge. Check column on, footer on, edit marks on, AutoMarkErrors on. ?lines=off hides the column lines.
/// </summary>
[Collection(SampleCollection.Name)]
public class GS_114_121_ReviewGridTests(SampleServer server) : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new() { Locale = "en-US" };

    private ILocator Rows => Page.Locator("[role=grid] .quro-body [role=row][data-row]");

    private ILocator Cell(int index, string field) => Rows.Nth(index).Locator($"[data-field={field}]");

    private async Task OpenAsync(string query = "")
    {
        await Page.GotoAsync($"{server.BaseUrl}/review{query}");
        await Page.WaitForSelectorAsync("[role=grid][data-quro-grid]");
    }

    private static Task<string> Css(ILocator el, string prop) =>
        el.EvaluateAsync<string>("(e, p) => getComputedStyle(e).getPropertyValue(p)", prop);

    [Fact]
    public async Task GS_114_RequiredEmpty_Yellow_UntilFilled()
    {
        await OpenAsync();
        var empty = Cell(1, "Name");
        await Expect(empty).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("quro-required"));
        Assert.NotEqual(await Css(Cell(0, "Name"), "background-color"), await Css(empty, "background-color"));

        await empty.ClickAsync();
        await Page.Keyboard.TypeAsync("Apple");
        await Page.Keyboard.PressAsync("Enter");

        await Expect(empty).Not.ToHaveClassAsync(new System.Text.RegularExpressions.Regex("quro-required"));
    }

    [Fact]
    public async Task GS_115_Badge_AndRowMark_InTheStateColumn()
    {
        await OpenAsync();
        var state = Rows.Nth(1).Locator(".quro-row-state");
        await Expect(state).ToHaveAttributeAsync("data-badge", "warning");
        await Expect(state).ToHaveAttributeAsync("title", "This row needs a check");

        await Page.GetByTestId("mark").ClickAsync();

        var first = Rows.Nth(0).Locator(".quro-row-state");
        await Expect(first).ToHaveAttributeAsync("data-mark", "error");
        await Expect(first).ToHaveAttributeAsync("title", "This row has an error");
        Assert.Equal("\"⚠\"", await first.EvaluateAsync<string>("e => getComputedStyle(e, '::before').content"));
    }

    [Fact]
    public async Task GS_116_Click_ChecksRows_HeaderChecksAll_RowStateUnchanged()
    {
        await OpenAsync();
        var box = Rows.Nth(0).Locator(".quro-row-check [role=checkbox]");

        await box.ClickAsync();
        await Expect(box).ToHaveAttributeAsync("aria-checked", "true");
        await Expect(Page.GetByTestId("checked")).ToHaveTextAsync("1");
        await Expect(Rows.Nth(0).Locator(".quro-row-state")).Not.ToHaveAttributeAsync("data-state", "updated");
        var header = Page.Locator(".quro-head .quro-row-check [role=checkbox]");
        await Expect(header).ToHaveAttributeAsync("aria-checked", "mixed");

        await header.ClickAsync();
        await Expect(Page.GetByTestId("checked")).ToHaveTextAsync("6");
        await Expect(header).ToHaveAttributeAsync("aria-checked", "true");

        await Cell(2, "Kind").ClickAsync();
        await Page.Keyboard.PressAsync("Control+Space");
        await Expect(Rows.Nth(2).Locator(".quro-row-check [role=checkbox]")).ToHaveAttributeAsync("aria-checked", "false");
        await Expect(Cell(2, "Kind")).ToHaveCSSAsync("outline-style", "solid");   // the active cell stays
    }

    [Fact]
    public async Task GS_117_DisabledButton_NoEvent()
    {
        await OpenAsync();
        var off = Cell(1, "Open");
        await Expect(off).ToHaveAttributeAsync("aria-disabled", "true");

        await off.Locator(".quro-button").ClickAsync(new() { Force = true });   // Playwright waits for aria-disabled elements otherwise
        await Cell(0, "Open").Locator(".quro-button").ClickAsync();

        await Expect(Page.GetByTestId("opened")).ToHaveTextAsync("Cherry");
    }

    [Fact]
    public async Task GS_118_TooLong_KeptAndMarked()
    {
        await OpenAsync();
        var kind = Cell(0, "Kind");

        await kind.ClickAsync();
        await Page.Keyboard.TypeAsync("ABCD");
        await Page.Keyboard.PressAsync("Enter");

        await Expect(kind).ToHaveTextAsync("ABCD");
        await Expect(kind).ToHaveAttributeAsync("aria-invalid", "true");
        await Expect(kind).ToHaveAttributeAsync("title", "The text is too long");
    }

    [Fact]
    public async Task GS_121_FooterStays_EditMarks_ColumnLines()
    {
        await OpenAsync();
        var foot = Page.Locator(".quro-foot");
        await Expect(Page.Locator("[data-footer-field=Qty]")).ToHaveTextAsync("210.00");
        var before = await foot.EvaluateAsync<double>("e => e.getBoundingClientRect().top");
        await Page.Locator("[role=grid]").EvaluateAsync("e => e.scrollTop = e.scrollHeight");
        await Page.WaitForFunctionAsync("() => document.querySelector('[role=grid]').scrollTop > 0");
        Assert.Equal(before, await foot.EvaluateAsync<double>("e => e.getBoundingClientRect().top"), 1);

        var nameHead = Page.Locator(".quro-header[data-field=Name]");
        Assert.Equal("\"✎\"", await nameHead.EvaluateAsync<string>("e => getComputedStyle(e, '::before').content"));
        Assert.Equal("none", await Page.Locator(".quro-header[data-field=Note]").EvaluateAsync<string>("e => getComputedStyle(e, '::before').content"));

        Assert.NotEqual("rgba(0, 0, 0, 0)", await Css(Cell(0, "Name"), "border-right-color"));
        await OpenAsync("?lines=off");
        Assert.Equal("rgba(0, 0, 0, 0)", await Css(Cell(0, "Name"), "border-right-color"));
    }
}
