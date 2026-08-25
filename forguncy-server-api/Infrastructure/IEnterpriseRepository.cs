using ForguncyServerApi.Domain;

namespace ForguncyServerApi.Infrastructure;

public interface IEnterpriseRepository
{
    Task<IReadOnlyList<EnterpriseProfile>> FindByLookupAsync(string keyword, CancellationToken cancellationToken);

    Task<EnterpriseProfile?> FindByCreditCodeAsync(string creditCode, CancellationToken cancellationToken);
}
