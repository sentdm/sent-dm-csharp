using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Sentdm.Core;

namespace Sentdm.Models.Profiles;

/// <summary>
/// **Deprecated.** This endpoint is replaced by `/v3/sender-profiles` and will be
/// removed in a future release. New integrations should use `/v3/sender-profiles`,
/// which models a profile's markets, compliance, brand, campaigns and billing explicitly.
///
/// <para>Checks setup prerequisites in order. A failure returns 400 at that step;
/// correct it and retry to check the remaining steps. An already onboarded profile
/// that passes the initial checks returns 200. Otherwise a successful request returns
/// 202 and starts background provisioning. Sent attempts to report the outcome to
/// `webHookUrl`. A 202 does not guarantee activation or callback delivery.</para>
///
/// <para>Requires admin role: a signed-in admin, or an API key issued with the admin
/// role. The key can be the organization's or the profile's own, and its account
/// must be an admin or owner of the profile, or of the organization it belongs to.
/// The key a new profile is issued is a developer key and is refused.</para>
///
/// <para>Live setup checks the following prerequisites. The last check applies only
/// to profiles that still need onboarding. Sandbox returns a simulated 202 after
/// access checks and skips provisioning.</para>
///
/// <para>- Profile must have a name, short name, and description (short name max
/// 50 characters, description max 5000) - webHookUrl must be supplied on the request
/// - A KYC form submission is required - A brand is required, either on the profile
/// or inherited from the parent organization - TCR applications must have at least
/// one campaign, own or inherited - Main destinations outside the US must satisfy
/// the applicable document groups - TCR applications must state whether they inherit
/// the organization's TCR brand and campaign</para>
///
/// <para>Outcome: - Successful onboarding sets the profile's public status to `approved`.
/// Check the brand, campaigns and channels separately for registration and availability.
/// - A profile can complete setup without WhatsApp. - If the callback does not arrive,
/// read the profile before retrying. A failed attempt can leave some setup steps complete.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
[Obsolete("deprecated")]
public record class ProfileCompleteParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ProfileID { get; init; }

    /// <summary>
    /// Public HTTPS callback. Local and private destinations, numeric host shortcuts
    /// and restricted ports are rejected.
    /// </summary>
    public required string WebHookUrl
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("webHookUrl");
        }
        init { this._rawBodyData.Set("webHookUrl", value); }
    }

    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
    public bool? Sandbox
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("sandbox");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("sandbox", value);
        }
    }

    public string? IdempotencyKey
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("Idempotency-Key");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawHeaderData.Set("Idempotency-Key", value);
        }
    }

    public string? XProfileID
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("x-profile-id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawHeaderData.Set("x-profile-id", value);
        }
    }

    public ProfileCompleteParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProfileCompleteParams(ProfileCompleteParams profileCompleteParams)
        : base(profileCompleteParams)
    {
        this.ProfileID = profileCompleteParams.ProfileID;

        this._rawBodyData = new(profileCompleteParams._rawBodyData);
    }
#pragma warning restore CS8618

    public ProfileCompleteParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProfileCompleteParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string profileID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ProfileID = profileID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ProfileCompleteParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string profileID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            profileID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["ProfileID"] = JsonSerializer.SerializeToElement(this.ProfileID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(ProfileCompleteParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.ProfileID?.Equals(other.ProfileID) ?? other.ProfileID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v3/profiles/{0}/complete", this.ProfileID)
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
