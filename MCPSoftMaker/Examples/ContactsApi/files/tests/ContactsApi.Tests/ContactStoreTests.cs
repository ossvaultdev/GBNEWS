using ContactsApi;
using Xunit;

namespace ContactsApi.Tests;

public class ContactStoreTests
{
    [Fact]
    public void Contacts_are_added_searched_changed_and_deleted()
    {
        var store = new ContactStore();
        var ada = store.Add(new ContactInput("Ada", "ada@example.com", null));
        store.Add(new ContactInput("Alan", "alan@example.com", "1"));
        Assert.Equal(ada, Assert.Single(store.Search("ADA")));
        Assert.Equal("Ada L.", store.Change(ada.Id, new ContactInput("Ada L.", "ada@example.com", ""))!.Name);
        Assert.Null(store.Change(99, new ContactInput("Nobody", "a@example.com", "")));
        Assert.True(store.Delete(ada.Id));
        Assert.Null(store.Find(ada.Id));
    }

    [Theory]
    [InlineData("", "a@example.com", "name")]
    [InlineData("Ada", "not an address", "email")]
    public void Wrong_values_are_refused(string name, string email, string field) =>
        Assert.Equal([field], ContactStore.Check(new ContactInput(name, email, null)).Keys);
}
