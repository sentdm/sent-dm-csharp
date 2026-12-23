using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Models.Webhooks;

/// <summary>
/// Body of a channel event: where one of the customer's channels stands in provisioning
/// and compliance. Delivered when a milestone moves — a registration filed, a verdict
/// returned, a resubmission asked for, a sender gone live — so a customer's own onboarding
/// UI does not have to poll GET /v3/channels.              The subject is one item,
/// never the account. A customer's "SMS channel" has no status; a market does. Country,
/// NumberType and SenderValue name which one, so a customer terminating only to Kosovo
/// never receives an event about US 10DLC.              Status is the stable half
/// of the contract. It is the same five-value set GET /v3/channels publishes, computed
/// through the same code, so an event and a read of the same market cannot disagree.
/// A subscriber that reads nothing but the status and the subject fields is a correct
/// subscriber. The sub-type on the envelope names the specific milestone and is
/// additive — that vocabulary comes from registries and carriers, which are parties
/// Sent does not control.              Status means provisioning and compliance are
/// complete, not that a send will succeed right now. An account can be suspended,
/// or a destination blocked by a routing rule, without either showing up here. Those
/// are separate surfaces and deliberately not modelled on this payload.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<WebhookChannelEventPayload, WebhookChannelEventPayloadFromRaw>))]
public sealed record class WebhookChannelEventPayload : JsonModel
{
    /// <summary>
    /// ISO 3166-1 alpha-2 destination, e.g. XK. An empty string means the source
    /// supplied no country, which can occur on rejection, deactivation and WhatsApp events.
    /// </summary>
    public required string Country {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "country"
            );
        }
        init { this._rawData.Set("country", value); }
    }

    /// <summary>
    /// The account whose market this is, named as on every other family. When an
    /// organization receives an event for one of its sender profiles this is the
    /// profile, so a reseller compares it with its own id and anything different
    /// is one of its profiles. Matches customer_id on GET /v3/channels and the sender
    /// profile's id. Together with channel, country, and number_type, it identifies
    /// the market.
    /// </summary>
    public string? AccountID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "account_id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("account_id", value);
        }
    }

    /// <summary>
    /// The channel this market belongs to: sms, whatsapp, or rcs. Never sent — that
    /// value belongs to message events, where it names the smart-routing brand rather
    /// than a channel that can be provisioned.
    /// </summary>
    public string? Channel {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "channel"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("channel", value);
        }
    }

    /// <summary>
    /// What this market has supplied for compliance, in the same shape as GET /v3/channels/sms/{country}/{type}.
    /// A US 10DLC market carries its brand and campaign when available, including
    /// their inheritance flags. Other markets carry their own documents, without
    /// a brand or campaign. When available, brand includes the registration ID and
    /// each entry in campaigns includes its campaign ID.              Includes supplied
    /// tax identifiers and contact details, as on the market read.
    /// Omitted when no compliance data is available, including sender release and
    /// removal events emitted after the market is deleted or cleared. Within the
    /// object, absent documents means they were not read, while an empty list means
    /// none were supplied.
    /// </summary>
    public WebhookChannelEventPayloadCompliance? Compliance {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<WebhookChannelEventPayloadCompliance>(
                "compliance"
            );
        }
        init { this._rawData.Set("compliance", value); }
    }

    /// <summary>
    /// The kind of sender the market uses, for example TEN_DLC, LOCAL, or ALPHANUMERIC.
    /// Omitted when the subject has no sender type of its own.
    /// </summary>
    public string? NumberType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "number_type"
            );
        }
        init { this._rawData.Set("number_type", value); }
    }

    /// <summary>
    /// Why the market reached this state, as a sentence to show a person: the specific
    /// explanation when one was given (a correction explained, a campaign lapse),
    /// otherwise what reason_code means for this market. WhatsApp includes a reason
    /// only when one was supplied. Use the code when available.
    /// </summary>
    public string? Reason {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "reason"
            );
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <summary>
    /// Why the market is not ACTIVE, as a stable code: an ErrorCodes CHANNEL_xxx
    /// value such as CHANNEL_001 (something you owe) or CHANNEL_002 (a correction
    /// was requested). The same code the channels resource reports for the market.
    /// Switch on this rather than on reason. Omitted while ACTIVE and on WhatsApp events.
    /// </summary>
    public string? ReasonCode {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "reason_code"
            );
        }
        init { this._rawData.Set("reason_code", value); }
    }

    /// <summary>
    /// The sender itself — a number in E.164, or an alphanumeric sender ID.
    ///         Always present, and null until a sender exists. The key is on every
    /// delivery so a subscriber reads one shape rather than branching on whether
    /// the field arrived — the same choice template_id makes on the message payload.
    ///              It can carry a value at any point in the lifecycle, not only
    /// once the market is live: a number ordered and not yet active at the carrier
    /// is already known during PROVISIONING, and an alphanumeric sender the customer
    /// chose themselves is known before anything is filed. It is null while the market
    /// is still waiting on a number, which for a US 10DLC registration is every
    /// event up to channel.activated.
    /// </summary>
    public string? SenderValue {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "sender_value"
            );
        }
        init { this._rawData.Set("sender_value", value); }
    }

    /// <summary>
    /// Where the market stands: PENDING_REVIEW, ACTION_NEEDED, PROVISIONING, ACTIVE
    /// or INACTIVE. PENDING_REVIEW means a registry or a carrier holds it and the
    /// wait is theirs; ACTION_NEEDED means it is yours; PROVISIONING means the verdict
    /// is in and Sent is acquiring the sender; INACTIVE means it had a working sender
    /// and no longer does.              Each event name is the transition into one
    /// of these, but the two are separate fields and may legitimately differ. A resubmission
    /// filed against a market whose sender is already live is channel.submitted carrying
    /// ACTIVE: a correction is with the registry and the sender keeps working. Read both.
    /// </summary>
    public string? Status {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "status"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("status", value);
        }
    }

    /// <summary>
    /// When the transition happened, in UTC (yyyy-MM-ddTHH:mm:ssZ).
    /// </summary>
    public string? UpdatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "updated_at"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("updated_at", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Country;
        _ = this.AccountID;
        _ = this.Channel;
        this.Compliance?.Validate();
        _ = this.NumberType;
        _ = this.Reason;
        _ = this.ReasonCode;
        _ = this.SenderValue;
        _ = this.Status;
        _ = this.UpdatedAt;
    }

    public WebhookChannelEventPayload ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookChannelEventPayload (
        WebhookChannelEventPayload webhookChannelEventPayload
    ) : base(webhookChannelEventPayload)
    {  }
    #pragma warning restore CS8618

    public WebhookChannelEventPayload (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookChannelEventPayload (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="WebhookChannelEventPayloadFromRaw.FromRawUnchecked"/>
    public static WebhookChannelEventPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }

    [SetsRequiredMembers]
    public WebhookChannelEventPayload (string country) : this()
    { this.Country = country; }
}

