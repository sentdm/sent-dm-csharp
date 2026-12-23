using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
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
/// Its brand and campaign are your organization's only where `compliance` says `{
/// "inherit": true }` — omitted, the profile has neither. Billing defaults to the
/// profile's own balance, with your organization covering what it cannot.</para>
///
/// <para>**A sender is not one of them.** The brand and the campaign can be inherited;
/// a number cannot. A profile either has a sender of its own — `channels.sms` —
/// or it has none and reaches only the countries Sent runs a shared route for. The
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
/// <para>**The campaign has no block of its own.** It is only ever a registration,
/// and every field of one is something a specific market demands — so it lives in
/// `compliance`, alongside the rest of what that market asks for, and it says whose
/// it is there too: `"compliance": { "campaign": { "inherit": true } }` runs the
/// profile on your organization's campaign and brand, and stops this call asking
/// for any campaign field. `"brand": { "inherit": true }` alone inherits the brand
/// only: the campaign is then the profile's own. Inheriting takes *all* of your
/// organization's, because inheritance resolves an owner rather than a single row.</para>
///
/// <para>A profile with a `brand` of its own **cannot** inherit the campaign, and
/// asking is refused with `400`: a campaign is filed against a brand registration,
/// and your organization's campaign is filed against your organization's brand rather
/// than this profile's. Inherit both, own both, or inherit the brand and own the campaign.</para>
///
/// <para>`channels.sms` is the market the profile starts in — one `country` and
/// `number_type`. It decides what else this call asks for: the compliance catalog
/// is keyed on that pair, and it determines which fields `brand` accepts and what
/// `compliance` answers for.</para>
///
/// <para>**Several numbers in that market**: `channels.sms.numbers` lists them,
/// one entry per area code, e.g. `[{"area_code": "212", "quantity": 2}, {"quantity":
/// 1}]` for two in 212 and one in any area code. `quantity` defaults to 1, an entry
/// without `area_code` means any area code, and the total is at most 49. The market
/// is created with **one campaign**, the one in `compliance.campaign`, and a US `TEN_DLC`
/// market's numbers are stored on it and assigned when it is approved. A profile
/// inheriting your organization's campaign keeps one number. Every number is listed
/// in `channels.sms[].numbers` with its area code and status.</para>
///
/// <para>A profile is a tenant, not a market, so it can go on to send in several
/// — but through `POST /v3/channels/sms` with the `x-profile-id` header, one market
/// and its compliance at a time. Reads return every market as `channels.sms[]`,
/// so the read shape is a list even where this one is not.</para>
///
/// <para>`brand` is required when `number_type` is `TEN_DLC` — inherited or its own.
/// A 10DLC registration has nothing to attach to without one, and no later call
/// can supply it, so omitting it is refused with `400` rather than reported as outstanding.</para>
///
/// <para>## Use cases and volume</para>
///
/// <para>A TCR campaign declares one to five `use_cases`, each with its own `sample_messages`
/// — TCR attributes samples to the use case they illustrate, so they travel together.</para>
///
/// <para>How that set registers is derived from `volume` and never declared. Below
/// the low-volume threshold the campaign registers as `LOW_VOLUME` with every entry
/// as a sub-use-case; above it, one entry registers as that use case outright and
/// several register as `MIXED` with sub-use-cases. `MIXED` and `LOW_VOLUME` are therefore
/// refused as `use_case` values: they describe the shape of a set, which is ours
/// to work out.</para>
///
/// <para>**Leaving `volume` out is accepted and costs more.** An absent value registers
/// the campaign at the standard tier, which carries the higher fee — so say so when
/// a campaign is low volume. Sole proprietor brands are the exception: their fee
/// is fixed by entity type, and volume only decides the use case.</para>
///
/// <para>## Compliance</para>
///
/// <para>`brand` is captured identically in every country. Everything a specific
/// market demands on top of it — including every field of the campaign — goes in
/// `compliance`, as key/value entries whose keys depend on the sender's country and
/// type. US `TEN_DLC` registers with The Campaign Registry and asks for a substantial
/// set; an alphanumeric sender may pre-register with documents, or need nothing
/// at all.</para>
///
/// <para>You do not have to know any of it. Omit `compliance` and the response lists
/// exactly what is outstanding, with types and accepted values — or call `GET /v3/compliance/requirements`
/// first. Anything Sent supplies on your behalf is never asked for, and is rejected
/// if sent.</para>
///
/// <para>Requirements can be conditional, and the condition is published as `required_when`
/// so you can render a form from it rather than discover the rule by being rejected.
/// Every US `TEN_DLC` campaign field carries `compliance.inherit != true` — send
/// `"inherit": true` and none of them is asked for or accepted, because the profile
/// is running on your organization's campaign.</para>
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
/// at all, and the documents are the request:</para>
///
/// <para>```bash curl -X POST https://api.sent.dm/v3/sender-profiles \   -H 'x-api-key:
/// YOUR_SECRET_TOKEN' \   -F 'profile={         "name": "Example Retail",
///  "short_name": "EXAMPLE",         "channels": {           "sms": {
///  "country": "XK",             "number_type": "ALPHANUMERIC",             "sender_value":
/// "EXAMPLE"           }         }       }' \   -F 'business_registration=@registration.pdf'
/// \   -F 'letter_of_authorization=@loa.pdf' ```</para>
///
/// <para>`business_registration` and `letter_of_authorization` are illustrative.
/// The real field names are whatever that market configures, so read them from `GET
/// /v3/compliance/requirements`, which lists documents separately from the values
/// — under `attachments`, each with the `field_name` to put the file under.</para>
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
/// <para>`201` when the profile is complete on return — the fully-inherited case,
/// where nothing needs registering. `202` when something is still provisioning,
/// with per-capability status and outstanding requirements. `409` when the WhatsApp
/// account supplied is already recorded. `400` covers a wrong value as well as a
/// missing one: a missing brand under `TEN_DLC`, a brand or campaign inherited under
/// `TEN_DLC` that your organization does not have yet, an unknown compliance key,
/// a bad type, a sender id the market does not allow, a `waba_id` that is not one
/// of the accounts shared into your organization, or a WhatsApp account Meta rejects.
/// `502` when Meta could not be reached to verify the WhatsApp account; nothing
/// was created, so retry.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class SenderProfileCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();public IReadOnlyDictionary<string, JsonElement> RawBodyData {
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
    public string? AgentTemplateID {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "agent_template_id"
            );
        }
        init { this._rawBodyData.Set("agent_template_id", value); }
    }

    /// <summary>
    /// Who pays for what this profile sends. { "inherit": true } bills the organization;
    /// { "inherit": false } (or an empty block) bills the profile only. Omitting
    /// the block bills the profile first, with the organization covering what the
    /// profile's balance cannot. Reads report that default as { "inherit": false
    /// }; GET /v3/me reports it in settings.billing_model.
    /// </summary>
    public Billing? Billing {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Billing>(
                "billing"
            );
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
    public SenderProfileCreateParamsChannels? Channels {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<SenderProfileCreateParamsChannels>(
                "channels"
            );
        }
        init { this._rawBodyData.Set("channels", value); }
    }

    /// <summary>
    /// The compliance values a market registers with. `brand` and `campaign` apply
    /// to US `TEN_DLC`; other markets use keys from their own requirements for answers.
    /// Upload files separately.
    /// </summary>
    public MarketCompliance? Compliance {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<MarketCompliance>(
                "compliance"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("compliance", value);
        }
    }

    public string? Description {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "description"
            );
        }
        init { this._rawBodyData.Set("description", value); }
    }

    /// <summary>
    /// Display name for the profile. Required.
    /// </summary>
    public string? Name {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "name"
            );
        }
        init {
            if (value == null) {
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
    public ApiEnum<string, Notifications>? Notifications {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, Notifications>>(
                "notifications"
            );
        }
        init { this._rawBodyData.Set("notifications", value); }
    }

    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
    public bool? Sandbox {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "sandbox"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("sandbox", value);
        }
    }

    /// <summary>
    /// Short name, which is also the SMS sender id — required. 3–11 characters of
    /// letters, numbers and spaces, with at least one letter.
    /// </summary>
    public string? ShortName {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "short_name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawBodyData.Set("short_name", value);
        }
    }

    public string? IdempotencyKey {
        get {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>(
                "Idempotency-Key"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawHeaderData.Set("Idempotency-Key", value);
        }
    }

    public SenderProfileCreateParams ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SenderProfileCreateParams (
        SenderProfileCreateParams senderProfileCreateParams
    ) : base(senderProfileCreateParams)
    { this._rawBodyData = new(senderProfileCreateParams._rawBodyData); }
    #pragma warning restore CS8618

    public SenderProfileCreateParams (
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
    SenderProfileCreateParams (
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
        ) ;
    }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(new Dictionary<string, JsonElement>(

    )
    {
        ["HeaderData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())),
        ["QueryData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())),
        ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
    }), ModelBase.ToStringSerializerOptions);

    public virtual bool Equals(SenderProfileCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)&&this._rawQueryData.Equals(other._rawQueryData)&&this._rawBodyData.Equals(
            other._rawBodyData
        ) ;
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + "/v3/sender-profiles"
        )
        {
            Query = this.QueryString(options)
        }.Uri ;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        ) ;
    }

    internal override void AddHeadersToRequest(
        HttpRequestMessage request, ClientOptions options
    )
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    { return 0; }
}

