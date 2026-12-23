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
/// Changes **one campaign of your own** on the US `TEN_DLC` market, named by its
/// `id` in the market's `compliance.campaigns`.
///
/// <para>## What to send</para>
///
/// <para>The fields to change, at the top level of the body, under their keys (`description`,
/// `message_flow`, `use_cases`, `help_message`, …). A field you leave out keeps its
/// value, and a rejected one is keyed by its name. `id` and `"inherit": false` are
/// ignored, so an entry of `campaigns` can be sent as read; `"inherit": true` is
/// `400`, because this call changes a campaign's fields, not whose campaign you run
/// on. The campaign only: add numbers with `POST /v3/channels/sms/US/TEN_DLC/numbers`,
/// and change the brand or documents with `PATCH /v3/channels/sms/US/TEN_DLC`.</para>
///
/// <para>## When it can be changed</para>
///
/// <para>Until it is filed with The Campaign Registry, and again when we ask you
/// to correct it. That correction sends it back for review. A filed campaign is
/// otherwise `409`, and so is a change between low and high volume once it is registered.
/// A campaign you run on from your organization is `409` too: it is the organization's
/// to change. So is one out of service: expired, deactivated or released.</para>
///
/// <para>Returns **the market**, in the shape `GET /v3/channels/sms/US/TEN_DLC` returns.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class TenDlcUpdateCampaignParams : ParamsBase
{
    public JsonElement RawBodyData { get; private init; }

    public string? CampaignID { get; init; }

    /// <summary>
    /// The fields to change, at the top level. Partial: a field left out keeps its value.
    /// </summary>
    public required TenDlcUpdateCampaignParamsBody Body
    {
        get
        {
            return WrappedJsonSerializer.GetNotNullClass<TenDlcUpdateCampaignParamsBody>(
                this.RawBodyData,
                "RawBodyData"
            );
        }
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

    public TenDlcUpdateCampaignParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TenDlcUpdateCampaignParams(TenDlcUpdateCampaignParams tenDlcUpdateCampaignParams)
        : base(tenDlcUpdateCampaignParams)
    {
        this.CampaignID = tenDlcUpdateCampaignParams.CampaignID;

        this.RawBodyData = tenDlcUpdateCampaignParams.RawBodyData;
    }
#pragma warning restore CS8618

    public TenDlcUpdateCampaignParams(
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
    TenDlcUpdateCampaignParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData,
        string campaignID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.RawBodyData = rawBodyData;
        this.CampaignID = campaignID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TenDlcUpdateCampaignParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        JsonElement rawBodyData,
        string campaignID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            rawBodyData,
            campaignID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["CampaignID"] = JsonSerializer.SerializeToElement(this.CampaignID),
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

    public virtual bool Equals(TenDlcUpdateCampaignParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.CampaignID?.Equals(other.CampaignID) ?? other.CampaignID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this.RawBodyData.Equals(other.RawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/v3/channels/sms/US/TEN_DLC/campaigns/{0}", this.CampaignID)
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
/// The fields to change, at the top level. Partial: a field left out keeps its value.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        TenDlcUpdateCampaignParamsBody,
        TenDlcUpdateCampaignParamsBodyFromRaw
    >)
)]
public sealed record class TenDlcUpdateCampaignParamsBody : JsonModel
{
    /// <summary>
    /// What this programme sends. TCR description: what recipients will get and why,
    /// in a sentence. The only one of these TCR takes verbatim as a description
    /// of the programme, which is why it is asked for rather than derived from the
    /// customer's name.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("description", value);
        }
    }

    /// <summary>
    /// Help keywords. TCR helpKeywords, comma separated, e.g. HELP,INFO.
    /// </summary>
    public string? HelpKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("help_keywords");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("help_keywords", value);
        }
    }

    /// <summary>
    /// Help reply. TCR helpMessage. Its presence is what sets subscriberHelp.
    /// </summary>
    public string? HelpMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("help_message");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("help_message", value);
        }
    }

    /// <summary>
    /// Consent narrative. TCR messageFlow: how recipients opt in, in prose. Under
    /// 40 characters is refused, and carriers reject vague descriptions — say where
    /// opt-in happens, that the box is unchecked by default, and that consent is
    /// not a condition of purchase.
    /// </summary>
    public string? MessageFlow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("message_flow");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("message_flow", value);
        }
    }

    /// <summary>
    /// Opt-in keywords. TCR optinKeywords, comma separated, e.g. START,YES.
    /// </summary>
    public string? OptInKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("opt_in_keywords");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("opt_in_keywords", value);
        }
    }

    /// <summary>
    /// Opt-in confirmation. TCR optinMessage. Should state message frequency and
    /// that rates may apply. Its presence is what sets subscriberOptin.
    /// </summary>
    public string? OptInMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("opt_in_message");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("opt_in_message", value);
        }
    }

    /// <summary>
    /// Opt-out keywords. TCR optoutKeywords, comma separated. STOP, END, CANCEL,
    /// UNSUBSCRIBE and QUIT are honoured regardless of what is declared.
    /// </summary>
    public string? OptOutKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("opt_out_keywords");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("opt_out_keywords", value);
        }
    }

    /// <summary>
    /// Opt-out confirmation. TCR optoutMessage. Its presence is what sets subscriberOptout.
    /// </summary>
    public string? OptOutMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("opt_out_message");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("opt_out_message", value);
        }
    }

    /// <summary>
    /// Privacy policy URL. TCR privacyPolicyLink.
    /// </summary>
    public string? PrivacyPolicyLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("privacy_policy_link");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("privacy_policy_link", value);
        }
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

    /// <summary>
    /// Terms and conditions URL. TCR termsAndConditionsLink.
    /// </summary>
    public string? TermsAndConditionsLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("terms_and_conditions_link");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("terms_and_conditions_link", value);
        }
    }

    /// <summary>
    /// Use cases. What the campaign sends, and an example of each. One to five entries;
    /// how they register is decided by volume, never declared.
    /// </summary>
    public IReadOnlyList<TenDlcCampaignUseCase>? UseCases
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TenDlcCampaignUseCase>>(
                "use_cases"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TenDlcCampaignUseCase>?>(
                "use_cases",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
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
    public string? Volume
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("volume");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("volume", value);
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
        _ = this.Sandbox;
        _ = this.TermsAndConditionsLink;
        foreach (var item in this.UseCases ?? [])
        {
            item.Validate();
        }
        _ = this.Volume;
    }

    public TenDlcUpdateCampaignParamsBody() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TenDlcUpdateCampaignParamsBody(
        TenDlcUpdateCampaignParamsBody tenDlcUpdateCampaignParamsBody
    )
        : base(tenDlcUpdateCampaignParamsBody) { }
#pragma warning restore CS8618

    public TenDlcUpdateCampaignParamsBody(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TenDlcUpdateCampaignParamsBody(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TenDlcUpdateCampaignParamsBodyFromRaw.FromRawUnchecked"/>
    public static TenDlcUpdateCampaignParamsBody FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TenDlcUpdateCampaignParamsBodyFromRaw : IFromRawJson<TenDlcUpdateCampaignParamsBody>
{
    /// <inheritdoc/>
    public TenDlcUpdateCampaignParamsBody FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TenDlcUpdateCampaignParamsBody.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        TenDlcUpdateCampaignParamsBodyIntersectionMember1,
        TenDlcUpdateCampaignParamsBodyIntersectionMember1FromRaw
    >)
)]
public sealed record class TenDlcUpdateCampaignParamsBodyIntersectionMember1 : JsonModel
{
    /// <summary>
    /// What this programme sends. TCR description: what recipients will get and why,
    /// in a sentence. The only one of these TCR takes verbatim as a description
    /// of the programme, which is why it is asked for rather than derived from the
    /// customer's name.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("description", value);
        }
    }

    /// <summary>
    /// Help keywords. TCR helpKeywords, comma separated, e.g. HELP,INFO.
    /// </summary>
    public string? HelpKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("help_keywords");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("help_keywords", value);
        }
    }

    /// <summary>
    /// Help reply. TCR helpMessage. Its presence is what sets subscriberHelp.
    /// </summary>
    public string? HelpMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("help_message");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("help_message", value);
        }
    }

    /// <summary>
    /// Consent narrative. TCR messageFlow: how recipients opt in, in prose. Under
    /// 40 characters is refused, and carriers reject vague descriptions — say where
    /// opt-in happens, that the box is unchecked by default, and that consent is
    /// not a condition of purchase.
    /// </summary>
    public string? MessageFlow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("message_flow");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("message_flow", value);
        }
    }

    /// <summary>
    /// Opt-in keywords. TCR optinKeywords, comma separated, e.g. START,YES.
    /// </summary>
    public string? OptInKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("opt_in_keywords");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("opt_in_keywords", value);
        }
    }

    /// <summary>
    /// Opt-in confirmation. TCR optinMessage. Should state message frequency and
    /// that rates may apply. Its presence is what sets subscriberOptin.
    /// </summary>
    public string? OptInMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("opt_in_message");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("opt_in_message", value);
        }
    }

    /// <summary>
    /// Opt-out keywords. TCR optoutKeywords, comma separated. STOP, END, CANCEL,
    /// UNSUBSCRIBE and QUIT are honoured regardless of what is declared.
    /// </summary>
    public string? OptOutKeywords
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("opt_out_keywords");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("opt_out_keywords", value);
        }
    }

    /// <summary>
    /// Opt-out confirmation. TCR optoutMessage. Its presence is what sets subscriberOptout.
    /// </summary>
    public string? OptOutMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("opt_out_message");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("opt_out_message", value);
        }
    }

    /// <summary>
    /// Privacy policy URL. TCR privacyPolicyLink.
    /// </summary>
    public string? PrivacyPolicyLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("privacy_policy_link");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("privacy_policy_link", value);
        }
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

    /// <summary>
    /// Terms and conditions URL. TCR termsAndConditionsLink.
    /// </summary>
    public string? TermsAndConditionsLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("terms_and_conditions_link");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("terms_and_conditions_link", value);
        }
    }

    /// <summary>
    /// Use cases. What the campaign sends, and an example of each. One to five entries;
    /// how they register is decided by volume, never declared.
    /// </summary>
    public IReadOnlyList<TenDlcCampaignUseCase>? UseCases
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TenDlcCampaignUseCase>>(
                "use_cases"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TenDlcCampaignUseCase>?>(
                "use_cases",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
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
    public string? Volume
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("volume");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("volume", value);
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
        _ = this.Sandbox;
        _ = this.TermsAndConditionsLink;
        foreach (var item in this.UseCases ?? [])
        {
            item.Validate();
        }
        _ = this.Volume;
    }

    public TenDlcUpdateCampaignParamsBodyIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TenDlcUpdateCampaignParamsBodyIntersectionMember1(
        TenDlcUpdateCampaignParamsBodyIntersectionMember1 tenDlcUpdateCampaignParamsBodyIntersectionMember1
    )
        : base(tenDlcUpdateCampaignParamsBodyIntersectionMember1) { }
#pragma warning restore CS8618

    public TenDlcUpdateCampaignParamsBodyIntersectionMember1(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TenDlcUpdateCampaignParamsBodyIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TenDlcUpdateCampaignParamsBodyIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static TenDlcUpdateCampaignParamsBodyIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TenDlcUpdateCampaignParamsBodyIntersectionMember1FromRaw
    : IFromRawJson<TenDlcUpdateCampaignParamsBodyIntersectionMember1>
{
    /// <inheritdoc/>
    public TenDlcUpdateCampaignParamsBodyIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TenDlcUpdateCampaignParamsBodyIntersectionMember1.FromRawUnchecked(rawData);
}