class WebhookChannelEventPayloadFromRaw : IFromRawJson<WebhookChannelEventPayload>
{
    /// <inheritdoc/>
    public WebhookChannelEventPayload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>WebhookChannelEventPayload.FromRawUnchecked(rawData);
}

/// <summary>
/// What this market has supplied for compliance, in the same shape as GET /v3/channels/sms/{country}/{type}.
/// A US 10DLC market carries its brand and campaign when available, including their
/// inheritance flags. Other markets carry their own documents, without a brand or
/// campaign. When available, brand includes the registration ID and each entry in
/// campaigns includes its campaign ID.              Includes supplied tax identifiers
/// and contact details, as on the market read.              Omitted when no compliance
/// data is available, including sender release and removal events emitted after the
/// market is deleted or cleared. Within the object, absent documents means they
/// were not read, while an empty list means none were supplied.
/// </summary>
[JsonConverter(typeof(WebhookChannelEventPayloadComplianceConverter))]
public record class WebhookChannelEventPayloadCompliance : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public WebhookChannelEventPayloadCompliance (
        SuppliedCompliance value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public WebhookChannelEventPayloadCompliance (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SuppliedCompliance"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSupplied(out var value)) {
///     // `value` is of type `SuppliedCompliance`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSupplied(
        [NotNullWhen(true)] out SuppliedCompliance? value
    )
    {
        value =this.Value as SuppliedCompliance ;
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
///     (SuppliedCompliance value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SuppliedCompliance> supplied, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SuppliedCompliance value:
                supplied(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of WebhookChannelEventPayloadCompliance");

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
///     (SuppliedCompliance value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<SuppliedCompliance, T> supplied, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            SuppliedCompliance value=>supplied(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of WebhookChannelEventPayloadCompliance")
        } ;
    }

    public static implicit operator WebhookChannelEventPayloadCompliance (
        SuppliedCompliance value
    )=> new(value) ;

    public static implicit operator WebhookChannelEventPayloadCompliance (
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
            throw new SentInvalidDataException("Data did not match any variant of WebhookChannelEventPayloadCompliance");
        }
        this.Switch((supplied) => supplied.Validate(), (_) => {});
    }

    public virtual bool Equals(WebhookChannelEventPayloadCompliance? other)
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
        { SuppliedCompliance _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class WebhookChannelEventPayloadComplianceConverter : JsonConverter<WebhookChannelEventPayloadCompliance?>
{
    public override WebhookChannelEventPayloadCompliance? Read(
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
            var deserialized = JsonSerializer.Deserialize<SuppliedCompliance>(element, options);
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
        WebhookChannelEventPayloadCompliance? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}