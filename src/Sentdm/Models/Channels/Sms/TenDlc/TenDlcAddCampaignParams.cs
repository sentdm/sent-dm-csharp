using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Channels.Sms.TenDlc;

/// <summary>
/// Registers **a new campaign** on the US `TEN_DLC` market you already hold — the
/// one market that registers campaigns. Use it when you want numbers for a different
/// use case than the market's existing campaign covers. The campaign is filed under
/// the brand the market files under — your organization's when you inherit its identity.
///
/// <para>## What to send</para>
///
/// <para>The new campaign's fields, at the top level of the body: use cases, consent
/// narrative, volume, sample messages and keywords, under their keys (`description`,
/// `message_flow`, `use_cases`, `volume`, …). It has to be complete. A rejected field
/// is keyed by its name (`description`). `id` and `inherit` are ignored, so an entry
/// of `campaigns` can be sent as read.</para>
///
/// <para>The identity is the market's and is not sent here. A market whose identity
/// has no registration yet, or one not yet submitted for review, is `400`.</para>
///
/// <para>## What happens</para>
///
/// <para>The campaign is recorded and goes for review; it is not filed with The
/// Campaign Registry by this call. **It comes without numbers**: send its `id` from
/// `compliance.campaigns` to `POST /v3/channels/sms/{country}/{type}/numbers` to
/// give it some. **The campaign you already have, and its numbers, are not touched**
/// — including a campaign you run on from your organization.</para>
///
/// <para>**Each accepted creation adds a new campaign**, charged on submission.
/// Reuse an `Idempotency-Key` to replay a stored success. If the outcome is unclear,
/// check the market before retrying.</para>
///
/// <para>To change a campaign, use `PATCH /v3/channels/sms/US/TEN_DLC/campaigns/{campaignId}`;
/// `PATCH /v3/channels/sms/US/TEN_DLC` changes the brand and documents only, and
/// refuses a campaign or numbers (`400`).</para>
///
/// <para>Returns **the market**, in the shape `GET /v3/channels/sms/US/TEN_DLC`
/// returns, with `202`.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class TenDlcAddCampaignParams : ParamsBase
{
    public JsonElement RawBodyData { get; private init; }

    /// <summary>
    /// The campaign's fields, at the top level. Reuse an `Idempotency-Key` on identical
    /// retries to replay a stored success.
    /// </summary>
    public required Body Body
    {
        get { return WrappedJsonSerializer.GetNotNullClass<Body>(this.RawBodyData, "RawBodyData"); }
        init { this.RawBodyData = JsonSerializer.SerializeToElement(value); }
    }

    public required string IdempotencyKey
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNotNullClass<string>("Idempotency-Key");
        }
        init { this._rawHeaderData.Set("Idempotency-Key", value); }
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

    public TenDlcAddCampaignParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TenDlcAddCampaignParams(TenDlcAddCampaignParams tenDlcAddCampaignParams)
        : base(tenDlcAddCampaignParams)
    {
        this.RawBodyData = tenDlcAddCampaignParams.RawBodyData;
    }
