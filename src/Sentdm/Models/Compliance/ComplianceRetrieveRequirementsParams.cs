using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using Sentdm.Core;

namespace Sentdm.Models.Compliance;

/// <summary>
/// **Deprecated.** Use `GET /v3/channels/{channel}/{country}/compliance` instead,
/// and expect this to be removed in a future release. It answers exactly as before,
/// so nothing needs to change today.
///
/// <para>Returns the requirements for a channel, country and sender type. Use `setup[]`
/// to build the request and fill in the required values before sending it.</para>
///
/// <para>## Channel</para>
///
/// <para>Only `sms` (the default) has published requirements here. Recognized alternatives
/// including `mms`, `whatsapp` and `rcs` return 501. An unknown nonblank country
/// can return 200 with an empty list and `required: false`. That result does not
/// establish market availability.</para>
///
/// <para>`type` is an SMS sender type, and SMS is the only channel whose senders
/// have one.</para>
///
/// <para>Requirements vary enormously. US `TEN_DLC` registers a brand and a campaign
/// with The Campaign Registry and asks for a substantial set of values. An alphanumeric
/// sender in one country pre-registers with supporting documents; in another it
/// needs nothing at all. This is the authoritative answer for whichever market you
/// are asking about, and it is the same declaration used to validate the calls themselves
/// — so it can never drift from what is actually enforced.</para>
///
/// <para>## `setup[]` — what to do</para>
///
/// <para>`POST /v3/channels/sms` adds a market. For US 10DLC, supply the brand in
/// `compliance.brand` and optionally a campaign in `compliance.campaign`.</para>
///
/// <para>Use `PATCH /v3/channels/sms/{country}/{type}` for brand corrections, answers
/// and documents. To change a campaign you own, use its `id` from `compliance.campaigns`
/// and send the changed fields at the top level of `PATCH /v3/channels/sms/US/TEN_DLC/campaigns/{campaignId}`.</para>
///
/// <para>Each step's `body` starts with blank values. `attachments[]` lists files
/// to send as multipart, each under the field name given — a file cannot be a JSON
/// value, so documents are never listed in the `compliance` object.</para>
///
/// <para>Every step is a call for whoever holds the key. To set a **sender profile**
/// up instead, send the same requests with the `x-profile-id` header naming it; there
/// is no separate path.</para>
///
/// <para>## `requirements[]` — what each value means</para>
///
/// <para>Each entry names a key for the `compliance` object, its value type, and
/// whether it is required. `required_when` marks values needed only in certain cases
/// — evaluate it against your own payload, e.g. `brand.entity_type == PUBLIC_PROFIT`.
/// `options` lists accepted values where the market constrains them, and `label`
/// is suitable for rendering a form field.</para>
///
/// <para>Values Sent supplies on your behalf are never listed: correlation ids, environment
/// flags, carrier elections, and booleans derivable from what you already send.</para>
///
/// <para>## When nothing is required</para>
///
/// <para>`required` is `false` and `requirements` is empty, and the single `setup`
/// step carries no `compliance` array at all. A `sender_id_pattern` may still be
/// present — many markets constrain the sender string without registering anything.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
[Obsolete("deprecated")]
public record class ComplianceRetrieveRequirementsParams : ParamsBase
{
    /// <summary>
    /// Defaults to sms. Other recognized channels, including mms, whatsapp and rcs,
    /// return 501.
    /// </summary>
    public string? Channel
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("channel");
        }
        init { this._rawQueryData.Set("channel", value); }
    }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code, e.g. US, XK, IN
    /// </summary>
    public string? Country
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("country");
        }
        init { this._rawQueryData.Set("country", value); }
    }

    /// <summary>
    /// Sender type: LOCAL, MOBILE, TEN_DLC, TOLL_FREE, SHORT_CODE, ALPHANUMERIC.
    /// 10DLC is accepted as a synonym of TEN_DLC, the same as on POST /v3/sender-profiles.
    /// Applies to channel=sms, the only channel whose senders have a type.
    /// </summary>
    public string? Type
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("type");
        }
        init { this._rawQueryData.Set("type", value); }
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

    public ComplianceRetrieveRequirementsParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ComplianceRetrieveRequirementsParams(
        ComplianceRetrieveRequirementsParams complianceRetrieveRequirementsParams
    )
        : base(complianceRetrieveRequirementsParams) { }
#pragma warning restore CS8618

    public ComplianceRetrieveRequirementsParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ComplianceRetrieveRequirementsParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ComplianceRetrieveRequirementsParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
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
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(ComplianceRetrieveRequirementsParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v3/compliance/requirements"
        )
        {
            Query = this.QueryString(options),
        }.Uri;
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
