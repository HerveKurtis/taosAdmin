using AdminTaos.Models;
using AdminTaos.Services;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AdminTaos.Tests;

/// <summary>
/// Tailles de vêtements et documents d'un membre de l'équipe : la personne les remplit elle-même
/// depuis son profil, l'admin depuis la fiche /m/team/{id}.
/// </summary>
public class StaffFilesTests : BunitContext
{
    readonly FakeStorageClient _storage = new();

    async Task<InMemoryDataService> SignIn(Account who, params Account[] others)
    {
        var db = new InMemoryDataService();
        if (await db.GetAccountAsync(who.Id) is null) await db.CreateAccountAsync(who);
        foreach (var o in others) await db.CreateAccountAsync(o);
        var fake = new FakeAuthClient();
        fake.PreRegister(who.Id, who.Email, "pwd");
        var auth = new AuthState(fake, db);
        await auth.LoginAsync(who.Email, "pwd");
        Services.AddSingleton<IDataService>(db);
        Services.AddSingleton(auth);
        Services.AddSingleton<IStorageClient>(_storage);
        return db;
    }

    static Account Collaborateur() => new() {
        Id = "acc-f", FullName = "Fanny F.", Email = "f@taos.be",
        Type = AccountType.Employee, Status = AccountStatus.Active,
        JobRoleIds = new() { SeedData.RoleServer } };

    static Account Admin() => new() {
        Id = "acc-adm2", FullName = "Admin B.", Email = "adm2@taos.be",
        Type = AccountType.Manager, Status = AccountStatus.Active };

    static StaffDocument Doc(string name, string by) => new() {
        Name = name, Path = $"documents/acc-f/{name}", Size = 1234,
        ContentType = "application/pdf", UploadedAt = DateTime.Now, UploadedBy = by };

    IRenderedComponent<AdminTaos.Pages.Manager.MEmployeeDetail> Detail(string id) =>
        Render<AdminTaos.Pages.Manager.MEmployeeDetail>(p => p.Add(x => x.Id, id));

    [Fact]
    public async Task Collaborateur_saves_own_clothing_sizes()
    {
        var db = await SignIn(Collaborateur());
        var cut = Render<AdminTaos.Pages.Employee.EProfile>();

        cut.Find("input.sz-top").Change("M");
        cut.Find("input.sz-bottom").Change("40");
        cut.Find("input.sz-shoe").Change(" 42 ");
        cut.Find("button.sz-save").Click();

        var saved = (await db.GetAccountAsync("acc-f"))!;
        Assert.Equal("M", saved.TopSize);
        Assert.Equal("40", saved.BottomSize);
        Assert.Equal("42", saved.ShoeSize);
    }

    [Fact]
    public async Task Admin_sees_and_edits_sizes_on_the_team_detail()
    {
        var who = Collaborateur(); who.TopSize = "S";
        var db = await SignIn(Admin(), who);
        var cut = Detail("acc-f");

        Assert.Equal("S", cut.Find("input.sz-top").GetAttribute("value"));
        cut.Find("input.sz-shoe").Change("39");
        cut.Find("button.sz-save").Click();

        var saved = (await db.GetAccountAsync("acc-f"))!;
        Assert.Equal("S", saved.TopSize);
        Assert.Equal("39", saved.ShoeSize);
    }

    [Fact]
    public async Task Admin_drops_a_file_on_a_team_member()
    {
        var db = await SignIn(Admin(), Collaborateur());
        var cut = Detail("acc-f");

        _storage.NextUpload = Doc("contrat.pdf", "");
        cut.Find("button.doc-upload").Click();

        var saved = (await db.GetAccountAsync("acc-f"))!;
        var d = Assert.Single(saved.Documents);
        Assert.Equal("contrat.pdf", d.Name);
        Assert.Equal("acc-adm2", d.UploadedBy);
        cut.WaitForAssertion(() =>
            Assert.Equal("https://files.test/documents/acc-f/contrat.pdf",
                cut.Find("a.doc-link").GetAttribute("href")));
    }

    [Fact]
    public async Task Collaborateur_drops_a_file_on_own_profile()
    {
        var db = await SignIn(Collaborateur());
        var cut = Render<AdminTaos.Pages.Employee.EProfile>();

        _storage.NextUpload = Doc("carte-id.jpg", "");
        cut.Find("button.doc-upload").Click();

        var saved = (await db.GetAccountAsync("acc-f"))!;
        Assert.Equal("carte-id.jpg", Assert.Single(saved.Documents).Name);
    }

    [Fact]
    public async Task Collaborateur_cannot_delete_a_file_the_admin_dropped()
    {
        var who = Collaborateur();
        who.Documents = new() { Doc("contrat.pdf", "acc-adm2"), Doc("moi.pdf", "acc-f") };
        await SignIn(who);
        var cut = Render<AdminTaos.Pages.Employee.EProfile>();

        var rows = cut.FindAll(".doc-row");
        Assert.Empty(rows.Single(r => r.TextContent.Contains("contrat.pdf")).QuerySelectorAll("button.doc-delete"));
        Assert.Single(rows.Single(r => r.TextContent.Contains("moi.pdf")).QuerySelectorAll("button.doc-delete"));
    }

    [Fact]
    public async Task Admin_deletes_a_file()
    {
        var who = Collaborateur();
        who.Documents = new() { Doc("moi.pdf", "acc-f") };
        var db = await SignIn(Admin(), who);
        var cut = Detail("acc-f");

        cut.Find("button.doc-delete").Click();

        Assert.Empty((await db.GetAccountAsync("acc-f"))!.Documents);
        Assert.Equal(new[] { "documents/acc-f/moi.pdf" }, _storage.Deleted);
    }

    [Fact]
    public async Task Cancelling_the_picker_changes_nothing()
    {
        var db = await SignIn(Admin(), Collaborateur());
        var cut = Detail("acc-f");

        cut.Find("button.doc-upload").Click();

        Assert.Empty((await db.GetAccountAsync("acc-f"))!.Documents);
    }

    [Fact]
    public async Task A_document_pointing_outside_the_persons_folder_is_ignored()
    {
        // La personne écrit elle-même sa fiche : elle pourrait y glisser le chemin du fichier
        // d'un collègue, pour que l'admin le supprime en croyant supprimer le sien.
        var who = Collaborateur();
        who.Documents = new() {
            new StaffDocument { Name = "piege.pdf", Path = "documents/acc-autre/contrat.pdf", UploadedBy = "acc-f" },
            new StaffDocument { Name = "remonte.pdf", Path = "documents/acc-f/../acc-autre/x.pdf", UploadedBy = "acc-f" } };
        await SignIn(Admin(), who);
        var cut = Detail("acc-f");

        Assert.Empty(cut.FindAll(".doc-row"));
        Assert.Empty(_storage.Deleted);
    }
}