#pragma warning restore CS8618

    public TenDlcAddCampaignParams(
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
    TenDlcAddCampaignParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TenDlcAddCampaignParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            rawBodyData
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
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

    public virtual bool Equals(TenDlcAddCampaignParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this.RawBodyData.Equals(other.RawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v3/channels/sms/US/TEN_DLC/campaigns"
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
/// The campaign's fields, at the top level. Reuse an `Idempotency-Key` on identical
/// retries to replay a stored success.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Body, BodyFromRaw>))]
public sealed record class Body : JsonModel
{
    /// <summary>
    /// What this programme sends. TCR description: what recipients will get and why,
    /// in a sentence. The only one of these TCR takes verbatim as a description
    /// of the programme, which is why it is asked for rather than derived from the
    /// customer's name.
    /// </summary>
    public required string Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// Help keywords. TCR helpKeywords, comma separated, e.g. HELP,INFO.
    /// </summary>
    public required string HelpKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("help_keywords");
        }
        init { this._rawData.Set("help_keywords", value); }
    }

    /// <summary>
    /// Help reply. TCR helpMessage. Its presence is what sets subscriberHelp.
    /// </summary>
    public required string HelpMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("help_message");
        }
        init { this._rawData.Set("help_message", value); }
    }

    /// <summary>
    /// Consent narrative. TCR messageFlow: how recipients opt in, in prose. Under
    /// 40 characters is refused, and carriers reject vague descriptions — say where
    /// opt-in happens, that the box is unchecked by default, and that consent is
    /// not a condition of purchase.
    /// </summary>
    public required string MessageFlow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("message_flow");
        }
        init { this._rawData.Set("message_flow", value); }
    }

    /// <summary>
    /// Opt-in keywords. TCR optinKeywords, comma separated, e.g. START,YES.
    /// </summary>
    public required string OptInKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("opt_in_keywords");
        }
        init { this._rawData.Set("opt_in_keywords", value); }
    }

    /// <summary>
    /// Opt-in confirmation. TCR optinMessage. Should state message frequency and
    /// that rates may apply. Its presence is what sets subscriberOptin.
    /// </summary>
    public required string OptInMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("opt_in_message");
        }
        init { this._rawData.Set("opt_in_message", value); }
    }

    /// <summary>
    /// Opt-out keywords. TCR optoutKeywords, comma separated. STOP, END, CANCEL,
    /// UNSUBSCRIBE and QUIT are honoured regardless of what is declared.
    /// </summary>
    public required string OptOutKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("opt_out_keywords");
        }
        init { this._rawData.Set("opt_out_keywords", value); }
    }

    /// <summary>
    /// Opt-out confirmation. TCR optoutMessage. Its presence is what sets subscriberOptout.
    /// </summary>
    public required string OptOutMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("opt_out_message");
        }
        init { this._rawData.Set("opt_out_message", value); }
    }

    /// <summary>
    /// Privacy policy URL. TCR privacyPolicyLink.
    /// </summary>
    public required string PrivacyPolicyLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("privacy_policy_link");
        }
        init { this._rawData.Set("privacy_policy_link", value); }
    }

    /// <summary>
    /// Terms and conditions URL. TCR termsAndConditionsLink.
    /// </summary>
    public required string TermsAndConditionsLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("terms_and_conditions_link");
        }
        init { this._rawData.Set("terms_and_conditions_link", value); }
    }

    /// <summary>
    /// Use cases. What the campaign sends, and an example of each. One to five entries;
    /// how they register is decided by volume, never declared.
    /// </summary>
    public required IReadOnlyList<TenDlcCampaignUseCase> UseCases
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<TenDlcCampaignUseCase>>(
                "use_cases"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<TenDlcCampaignUseCase>>(
                "use_cases",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Expected monthly volume. Required when submitting a campaign. Omit on a partial
    /// update to keep the stored value. A whole number of messages, e.g. 1000 or
    /// 10000. Decides how the campaign registers and which fee tier applies: below
    /// the low-volume threshold it registers as LOW_VOLUME with sub-use-cases, above
    /// it as a single use case or MIXED.
    /// </summary>
    public required string Volume
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("volume");
        }
        init { this._rawData.Set("volume", value); }
    }

    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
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
        _ = this.Description;
        _ = this.HelpKeywords;
        _ = this.HelpMessage;
        _ = this.MessageFlow;
        _ = this.OptInKeywords;
        _ = this.OptInMessage;
        _ = this.OptOutKeywords;
        _ = this.OptOutMessage;
        _ = this.PrivacyPolicyLink;
        _ = this.TermsAndConditionsLink;
        foreach (var item in this.UseCases)
        {
            item.Validate();
        }
        _ = this.Volume;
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
    /// What this programme sends. TCR description: what recipients will get and why,
    /// in a sentence. The only one of these TCR takes verbatim as a description
    /// of the programme, which is why it is asked for rather than derived from the
    /// customer's name.
    /// </summary>
    public required string Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// Help keywords. TCR helpKeywords, comma separated, e.g. HELP,INFO.
    /// </summary>
    public required string HelpKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("help_keywords");
        }
        init { this._rawData.Set("help_keywords", value); }
    }

    /// <summary>
    /// Help reply. TCR helpMessage. Its presence is what sets subscriberHelp.
    /// </summary>
    public required string HelpMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("help_message");
        }
        init { this._rawData.Set("help_message", value); }
    }

    /// <summary>
    /// Consent narrative. TCR messageFlow: how recipients opt in, in prose. Under
    /// 40 characters is refused, and carriers reject vague descriptions — say where
    /// opt-in happens, that the box is unchecked by default, and that consent is
    /// not a condition of purchase.
    /// </summary>
    public required string MessageFlow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("message_flow");
        }
        init { this._rawData.Set("message_flow", value); }
    }

    /// <summary>
    /// Opt-in keywords. TCR optinKeywords, comma separated, e.g. START,YES.
    /// </summary>
    public required string OptInKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("opt_in_keywords");
        }
        init { this._rawData.Set("opt_in_keywords", value); }
    }

    /// <summary>
    /// Opt-in confirmation. TCR optinMessage. Should state message frequency and
    /// that rates may apply. Its presence is what sets subscriberOptin.
    /// </summary>
    public required string OptInMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("opt_in_message");
        }
        init { this._rawData.Set("opt_in_message", value); }
    }

    /// <summary>
    /// Opt-out keywords. TCR optoutKeywords, comma separated. STOP, END, CANCEL,
    /// UNSUBSCRIBE and QUIT are honoured regardless of what is declared.
    /// </summary>
    public required string OptOutKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("opt_out_keywords");
        }
        init { this._rawData.Set("opt_out_keywords", value); }
    }

    /// <summary>
    /// Opt-out confirmation. TCR optoutMessage. Its presence is what sets subscriberOptout.
    /// </summary>
    public required string OptOutMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("opt_out_message");
        }
        init { this._rawData.Set("opt_out_message", value); }
    }

    /// <summary>
    /// Privacy policy URL. TCR privacyPolicyLink.
    /// </summary>
    public required string PrivacyPolicyLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("privacy_policy_link");
        }
        init { this._rawData.Set("privacy_policy_link", value); }
    }

    /// <summary>
    /// Terms and conditions URL. TCR termsAndConditionsLink.
    /// </summary>
    public required string TermsAndConditionsLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("terms_and_conditions_link");
        }
        init { this._rawData.Set("terms_and_conditions_link", value); }
    }

    /// <summary>
    /// Use cases. What the campaign sends, and an example of each. One to five entries;
    /// how they register is decided by volume, never declared.
    /// </summary>
    public required IReadOnlyList<TenDlcCampaignUseCase> UseCases
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<TenDlcCampaignUseCase>>(
                "use_cases"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<TenDlcCampaignUseCase>>(
                "use_cases",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Expected monthly volume. Required when submitting a campaign. Omit on a partial
    /// update to keep the stored value. A whole number of messages, e.g. 1000 or
    /// 10000. Decides how the campaign registers and which fee tier applies: below
    /// the low-volume threshold it registers as LOW_VOLUME with sub-use-cases, above
    /// it as a single use case or MIXED.
    /// </summary>
    public required string Volume
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("volume");
        }
        init { this._rawData.Set("volume", value); }
    }

    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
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
        _ = this.Description;
        _ = this.HelpKeywords;
        _ = this.HelpMessage;
        _ = this.MessageFlow;
        _ = this.OptInKeywords;
        _ = this.OptInMessage;
        _ = this.OptOutKeywords;
        _ = this.OptOutMessage;
        _ = this.PrivacyPolicyLink;
        _ = this.TermsAndConditionsLink;
        foreach (var item in this.UseCases)
        {
            item.Validate();
        }
        _ = this.Volume;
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
