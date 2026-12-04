using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace Quro.Grid.E2E;

/// <summary>
/// GS-113: Link cell in the browser (A-81). Sample page /links: InvoiceNo is a Link cell with
/// Href "/links/invoice/{InvoiceNo}" (row 1 INV-001, row 2 empty), Supplier is editable.
/// The target page /links/invoice/{no} shows the number in [data-testid=invoice].
/// </summary>
[Collection(SampleCollection.Name)]
public class GS_113_LinkCellTests(SampleServer server) : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new() { Locale = "en-US" };

    private ILocator Cell(int row, string field) => Page.Locator($"[role=row][data-row='{row}'] [data-field='{field}']");

    private async Task ExpectActiveAsync(int row, string field)
    {
        var grid = Page.Locator("[role=grid][data-quro-grid]");
        await Expect(grid).ToHaveAttributeAsync("data-active-row", row.ToString());
        await Expect(grid).ToHaveAttributeAsync("data-active-field", field);
    }

    private async Task OpenAsync()
    {
        await Page.GotoAsync($"{server.BaseUrl}/links");
        await Page.WaitForSelectorAsync("[role=grid][data-quro-grid]");
    }

    private async Task EditSupplierAsync()
    {
        await Cell(1, "Supplier").ClickAsync();
        await Page.Keyboard.TypeAsync("Zeta");
        await Page.Keyboard.PressAsync("Tab");
        await Expect(Page.Locator("[data-testid=changes]")).ToHaveTextAsync("1");
    }

    [Fact]
    public async Task GS_113_ClickLink_NoChanges_Navigates()
    {
        await OpenAsync();
        var dialogs = 0;
        Page.Dialog += async (_, d) => { dialogs++; await d.DismissAsync(); };

        await Cell(1, "InvoiceNo").Locator("a.quro-link").ClickAsync();

        await Expect(Page).ToHaveURLAsync(new Regex("/links/invoice/INV-001$"));
        await Expect(Page.Locator("[data-testid=invoice]")).ToHaveTextAsync("INV-001");
        Assert.Equal(0, dialogs);
    }

    [Fact]
    public async Task GS_113_ClickLink_WithChanges_Confirms()
    {
        await OpenAsync();
        await EditSupplierAsync();
        var messages = new List<string>();
        var accept = false;
        Page.Dialog += async (_, d) =>
        {
            messages.Add(d.Message);
            if (accept) await d.AcceptAsync(); else await d.DismissAsync();
        };

        await Cell(1, "InvoiceNo").Locator("a.quro-link").ClickAsync();
        await Page.WaitForTimeoutAsync(500);
        Assert.Equal("You have unsaved changes. Leave this page?", Assert.Single(messages));
        Assert.EndsWith("/links", Page.Url);

        accept = true;
        await Cell(1, "InvoiceNo").Locator("a.quro-link").ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/links/invoice/INV-001$"));
        Assert.Equal(2, messages.Count);   // asked once per attempt, not twice
    }

    [Fact]
    public async Task GS_113_Enter_FollowsLink_NoEditor()
    {
        await OpenAsync();
        await Cell(1, "Supplier").ClickAsync();
        await Page.Keyboard.PressAsync("ArrowLeft");   // InvoiceNo cell, without clicking the link

        await Page.Keyboard.PressAsync("F2");
        await Page.Keyboard.TypeAsync("x");
        await Expect(Page.Locator(".quro-editor")).ToHaveCountAsync(0);   // not editable

        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page).ToHaveURLAsync(new Regex("/links/invoice/INV-001$"));
    }

    [Fact]
    public async Task GS_113_EmptyLinkCell_EnterAndClick_StayOnPage()
    {
        await OpenAsync();
        await Expect(Cell(2, "InvoiceNo").Locator("a")).ToHaveCountAsync(0);

        await Cell(2, "InvoiceNo").ClickAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Page.WaitForTimeoutAsync(300);

        Assert.EndsWith("/links", Page.Url);
        await ExpectActiveAsync(2, "InvoiceNo");   // Enter doesn't move off a link cell
    }

    [Fact]
    public async Task GS_113_ClickBesideText_OnlyFocuses()
    {
        await OpenAsync();
        var cell = Cell(1, "InvoiceNo");
        var box = await cell.BoundingBoxAsync();

        await Page.Mouse.ClickAsync(box!.X + box.Width - 4, box.Y + box.Height / 2);   // right edge, past the text
        await Page.WaitForTimeoutAsync(300);

        Assert.EndsWith("/links", Page.Url);
        await ExpectActiveAsync(1, "InvoiceNo");
    }
}
