using Boltzenberg.Functions.Storage;
using Boltzenberg.Functions.Storage.Documents;

namespace ApiTests.Fakes
{
    public class FakeAddressBookStore : IJsonStore<AddressBookDocument>
    {
        public List<AddressBookDocument> Docs { get; }
        public HashSet<string> FailUpdateIds { get; } = new();
        public bool FailOnReadAll { get; set; }

        public FakeAddressBookStore(IEnumerable<AddressBookDocument> docs) => Docs = docs.ToList();

        public Task<OperationResult<List<AddressBookDocument>>> ReadAllAsync(string appId)
            => Task.FromResult(FailOnReadAll
                ? new OperationResult<List<AddressBookDocument>>(ResultCode.GenericError, null, null)
                : new OperationResult<List<AddressBookDocument>>(ResultCode.Success, Docs.ToList(), null));

        public Task<OperationResult<AddressBookDocument>> UpdateAsync(AddressBookDocument entity)
        {
            if (FailUpdateIds.Contains(entity.id))
                return Task.FromResult(new OperationResult<AddressBookDocument>(ResultCode.PreconditionFailed, null, null));
            return Task.FromResult(new OperationResult<AddressBookDocument>(ResultCode.Success, entity, null));
        }

        public Task<OperationResult<AddressBookDocument>> CreateAsync(AddressBookDocument entity) => throw new NotImplementedException();
        public Task<OperationResult<AddressBookDocument>> ReadAsync(string appId, string docId) => throw new NotImplementedException();
        public Task<OperationResult<AddressBookDocument>> UpsertAsync(AddressBookDocument entity) => throw new NotImplementedException();
        public Task<OperationResult<AddressBookDocument>> DeleteAsync(AddressBookDocument entity) => throw new NotImplementedException();
        public Task<OperationResult<AddressBookDocument>> DeleteUnconditionallyAsync(string appId, string docId) => throw new NotImplementedException();
    }
}
