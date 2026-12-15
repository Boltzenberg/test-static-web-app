using Boltzenberg.Functions.Storage;
using Boltzenberg.Functions.Storage.Documents;

namespace Boltzenberg.Functions.Domain
{
    public record ClearReceivedResult(int Cleared, int Failed);

    public static class AddressBookHolidayCards
    {
        // Clears HolidayCardReceived on every entry that has it set. Each update uses the
        // entry's etag, so an entry edited concurrently counts as Failed rather than being overwritten.
        // Returns null if the entries could not be read.
        public static async Task<ClearReceivedResult?> ClearReceivedAsync(IJsonStore<AddressBookDocument> store)
        {
            var all = await store.ReadAllAsync(AddressBookDocument.PartitionKey);
            if (all.Code != ResultCode.Success || all.Entity == null)
            {
                return null;
            }

            int cleared = 0, failed = 0;
            foreach (var doc in all.Entity.Where(d => d.HolidayCardReceived == true))
            {
                doc.HolidayCardReceived = false;
                var r = await store.UpdateAsync(doc);
                if (r.Code == ResultCode.Success) cleared++; else failed++;
            }

            return new ClearReceivedResult(cleared, failed);
        }
    }
}
