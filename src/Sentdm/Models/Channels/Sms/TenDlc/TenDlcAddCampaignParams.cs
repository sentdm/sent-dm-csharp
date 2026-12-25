using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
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
/// narrative, daily volume, sample messages and keywords, under their keys (`description`,
/// `message_flow`, `use_cases`, `volume`, …). Send `volume` as a positive whole number
/// in a string, e.g. `"1000"`. Supply all required fields. Errors name the rejected
/// field. `id` and `inherit` are ignored.</para>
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
/// <para>To change a campaign, use `PATCH /v3/channels/sms/US/TEN_DLC/campaigns/{campaignId}`.
/// `PATCH /v3/channels/sms/US/TEN_DLC` changes brand fields, answers and documents.
/// It rejects `compliance.campaign` and `numbers` (`400`).</para>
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
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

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
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("description");
        }
        init { this._rawBodyData.Set("description", value); }
    }

    /// <summary>
    /// Help keywords. TCR helpKeywords, comma separated, e.g. HELP,INFO.
    /// </summary>
    public required string HelpKeywords
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("help_keywords");
        }
        init { this._rawBodyData.Set("help_keywords", value); }
    }

    /// <summary>
    /// Help reply. TCR helpMessage. Its presence is what sets subscriberHelp.
    /// </summary>
    public required string HelpMessage
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("help_message");
        }
        init { this._rawBodyData.Set("help_message", value); }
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
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("message_flow");
        }
        init { this._rawBodyData.Set("message_flow", value); }
    }

    /// <summary>
    /// Opt-in keywords. TCR optinKeywords, comma separated, e.g. START,YES.
    /// </summary>
    public required string OptInKeywords
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("opt_in_keywords");
        }
        init { this._rawBodyData.Set("opt_in_keywords", value); }
    }

    /// <summary>
    /// Opt-in confirmation. TCR optinMessage. Should state message frequency and
    /// that rates may apply. Its presence is what sets subscriberOptin.
    /// </summary>
    public required string OptInMessage
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("opt_in_message");
        }
        init { this._rawBodyData.Set("opt_in_message", value); }
    }

    /// <summary>
    /// Opt-out keywords. TCR optoutKeywords, comma separated. STOP, END, CANCEL,
    /// UNSUBSCRIBE and QUIT are honoured regardless of what is declared.
    /// </summary>
    public required string OptOutKeywords
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("opt_out_keywords");
        }
        init { this._rawBodyData.Set("opt_out_keywords", value); }
    }

    /// <summary>
    /// Opt-out confirmation. TCR optoutMessage. Its presence is what sets subscriberOptout.
    /// </summary>
    public required string OptOutMessage
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("opt_out_message");
        }
        init { this._rawBodyData.Set("opt_out_message", value); }
    }

    /// <summary>
    /// Privacy policy URL. TCR privacyPolicyLink.
    /// </summary>
    public required string PrivacyPolicyLink
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("privacy_policy_link");
        }
        init { this._rawBodyData.Set("privacy_policy_link", value); }
    }

    /// <summary>
    /// Terms and conditions URL. TCR termsAndConditionsLink.
    /// </summary>
    public required string TermsAndConditionsLink
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("terms_and_conditions_link");
        }
        init { this._rawBodyData.Set("terms_and_conditions_link", value); }
    }

    /// <summary>
    /// Use cases. What the campaign sends, and an example of each. One to five entries;
    /// how they register is decided by volume, never declared.
    /// </summary>
    public required IReadOnlyList<TenDlcCampaignUseCase> UseCases
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullStruct<ImmutableArray<TenDlcCampaignUseCase>>(
                "use_cases"
            );
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<TenDlcCampaignUseCase>>(
                "use_cases",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Expected daily volume. Required for a new campaign. Send the expected messages
    /// per day as a positive whole number in a string, e.g. "1000". Omit on a partial
    /// update to keep the stored value. Below 2000 messages per day the campaign
    /// registers as LOW_VOLUME. At or above that threshold the standard tier applies:
    /// a single use case or MIXED. Submission to TCR locks the volume tier.
    /// </summary>
    public required string Volume
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<string>("volume");
        }
        init { this._rawBodyData.Set("volume", value); }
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
        this._rawBodyData = new(tenDlcAddCampaignParams._rawBodyData);
    }
#pragma warning restore CS8618

    public TenDlcAddCampaignParams(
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
    TenDlcAddCampaignParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TenDlcAddCampaignParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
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
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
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
            && this._rawBodyData.Equals(other._rawBodyData);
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
