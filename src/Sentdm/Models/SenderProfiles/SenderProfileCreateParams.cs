using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Models.SenderProfiles;

/// <summary>
/// Creates a sender profile under your organization. A profile is a customer of yours:
/// it sends under its own or your identity, and your customers never see Sent.
///
/// <para>## The minimum</para>
///
/// <para>`{ "name": "Example Retail", "short_name": "Example" }`. `short_name` is
/// the SMS sender id and is required. Inbox and opt-out list come from your organization.
/// This minimal request creates a profile without a brand or campaign. Billing defaults
/// to the profile's own balance, with your organization covering what it cannot.</para>
///
/// <para>A profile cannot inherit a phone number. It either has its own sender in
/// `channels.sms` or reaches only the countries Sent runs a shared route for. The
/// US has none: without a `TEN_DLC` number of its own, a profile's SMS to US numbers
/// ends as `FAILED` with `DELIVERY_003`.</para>
///
/// <para>## Saying what a profile owns</para>
///
/// <para>Every capability is one of three things, and there is no flag per state:</para>
///
/// <para>- **Its own** — supply the capability's fields. Data is what owning looks
/// like. - **The organization's** — `{ "inherit": true }`, with nothing else. -
/// **None** — omit the block.</para>
///
/// <para>There is no `"inherit": false` that also carries no data. A second way to
/// say the same thing would let a request contradict itself.</para>
///
/// <para>Inheriting needs no id. A customer has exactly one brand, so `brand` resolves
/// without one.</para>
///
/// <para>For US `TEN_DLC`, you must include `compliance.brand`. Supply the business
/// identity or send `{"inherit":true}` to use your organization's brand. Put the
/// profile's own campaign fields in `compliance.campaign`. To inherit both the brand
/// and campaigns, send `{"inherit":true}` in each object. Omitting `compliance.brand`
/// or inheriting a campaign with the profile's own brand returns `400`.</para>
///
/// <para>`channels.sms` is the market the profile starts in — one `country` and
/// `number_type`. It decides what else this call asks for: the compliance catalog
/// is keyed on that pair, and it determines which fields `brand` accepts and what
/// `compliance` answers for.</para>
///
/// <para>**Several numbers in that market**: `channels.sms.numbers` lists them,
/// one entry per area code, e.g. `[{"area_code": "212", "quantity": 2}, {"quantity":
/// 1}]` for two in 212 and one in any area code. `quantity` defaults to 1, an entry
/// without `area_code` means any area code, and the total is at most 49. For US `TEN_DLC`,
/// the requested numbers belong to the campaign in `compliance.campaign` and are
/// assigned when it is approved. A profile inheriting your organization's campaign
/// keeps one number. Every number is listed in `channels.sms[].numbers` with its
/// area code and status.</para>
///
/// <para>A profile is a tenant, not a market, so it can go on to send in several
/// — but through `POST /v3/channels/sms` with the `x-profile-id` header, one market
/// and its compliance at a time. Reads return every market as `channels.sms[]`,
/// so the read shape is a list even where this one is not.</para>
///
/// <para>## Use cases and volume</para>
///
/// <para>For a new campaign, send `volume` as the expected number of messages per
/// day. Use a positive whole number in a string, e.g. `"1000"`. Below 2000 messages
/// per day, the campaign registers as `LOW_VOLUME`. At or above that threshold, the
/// standard tier applies: one use case registers directly and several register as
/// `MIXED`. Sent derives `LOW_VOLUME` and `MIXED` and rejects both as `use_case`
/// values. Submission to The Campaign Registry (TCR) locks the tier. Sole proprietor
/// brands pay a fixed campaign fee regardless of volume.</para>
///
/// <para>Supply one to five entries in `use_cases`, each with at least one `sample_messages`
/// entry and at most 5 samples across the campaign. A standard campaign with one
/// use case needs at least two samples. If you choose `M2M`, the campaign must be
/// standard and `M2M` must be its only use case.</para>
///
/// <para>## Compliance</para>
///
/// <para>Call `GET /v3/channels/sms/{country}/compliance` before choosing a sender.
/// Find the sender type in `data.number_types` and check its fields, options and
/// documents. Profile creation can provision `LOCAL`, `TEN_DLC` (also `10DLC`) and
/// `ALPHANUMERIC` where available. `MOBILE`, `TOLL_FREE` and `SHORT_CODE` return `422`.</para>
///
/// <para>In the response, look for the profile's brand, campaigns and documents under
/// `data.compliance`. Check each SMS market's status in `data.channels.sms`.</para>
///
/// <para>## Uploading documents</para>
///
/// <para>Send `application/json` for everything except a market that pre-registers
/// a sender with supporting documents. For those, send `multipart/form-data` instead:
/// put this entire document — unchanged — in a single field named `profile`, and
/// attach each file under a field named after the compliance key it satisfies. Individual
/// form fields per property are not read; the payload is always the one `profile` field.</para>
///
/// <para>A pre-registration market has no `brand` and no `campaign` — those are
/// asked for only where a regime registers one — so its `compliance` carries nothing
/// at all, and the documents are the request. Use synthetic files. The example simulates
/// creation. Only set sandbox to false after approving a live registration.</para>
///
/// <para>```bash curl -X POST https://api.sent.dm/v3/sender-profiles \   -H 'x-api-key:
/// YOUR_SECRET_TOKEN' \   -F 'profile={         "sandbox": true,         "name":
/// "Example Retail",         "short_name": "EXAMPLE",         "channels": {
///      "sms": {             "country": "XK",             "number_type": "ALPHANUMERIC",
///             "sender_value": "EXAMPLE"           }         }       }' \   -F 'business_registration=@registration.pdf'
/// \   -F 'letter_of_authorization=@loa.pdf' ```</para>
///
/// <para>`business_registration` and `letter_of_authorization` are illustrative.
/// The real field names are the document keys for the selected sender type in `GET /v3/channels/sms/{country}/compliance`.</para>
///
/// <para>A document has no JSON form, so naming one in `compliance` is refused with
/// `400` rather than ignored: accepting it would report the requirement as satisfied
/// while no file was ever stored.</para>
///
/// <para>## WhatsApp and RCS</para>
///
/// <para>Neither can be inherited, so neither takes an `inherit`: the profile's WhatsApp
/// account and RCS agent are its own or it has none. Sharing your organization's
/// would share its inbox and its throughput, which makes the two indistinguishable
/// to a recipient.</para>
///
/// <para>`channels.whatsapp` names one of the accounts shared into your organization,
/// and takes the two identifiers nothing else can supply: `waba_id`, because your
/// organization holds one account per client, and `phone_number_id`, because naming
/// the account's number is what assigns it to the profile as the number it sends from.</para>
///
/// <para>Everything else is resolved from your organization — the Multi-Partner
/// Solution the account arrived through, the client business portfolio that owns
/// it, the access token and that token's expiry. None of them is accepted here: the
/// first two are Meta's answer about provenance, so a value you sent could assert
/// a partnership Meta disagrees with, and the token is minted per client business
/// and rotates roughly every sixty days.</para>
///
/// <para>`phone_number_id` is optional. Omit it to connect the account now and settle
/// the number later — the channel reads as `ACTION_NEEDED` with `reason_code` `CHANNEL_007`,
/// and the profile's WhatsApp messages fail until a number is named. They do not
/// fall back to your organization's account. `POST /v3/channels/whatsapp` connects
/// an account to an existing profile and resolves the same fields the same way.</para>
///
/// <para>An account of its own needs a sender of its own, so `channels.whatsapp`
/// requires `channels.sms`. A profile sending SMS on your organization's sender shares
/// that inbox and opt-out list, and is not a separate tenant to give an account to
/// — asking is refused with `400`, before your organization is asked to resolve anything.</para>
///
/// <para>`channels.rcs` records the RCS agent. RCS (Rich Communication Services)
/// is the next-generation SMS standard built into Android — it lets you send branded
/// messages with images, buttons and read receipts over the carrier network, with
/// no app install required. Learn more in the [Google RCS documentation](https://developers.google.com/business-communications/rcs-business-messaging).</para>
///
/// <para>All fields on the agent form are required except `opt_in_screenshot_url`.
/// The full form must be submitted in one go so the carrier review has everything
/// it needs. A carrier approval no API call can trigger is arranged offline, so the
/// status reports `PROVISIONING` until it is.</para>
///
/// <para>## An agent</para>
///
/// <para>`agent_template_id` (optional) names one of your organization's agent templates
/// (`GET /v3/agents/templates`). As soon as the profile exists, a draft agent is
/// made from it on the profile, and the answer's `agent_id` is that agent: give it
/// the profile's numbers and activate it through `/v3/agents` with the profile's
/// `x-profile-id`. The template is checked before the profile is made: one that is
/// not your organization's is a `404`, agents not enabled a `403`, and no profile
/// is made. Should the agent fail once the profile exists, the profile stands and
/// `agent_error` says why; make the agent with `POST /v3/agents` and `template_id`.</para>
///
/// <para>## Responses</para>
///
/// <para>`201` when the profile is complete on return. `202` when something is still
/// provisioning. Check the channel status before sending. `409` when the WhatsApp
/// account supplied is already recorded (`RESOURCE_007`), or when the numbers asked
/// for would take your organization and its sender profiles past the most phone
/// numbers they may hold (`BUSINESS_038`); nothing is created either way. `400` covers
/// a wrong value as well as a missing one: a missing brand under `TEN_DLC`, a brand
/// or campaign inherited under `TEN_DLC` that your organization does not have yet,
/// an unknown compliance key, a bad type, a sender id the market does not allow,
/// a `waba_id` that is not one of the accounts shared into your organization, or
/// a WhatsApp account Meta rejects. `502` when Meta could not be reached to verify
/// the WhatsApp account; nothing was created, so retry.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class SenderProfileCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// One of the organization's agent templates (GET /v3/agents/templates with the
    /// organization's key) to make an agent from on the new profile as soon as it
    /// exists. The agent is a draft with the template's definition; give it the
    /// profile's numbers and activate it through /v3/agents with the profile's x-profile-id.
    /// Agents must be enabled for the organization. A sender profile's own template
    /// cannot be used: it is that profile's alone.
    /// </summary>
    public string? AgentTemplateID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("agent_template_id");
        }
        init { this._rawBodyData.Set("agent_template_id", value); }
    }

    /// <summary>
    /// Who pays for what a sender profile sends.              Ownership reads the
    /// same way as BrandRequest and CampaignRequest: inherit: true is the organization
    /// paying; inherit: false (or an empty block) is the profile paying for itself.
    ///              An absent block is the one place billing differs from brand
    /// and campaign: a profile still has to be paid for, so omitting billing stores
    /// ProfileAndOrganizationBilling — the profile pays first and its organization
    /// covers what the profile's balance cannot (see ResolveStored). { "name": "..."
    /// } stays a complete request.              Billing carries no fields of its
    /// own yet, so a profile paying for itself is { "inherit": false } — or an empty
    /// block, which means the same. That is thinner than brand and campaign, where
    /// supplying data is the act of owning; it becomes ordinary the moment billing
    /// gains a contact or a payment method to carry.
    /// </summary>
    public SenderProfileBillingRequest? Billing
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<SenderProfileBillingRequest>("billing");
        }
        init { this._rawBodyData.Set("billing", value); }
    }

    /// <summary>
    /// The channels the profile sends on. Each is independently the profile's own
    /// or absent — none can be inherited, so none carries a mode and presence is
    /// the whole of the request.              A profile can send SMS in several markets,
    /// but create takes one — the market it starts in. Further markets are added
    /// through POST /v3/channels/sms with x-profile-id, and a read returns them
    /// all as a list. Create stays singular permanently rather than being a list
    /// that accepts one entry: the constraint is in the type, and there is no later
    /// widening to break the contract.
    /// </summary>
    public SenderProfileChannels? Channels
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<SenderProfileChannels>("channels");
        }
        init { this._rawBodyData.Set("channels", value); }
    }

    /// <summary>
    /// The compliance values a market registers with. `brand` and `campaign` apply
    /// to US `TEN_DLC`; other markets use keys from their own requirements for answers.
    /// Upload files separately.
    /// </summary>
    public MarketCompliance? Compliance
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<MarketCompliance>("compliance");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("compliance", value);
        }
    }

    public string? Description
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("description");
        }
        init { this._rawBodyData.Set("description", value); }
    }

    /// <summary>
    /// Display name for the profile. Required.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("name", value);
        }
    }

    /// <summary>
    /// Who is notified about this profile's events: ORGANIZATION, SENDER_PROFILE,
    /// or ORGANIZATION_AND_SENDER_PROFILE. Omitting it leaves the profile on the
    /// Organization default.
    /// </summary>
    public string? Notifications
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("notifications");
        }
        init { this._rawBodyData.Set("notifications", value); }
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

    /// <summary>
    /// SMS sender ID. After trimming, use 3–11 ASCII letters, digits or spaces with
    /// at least one letter.
    /// </summary>
    public string? ShortName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("short_name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("short_name", value);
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

    public SenderProfileCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SenderProfileCreateParams(SenderProfileCreateParams senderProfileCreateParams)
        : base(senderProfileCreateParams)
    {
        this._rawBodyData = new(senderProfileCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public SenderProfileCreateParams(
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
    SenderProfileCreateParams(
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
    public static SenderProfileCreateParams FromRawUnchecked(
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

    public virtual bool Equals(SenderProfileCreateParams? other)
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
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/v3/sender-profiles")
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
