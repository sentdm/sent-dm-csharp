using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Models.Channels.Markets;

/// <summary>
/// Supplies the market's identity or its answers, and its documents, and answers
/// with the market as stored — the same shape `GET` on this path returns.
///
/// <para>| To change | Send | | --- | --- | | a `brand` value (US `TEN_DLC`) | `compliance.brand`,
/// as below | | a registration sent back for correction | `compliance.brand` — the
/// identity is accepted even once filed, and the registration goes back for review
/// | | an answer, in any market | `compliance.&lt;key&gt;`, a key `GET /v3/channels/{channel}/{country}/compliance`
/// lists | | a document, in any market | a multipart file named after the document's
/// key | | a campaign | `PATCH /v3/channels/sms/US/TEN_DLC/campaigns/{id}` — `compliance.campaign`
/// here is `400` | | the numbers | `POST /v3/channels/{channel}/{country}/{type}/numbers`
/// — `numbers` here is `400` |</para>
///
/// <para>## Partial, at every level</para>
///
/// <para>**An omitted key is left alone. An explicit `null` clears it.** Those are
/// different requests, so `{}` changes nothing and is refused rather than silently
/// accepted, and correcting one field does not blank the others.</para>
///
/// <para>```json { "compliance": { "brand": { "contact_phone": "+12125550123" } }
/// } ```</para>
///
/// <para>| Body | Effect | | --- | --- | | `"brand": { … }` | supplies or corrects
/// the identity, and takes one of your own | | `"brand": { "field": null }` | clears
/// that field of your own; a field the brand must have is `400` | | `"brand": { "inherit":
/// true }` | runs on your organization's, giving up your own: `409` once it is in
/// review or has campaigns, `400` for an organization | | `"brand": null` | the
/// same thing, said the short way | | key omitted | left exactly as it is |</para>
///
/// <para>The brand read on this path, its `id` and `vetting` included, can be sent
/// back unchanged: both are read-only and ignored.</para>
///
/// <para>## Every other market</para>
///
/// <para>Markets that register with no regime have no brand or campaign: `compliance.brand`
/// and `compliance.campaign` are `400` there. Their compliance is the answers their
/// requirements list, each directly under `compliance` by its key, and their documents.</para>
///
/// <para>```json { "compliance": { "website": "https://example.com" } } ```</para>
///
/// <para>The same partial rules apply: an omitted answer is left as saved and `null`
/// clears one, and a group is amended member by member the same way (a list is replaced
/// whole). The answers are checked whole, so clearing a required one is `400`. They
/// can change while the request is a draft or has been sent back for changes; while
/// it waits for review or once it is live, `409`. Saving does not send a request
/// that was sent back for changes for review again.</para>
///
/// <para>US `TEN_DLC` takes the answers to its own fields the same way, directly
/// under `compliance` beside `brand`.</para>
///
/// <para>## Documents</para>
///
/// <para>Send `multipart/form-data` with **each file named after the compliance key
/// it satisfies** — the key `GET /v3/channels/{channel}/{country}/compliance` lists.
/// A file that matches no document the market asks for is `400` naming the keys that
/// would, and a file the upload rules refuse (empty, too large, an unsupported type)
/// is `422`. `compliance` may ride in the same form as a text part holding its JSON.</para>
///
/// <para>## What it will refuse</para>
///
/// <para>**A filed identity is `409`.** Once the registration has gone to The Campaign
/// Registry they hold a copy, and a local change would diverge from it silently.
/// The exception is a registration sent back for correction: the identity is accepted,
/// and the registration goes back for review. Refiling it with The Campaign Registry
/// stays with Sent.</para>
///
/// <para>**Answers or documents for a request in review or live are `409`**: they
/// change only while the request is a draft or sent back for changes.</para>
///
/// <para>Nothing is submitted to a regime here. Send `x-profile-id` with an organization
/// key to write one of your profiles' markets.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class MarketUpdateParams : ParamsBase
{
    public JsonElement RawBodyData { get; private init; }

    public required string Channel { get; init; }

    public required string Country { get; init; }

    public string? Type { get; init; }

    /// <summary>
    /// Base for v3 request DTOs. The API key is not bound here: CustomerV3AuthenticationHandler
    /// reads it from the headers and endpoints read the customer from the CustomerId
    /// claim. An endpoint that takes no input uses FastEndpoints' EmptyRequest,
    /// because a request DTO with nothing to bind fails on its first request.
    /// </summary>
    public required Body Body
    {
        get { return WrappedJsonSerializer.GetNotNullClass<Body>(this.RawBodyData, "RawBodyData"); }
        init { this.RawBodyData = JsonSerializer.SerializeToElement(value); }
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

    public MarketUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MarketUpdateParams(MarketUpdateParams marketUpdateParams)
        : base(marketUpdateParams)
    {
        this.Channel = marketUpdateParams.Channel;
        this.Country = marketUpdateParams.Country;
        this.Type = marketUpdateParams.Type;

        this.RawBodyData = marketUpdateParams.RawBodyData;
    }
#pragma warning restore CS8618

    public MarketUpdateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MarketUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData,
        string channel,
        string country,
        string type
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
        this.Channel = channel;
        this.Country = country;
        this.Type = type;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static MarketUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData,
        string channel,
        string country,
        string type
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            rawBodyData,
            channel,
            country,
            type
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["Channel"] = JsonSerializer.SerializeToElement(this.Channel),
                    ["Country"] = JsonSerializer.SerializeToElement(this.Country),
                    ["Type"] = JsonSerializer.SerializeToElement(this.Type),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this.RawBodyData),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(MarketUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.Channel.Equals(other.Channel)
            && this.Country.Equals(other.Country)
            && (this.Type?.Equals(other.Type) ?? other.Type == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this.RawBodyData.Equals(other.RawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v3/channels/{0}/{1}/{2}", this.Channel, this.Country, this.Type)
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

/// <summary>
/// Base for v3 request DTOs. The API key is not bound here: CustomerV3AuthenticationHandler
/// reads it from the headers and endpoints read the customer from the CustomerId
/// claim. An endpoint that takes no input uses FastEndpoints' EmptyRequest, because
/// a request DTO with nothing to bind fails on its first request.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Body, BodyFromRaw>))]
public sealed record class Body : JsonModel
{
    /// <summary>
    /// The compliance values a market registers with. `brand` and `campaign` apply
    /// to US `TEN_DLC`; other markets use keys from their own requirements for answers.
    /// Upload files separately.
    /// </summary>
    public MarketCompliance? Compliance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MarketCompliance>("compliance");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("compliance", value);
        }
    }

    public bool? Sandbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("sandbox");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("sandbox", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Compliance?.Validate();
        _ = this.Sandbox;
    }

    public Body() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Body(Body body)
        : base(body) { }
#pragma warning restore CS8618

    public Body(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Body(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BodyFromRaw.FromRawUnchecked"/>
    public static Body FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BodyFromRaw : IFromRawJson<Body>
{
    /// <inheritdoc/>
    public Body FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Body.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<IntersectionMember1, IntersectionMember1FromRaw>))]
public sealed record class IntersectionMember1 : JsonModel
{
    /// <summary>
    /// The compliance values a market registers with. `brand` and `campaign` apply
    /// to US `TEN_DLC`; other markets use keys from their own requirements for answers.
    /// Upload files separately.
    /// </summary>
    public MarketCompliance? Compliance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MarketCompliance>("compliance");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("compliance", value);
        }
    }

    public bool? Sandbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("sandbox");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("sandbox", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Compliance?.Validate();
        _ = this.Sandbox;
    }

    public IntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IntersectionMember1(IntersectionMember1 intersectionMember1)
        : base(intersectionMember1) { }
#pragma warning restore CS8618

    public IntersectionMember1(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IntersectionMember1FromRaw.FromRawUnchecked"/>
    public static IntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class IntersectionMember1FromRaw : IFromRawJson<IntersectionMember1>
{
    /// <inheritdoc/>
    public IntersectionMember1 FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        IntersectionMember1.FromRawUnchecked(rawData);
}
