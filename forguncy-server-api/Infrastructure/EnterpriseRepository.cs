using ForguncyServerApi.Domain;
using SqlSugar;

namespace ForguncyServerApi.Infrastructure;

public sealed class EnterpriseRepository : IEnterpriseRepository
{
    private readonly Func<SqlSugarClient> _clientFactory;

    public EnterpriseRepository(Func<SqlSugarClient> clientFactory)
    {
        _clientFactory = clientFactory ?? throw new ArgumentNullException(nameof(clientFactory));
    }

    public async Task<IReadOnlyList<EnterpriseProfile>> FindByLookupAsync(
        string keyword,
        CancellationToken cancellationToken)
    {
        if (keyword is null)
        {
            throw new ArgumentNullException(nameof(keyword));
        }

        cancellationToken.ThrowIfCancellationRequested();
        using var client = _clientFactory();
        var normalizedKeyword = keyword.Trim();
        var rows = await BuildLookupByKeywordQuery(client, normalizedKeyword).ToListAsync();
        cancellationToken.ThrowIfCancellationRequested();
        return rows.Select(MapProfile).ToArray();
    }

    public async Task<EnterpriseProfile?> FindByCreditCodeAsync(string creditCode, CancellationToken cancellationToken)
    {
        if (creditCode is null)
        {
            throw new ArgumentNullException(nameof(creditCode));
        }

        cancellationToken.ThrowIfCancellationRequested();
        using var client = _clientFactory();
        var normalizedCreditCode = creditCode.Trim();
        var row = await BuildLookupQuery(client, normalizedCreditCode)
            .SingleAsync();
        cancellationToken.ThrowIfCancellationRequested();
        if (row is null)
        {
            return null;
        }

        var profile = MapProfile(row);
        profile.Phone = await ReadPhoneAsync(client, normalizedCreditCode, cancellationToken);
        return profile;
    }

    private static async Task<string> ReadPhoneAsync(
        SqlSugarClient client,
        string creditCode,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var phone = await BuildPhoneLookupQuery(client, creditCode)
            .FirstAsync();
        cancellationToken.ThrowIfCancellationRequested();
        return phone ?? string.Empty;
    }

    private static ISugarQueryable<string?> BuildPhoneLookupQuery(SqlSugarClient client, string creditCode) =>
        client.Queryable<LandDemandRecord>()
            .Where(record => record.Creditcode == creditCode)
            .Select(record => record.Phone);

    private static ISugarQueryable<EnterpriseLookupRow> BuildLookupQuery(SqlSugarClient client, string creditCode) =>
        client.Queryable<EnterpriseRow>()
            .InnerJoin<RegionRow>((enterprise, region) => enterprise.CountyId == region.Id)
            .Where((enterprise, region) => enterprise.CreditCode == creditCode && enterprise.Scale == 1)
            .Select((enterprise, region) => new EnterpriseLookupRow
            {
                UserId = enterprise.Id,
                CreditCode = enterprise.CreditCode,
                BusinessName = enterprise.BusinessName,
                CountyName = region.Name,
                Region = enterprise.Region
            });

    private static ISugarQueryable<EnterpriseLookupRow> BuildLookupByKeywordQuery(
        SqlSugarClient client,
        string keyword) =>
        client.Queryable<EnterpriseRow>()
            .Where(enterprise =>
                enterprise.Scale == 1
                && (
                    enterprise.Telephone == keyword
                    || enterprise.CreditCode == keyword))
            .Select(enterprise => new EnterpriseLookupRow
            {
                UserId = enterprise.Id,
                CreditCode = enterprise.CreditCode,
                BusinessName = enterprise.BusinessName,
                CountyName = enterprise.CountyId,
                Region = enterprise.Region
            });

    [SugarTable("m_preliminary_list")]
    private sealed class EnterpriseRow
    {
        [SugarColumn(ColumnName = "id", IsPrimaryKey = true)]
        public int Id { get; set; }

        [SugarColumn(ColumnName = "businessName")]
        public string BusinessName { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "creditCode")]
        public string CreditCode { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "county")]
        public string CountyId { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "region")]
        public string Region { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "telephone")]
        public string Telephone { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "scale")]
        public int Scale { get; set; }
    }

    [SugarTable("yj_regioninfo")]
    private sealed class RegionRow
    {
        [SugarColumn(ColumnName = "id")]
        public string Id { get; set; } = string.Empty;

        [SugarColumn(ColumnName = "name")]
        public string Name { get; set; } = string.Empty;
    }

    private sealed class EnterpriseLookupRow
    {
        public int UserId { get; set; }

        public string CreditCode { get; set; } = string.Empty;

        public string BusinessName { get; set; } = string.Empty;

        public string CountyName { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;
    }

    private static EnterpriseProfile MapProfile(EnterpriseLookupRow row) => new()
    {
        UserId = row.UserId,
        CreditCode = row.CreditCode,
        BusinessName = row.BusinessName,
        CountyName = row.CountyName,
        Region = row.Region
    };
}
