using Newtonsoft.Json;

namespace ForguncyServerApi.Application;

public sealed record LandDemandWriteRequest
{
    private static readonly IReadOnlyDictionary<string, string> LegacyParkValues =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["330200"] = "宁波市",
            ["330203"] = "海曙区",
            ["330205"] = "江北区",
            ["330206"] = "北仑区",
            ["330211"] = "镇海区",
            ["330212"] = "鄞州区",
            ["330213"] = "奉化区",
            ["330225"] = "象山县",
            ["330226"] = "宁海县",
            ["330262"] = "高新区",
            ["330281"] = "余姚市",
            ["330282"] = "慈溪市",
            ["3302821"] = "前湾新区"
        };

    public string? Area { get; init; }
    public decimal? BuildingArea { get; init; }
    public string? ExpectPark { get; init; }
    public string? ExpectTime { get; init; }
    public string? IsDeploy { get; init; }
    public string? DeployPark { get; init; }
    public string? IsSpecialuse { get; init; }
    public string? DeployLandtype { get; init; }
    public decimal? DeployHeight { get; init; }
    public decimal? DeployWeight { get; init; }
    public decimal? Investment { get; init; }
    public string? ProjectHydm { get; init; }
    public string? Keyindustry { get; init; }
    public string? Futureindustry { get; init; }
    public decimal? PredYs { get; init; }
    public decimal? PredTax { get; init; }
    public decimal? PredRdex { get; init; }
    public decimal? PredUnitenergy { get; init; }
    public decimal? TaxYear { get; init; }
    public string? TaxAnnex { get; init; }
    public string? Projectdata { get; init; }
    public string? Contact { get; init; }
    public string? Office { get; init; }
    public string? Phone { get; init; }
    public string? Landusedemand { get; init; }

    public LandDemandWriteRequest Normalize() =>
        this with
        {
            Area = Normalize(Area),
            ExpectPark = NormalizePark(ExpectPark),
            ExpectTime = Normalize(ExpectTime),
            IsDeploy = Normalize(IsDeploy),
            DeployPark = NormalizeParks(DeployPark),
            IsSpecialuse = Normalize(IsSpecialuse),
            DeployLandtype = Normalize(DeployLandtype),
            ProjectHydm = Normalize(ProjectHydm),
            Keyindustry = Normalize(Keyindustry),
            Futureindustry = Normalize(Futureindustry),
            TaxAnnex = Normalize(TaxAnnex),
            Projectdata = Normalize(Projectdata),
            Contact = Normalize(Contact),
            Office = Normalize(Office),
            Phone = Normalize(Phone),
            Landusedemand = Normalize(Landusedemand)
        };

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value!.Trim();

    private static string? NormalizePark(string? value)
    {
        var normalized = Normalize(value);
        if (normalized is null)
        {
            return null;
        }

        return LegacyParkValues.TryGetValue(normalized, out var parkName)
            ? parkName
            : normalized;
    }

    private static string? NormalizeParks(string? value)
    {
        var normalized = Normalize(value);
        if (normalized is null)
        {
            return null;
        }

        var parks = normalized
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizePark)
            .Where(park => park is not null)
            .Select(park => park!)
            .ToArray();

        return parks.Length == 0 ? null : string.Join(",", parks);
    }
}

public sealed record LandDemandResponse
{
    [JsonProperty("businessname")]
    public string Businessname { get; init; } = string.Empty;

    [JsonProperty("creditcode")]
    public string Creditcode { get; init; } = string.Empty;

    [JsonProperty("county")]
    public string County { get; init; } = string.Empty;

    [JsonProperty("region")]
    public string Region { get; init; } = string.Empty;

    [JsonProperty("area")]
    public string? Area { get; init; }

    [JsonProperty("building_area")]
    public decimal? BuildingArea { get; init; }

    [JsonProperty("expect_park")]
    public string? ExpectPark { get; init; }

    [JsonProperty("expect_time")]
    public string? ExpectTime { get; init; }

    [JsonProperty("is_deploy")]
    public string? IsDeploy { get; init; }

    [JsonProperty("deploy_park")]
    public string? DeployPark { get; init; }

    [JsonProperty("is_specialuse")]
    public string? IsSpecialuse { get; init; }

    [JsonProperty("deploy_landtype")]
    public string? DeployLandtype { get; init; }

    [JsonProperty("deploy_height")]
    public decimal? DeployHeight { get; init; }

    [JsonProperty("deploy_weight")]
    public decimal? DeployWeight { get; init; }

    [JsonProperty("investment")]
    public decimal? Investment { get; init; }

    [JsonProperty("project_hydm")]
    public string? ProjectHydm { get; init; }

    [JsonProperty("keyindustry")]
    public string? Keyindustry { get; init; }

    [JsonProperty("futureindustry")]
    public string? Futureindustry { get; init; }

    [JsonProperty("pred_ys")]
    public decimal? PredYs { get; init; }

    [JsonProperty("pred_tax")]
    public decimal? PredTax { get; init; }

    [JsonProperty("pred_rdex")]
    public decimal? PredRdex { get; init; }

    [JsonProperty("pred_unitenergy")]
    public decimal? PredUnitenergy { get; init; }

    [JsonProperty("tax_year")]
    public decimal? TaxYear { get; init; }

    [JsonProperty("tax_annex")]
    public string? TaxAnnex { get; init; }

    [JsonProperty("projectdata")]
    public string? Projectdata { get; init; }

    [JsonProperty("contact")]
    public string? Contact { get; init; }

    [JsonProperty("office")]
    public string? Office { get; init; }

    [JsonProperty("phone")]
    public string? Phone { get; init; }

    [JsonProperty("landusedemand")]
    public string? Landusedemand { get; init; }

    [JsonProperty("updatetime")]
    public string? Updatetime { get; init; }
}

public enum LandDemandOperationStatus
{
    Success,
    EnterpriseNotFound,
    NotFound,
    Exists,
    InvalidRequest
}

public sealed record LandDemandOperationResult(
    LandDemandOperationStatus Status,
    LandDemandResponse? Record);

public sealed record LandDemandValidationError(string Field, string Message);
