using ApiTests.Fakes;
using Boltzenberg.Functions.Domain;
using Boltzenberg.Functions.Storage.Documents;
using Xunit;

namespace ApiTests.Domain
{
    public class AddressBookHolidayCardsTests
    {
        private static AddressBookDocument Doc(string id, bool? received)
            => new AddressBookDocument { id = id, HolidayCardReceived = received, HolidayCard = "Yes" };

        [Fact]
        public void Entry_DefaultsToNotReceived()
        {
            Assert.False(new AddressBookEntry().HolidayCardReceived);
        }

        [Fact]
        public async Task ClearReceived_ClearsOnlyFlaggedEntries()
        {
            var store = new FakeAddressBookStore(new[] { Doc("a", true), Doc("b", false), Doc("c", null), Doc("d", true) });
            var result = await AddressBookHolidayCards.ClearReceivedAsync(store);
            Assert.Equal(new ClearReceivedResult(2, 0), result);
            Assert.All(store.Docs, d => Assert.NotEqual(true, d.HolidayCardReceived));
        }

        [Fact]
        public async Task ClearReceived_LeavesHolidayCardUntouched()
        {
            var store = new FakeAddressBookStore(new[] { Doc("a", true) });
            await AddressBookHolidayCards.ClearReceivedAsync(store);
            Assert.Equal("Yes", store.Docs[0].HolidayCard);
        }

        [Fact]
        public async Task ClearReceived_CountsFailedUpdates()
        {
            var store = new FakeAddressBookStore(new[] { Doc("a", true), Doc("b", true) });
            store.FailUpdateIds.Add("b");
            var result = await AddressBookHolidayCards.ClearReceivedAsync(store);
            Assert.Equal(new ClearReceivedResult(1, 1), result);
        }

        [Fact]
        public async Task ClearReceived_ReturnsNullWhenReadFails()
        {
            var store = new FakeAddressBookStore(Array.Empty<AddressBookDocument>()) { FailOnReadAll = true };
            Assert.Null(await AddressBookHolidayCards.ClearReceivedAsync(store));
        }
    }
}
