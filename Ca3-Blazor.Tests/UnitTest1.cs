using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace BlazorTests;

public class NewsTests : PageTest
{
    private string url = "https://sonniekearns.github.io/Ca3-Blazor/";

    [Test]
    public async Task TestPageLoads()
    {
        await Page.GotoAsync(url);

        await Expect(Page.Locator(".card-title").First)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TestSearch()
    {
        await Page.GotoAsync(url);

        await Page.Locator("#search").FillAsync("NASA");
        await Page.GetByText("Search", new() { Exact = true })
            .ClickAsync();

        await Expect(Page.Locator(".card-title").First)
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TestEmptySearch()
    {
        await Page.GotoAsync(url);

        await Page.Locator("#search").FillAsync("");
        await Page.GetByText("Search", new() { Exact = true })
            .ClickAsync();

        await Expect(Page.Locator(".alert-warning"))
            .ToHaveTextAsync("Please enter a search term.");
    }

    [Test]
    public async Task TestNextPage()
    {
        await Page.GotoAsync(url);

        await Page.GetByText("Next", new() { Exact = true })
            .ClickAsync();

        await Expect(Page.GetByText("Page 2", new() { Exact = true }))
            .ToBeVisibleAsync();
    }
}