/// <summary>
/// Who pays for what this profile sends. { "inherit": true } bills the organization;
/// { "inherit": false } (or an empty block) bills the profile only. Omitting the
/// block bills the profile first, with the organization covering what the profile's
/// balance cannot. Reads report that default as { "inherit": false }; GET /v3/me
/// reports it in settings.billing_model.
/// </summary>
[JsonConverter(typeof(BillingConverter))]
public record class Billing : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Billing (
        SenderProfileBillingRequest value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public Billing (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SenderProfileBillingRequest"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSenderProfileBillingRequest(out var value)) {
///     // `value` is of type `SenderProfileBillingRequest`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSenderProfileBillingRequest(
        [NotNullWhen(true)] out SenderProfileBillingRequest? value
    )
    {
        value =this.Value as SenderProfileBillingRequest ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="JsonElement"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickJsonElement(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement([NotNullWhen(true)] out JsonElement? value)
    {
        value =this.Value as JsonElement? ;
        return value != null ;
    }

    /// <summary>
/// Calls the function parameter corresponding to the variant the instance was constructed with.
/// 
/// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
/// if you need your function parameters to return something.</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
/// that doesn't match any variant's expected shape).
/// </exception>
/// 
/// <example>
/// <code>
/// instance.Switch(
///     (SenderProfileBillingRequest value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SenderProfileBillingRequest> senderProfileBillingRequest,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SenderProfileBillingRequest value:
                senderProfileBillingRequest(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Billing");

        }
    }

    /// <summary>
/// Calls the function parameter corresponding to the variant the instance was constructed with and
/// returns its result.
/// 
/// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
/// if you don't need your function parameters to return a value.</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
/// that doesn't match any variant's expected shape).
/// </exception>
/// 
/// <example>
/// <code>
/// var result = instance.Match(
///     (SenderProfileBillingRequest value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SenderProfileBillingRequest, T> senderProfileBillingRequest,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SenderProfileBillingRequest value=>senderProfileBillingRequest(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Billing")
        } ;
    }

    public static implicit operator Billing (
        SenderProfileBillingRequest value
    )=> new(value) ;

    public static implicit operator Billing (JsonElement value)=> new(value) ;

    /// <summary>
