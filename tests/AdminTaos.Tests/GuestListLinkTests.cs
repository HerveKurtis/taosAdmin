using AdminTaos.Models;
using AdminTaos.Services;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AdminTaos.Tests;

/// <summary>L'onglet « Liste invités » ouvre l'app Google Script dans un nouvel onglet, pour tout le monde.</summary>
public class GuestListLinkTests : BunitContext
{
    [Theory]
    [InlineData("manager@taos.be")]
    [InlineData("marc@taos.be")]
    public async Task Menu_has_guest_list_opening_in_a_new_tab(string email)
    {
        var db = new InMemoryDataService();
        var who = (await db.GetAccountByEmailAsync(email))!;
        var fake = new FakeAuthClient();
        fake.PreRegister(who.Id, email, "pwd");
        var auth = new AuthState(fake, db);
        await auth.LoginAsync(email, "pwd");
        Services.AddSingleton<IDataService>(db);
        Services.AddSingleton(auth);

        var cut = Render<AdminTaos.Components.Sidebar>();

        var a = cut.Find("a.nav-guests");
        Assert.Contains("Liste invités", a.TextContent);
        Assert.StartsWith("https://script.google.com/macros/s/", a.GetAttribute("href"));
        Assert.Equal("_blank", a.GetAttribute("target"));
    }
}
