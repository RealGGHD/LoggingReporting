using EHU.LoggingReporting.Tests.Pages;
using EHU.LoggingReporting.Tests.Core;
using Reqnroll;
using Shouldly;

namespace EHU.LoggingReporting.Tests.Steps;

[Binding]
public class EhuSteps
{
    private readonly EhuHomePage _page = new();

    [Given("user is on EHU homepage")]
    public void GivenUserIsOnEhuHomepage()
    {
        LoggerService.Log.Information("Opening EHU homepage");
        _page.OpenEnglishHome();
    }

    [When("user clicks About tab")]
    public void WhenUserClicksAboutTab()
    {
        LoggerService.Log.Information("Opening About page");
        _page.OpenAbout();
    }

    [Then("About page should be opened")]
    public void ThenAboutPageShouldBeOpened()
    {
        _page.IsAboutPageOpen().ShouldBeTrue("About page URL should contain 'about'.");
    }

    [When("user searches for {string}")]
    public void WhenUserSearchesFor(string query)
    {
        LoggerService.Log.Information("Searching EHU website for {Query}", query);
        _page.Search(query);
    }

    [Then("search results page should be opened")]
    public void ThenSearchResultsPageShouldBeOpened()
    {
        _page.IsSearchResultsPageOpen().ShouldBeTrue("Search results URL should contain the query string.");
    }

    [When("user changes language to {string}")]
    public void WhenUserChangesLanguageTo(string lang)
    {
        LoggerService.Log.Information("Changing EHU website language to {Language}", lang);

        if (lang.Equals("lt", StringComparison.OrdinalIgnoreCase))
        {
            _page.ChangeLanguageToLithuanian();
        }
        else
        {
            LoggerService.Log.Warning("Unsupported language '{Language}' requested, opening English homepage", lang);
            _page.OpenEnglishHome();
        }
    }

    [Then("Lithuanian version should be displayed")]
    public void ThenLithuanianVersionShouldBeDisplayed()
    {
        _page.IsLithuanianPageOpen().ShouldBeTrue("Lithuanian page URL should contain the Lithuanian host or path.");
    }

    [When("user opens contacts page")]
    public void WhenUserOpensContactsPage()
    {
        LoggerService.Log.Information("Opening Contacts page");
        _page.OpenContacts();
    }

    [Then("contact information should be visible")]
    public void ThenContactInformationShouldBeVisible()
    {
        _page.IsContactsPageOpen().ShouldBeTrue("Contacts page URL should contain 'contact'.");
        _page.HasContactInfo().ShouldBeTrue("Contacts page should contain an EHU email address or Lithuanian phone code.");
    }
}