/// Validates that the instance was constructed with a known variant and that this variant is valid
/// (based on its own <c>Validate</c> method).
/// 
/// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance does not pass validation.
/// </exception>
/// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new SentInvalidDataException("Data did not match any variant of Billing");
        }
        this.Switch((senderProfileBillingRequest) => senderProfileBillingRequest.Validate(),
        (_) => {});
    }

    public virtual bool Equals(Billing? other)
    =>other != null &&
    this.VariantIndex() == other.VariantIndex() &&
    JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    { return 0; }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(this.Json), ModelBase.ToStringSerializerOptions);

    int VariantIndex()
    {
        return this.Value switch
        { SenderProfileBillingRequest _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class BillingConverter : JsonConverter<Billing?>
{
    public override Billing? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(
            ref reader,
            options
        );
        try
        {
            var deserialized = JsonSerializer.Deserialize<SenderProfileBillingRequest>(element, options);
            if (deserialized != null) {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer, Billing? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// The channels the profile sends on. Each is independently the profile's own or
/// absent — none can be inherited, so none carries a mode and presence is the whole
/// of the request.              A profile can send SMS in several markets, but create
/// takes one — the market it starts in. Further markets are added through POST /v3/channels/sms
/// with x-profile-id, and a read returns them all as a list. Create stays singular
/// permanently rather than being a list that accepts one entry: the constraint is
/// in the type, and there is no later widening to break the contract.
/// </summary>
[JsonConverter(typeof(SenderProfileCreateParamsChannelsConverter))]
public record class SenderProfileCreateParamsChannels : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public SenderProfileCreateParamsChannels (
        SenderProfileSenderProfileChannels value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public SenderProfileCreateParamsChannels (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SenderProfileSenderProfileChannels"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSenderProfile(out var value)) {
///     // `value` is of type `SenderProfileSenderProfileChannels`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSenderProfile(
        [NotNullWhen(true)] out SenderProfileSenderProfileChannels? value
    )
    {
        value =this.Value as SenderProfileSenderProfileChannels ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="JsonElement"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickJsonElement(out var value)) {
///     // `value` is of type `JsonElement`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickJsonElement([NotNullWhen(true)] out JsonElement? value)
    {
        value =this.Value as JsonElement? ;
        return value != null ;
    }

    /// <summary>
/// Calls the function parameter corresponding to the variant the instance was constructed with.
/// 
/// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
/// if you need your function parameters to return something.</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
/// that doesn't match any variant's expected shape).
/// </exception>
/// 
/// <example>
/// <code>
/// instance.Switch(
///     (SenderProfileSenderProfileChannels value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SenderProfileSenderProfileChannels> senderProfile,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SenderProfileSenderProfileChannels value:
                senderProfile(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of SenderProfileCreateParamsChannels");

        }
    }

    /// <summary>
/// Calls the function parameter corresponding to the variant the instance was constructed with and
/// returns its result.
/// 
/// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
/// if you don't need your function parameters to return a value.</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
/// that doesn't match any variant's expected shape).
/// </exception>
/// 
/// <example>
/// <code>
/// var result = instance.Match(
///     (SenderProfileSenderProfileChannels value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SenderProfileSenderProfileChannels, T> senderProfile,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SenderProfileSenderProfileChannels value=>senderProfile(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of SenderProfileCreateParamsChannels")
        } ;
    }

    public static implicit operator SenderProfileCreateParamsChannels (
        SenderProfileSenderProfileChannels value
    )=> new(value) ;

    public static implicit operator SenderProfileCreateParamsChannels (
        JsonElement value
    )=> new(value) ;

    /// <summary>
/// Validates that the instance was constructed with a known variant and that this variant is valid
/// (based on its own <c>Validate</c> method).
/// 
/// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance does not pass validation.
/// </exception>
/// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new SentInvalidDataException("Data did not match any variant of SenderProfileCreateParamsChannels");
        }
        this.Switch((senderProfile) => senderProfile.Validate(), (_) => {});
    }

    public virtual bool Equals(SenderProfileCreateParamsChannels? other)
    =>other != null &&
    this.VariantIndex() == other.VariantIndex() &&
    JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    { return 0; }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(this.Json), ModelBase.ToStringSerializerOptions);

    int VariantIndex()
    {
        return this.Value switch
        { SenderProfileSenderProfileChannels _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class SenderProfileCreateParamsChannelsConverter : JsonConverter<SenderProfileCreateParamsChannels?>
{
    public override SenderProfileCreateParamsChannels? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(
            ref reader,
            options
        );
        try
        {
            var deserialized = JsonSerializer.Deserialize<SenderProfileSenderProfileChannels>(element, options);
            if (deserialized != null) {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        SenderProfileCreateParamsChannels? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// Who is notified about this profile's events: ORGANIZATION, SENDER_PROFILE, or
/// ORGANIZATION_AND_SENDER_PROFILE. Omitting it leaves the profile on the Organization default.
/// </summary>
[JsonConverter(typeof(NotificationsConverter))]
public enum Notifications
{
    Organization, SenderProfile, OrganizationAndSenderProfile
}

sealed class NotificationsConverter : JsonConverter<Notifications>
{
    public override Notifications Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "ORGANIZATION"=>Notifications.Organization,
            "SENDER_PROFILE"=>Notifications.SenderProfile,
            "ORGANIZATION_AND_SENDER_PROFILE"=>Notifications.OrganizationAndSenderProfile,
            _ =>(Notifications)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        Notifications value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            Notifications.Organization=>"ORGANIZATION",
            Notifications.SenderProfile=>"SENDER_PROFILE",
            Notifications.OrganizationAndSenderProfile=>"ORGANIZATION_AND_SENDER_PROFILE",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}