using System = System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Sms;

namespace Sentdm.Models.Channels.Markets;

/// <summary>
/// One market the profile sends in on a channel — its sender, where that sender stands,
/// and what the market wants. Named for no one channel, as the routes it answers
/// are not (/v3/channels/{channel}/{country}/{type}); SMS is the channel with markets
/// today.              A profile may send in several: it is a tenant, not a market.
/// Each carries its own status, because a profile can be live in one country and
/// mid-registration in another — and each carries what it still owes, rather than
/// that being reported in a separate array a caller has to join on.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ChannelMarket, ChannelMarketFromRaw>))]
public sealed record class ChannelMarket : JsonModel
{
    /// <summary>
    /// Channel reads, including lists, can include this market's identity and documents.
    /// Sender profile responses put compliance at the profile root and leave this
    /// field unset.
    /// </summary>
    public ChannelMarketCompliance? Compliance {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ChannelMarketCompliance>(
                "compliance"
            );
        }
        init { this._rawData.Set("compliance", value); }
    }

    public string? Country {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "country"
            );
        }
        init { this._rawData.Set("country", value); }
    }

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
    /// Every number this market holds or is still owed, each with its area code
    /// and its own status (ACTIVE once it can send, PROVISIONING while it is still
    /// to be assigned, INACTIVE once it could send and no longer can). One entry
    /// for a market holding one number. US 10DLC numbers are assigned when the campaign
    /// is approved, so they read as owed until then. Read-only.
    /// </summary>
    public IReadOnlyList<SmsNumber>? Numbers {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<SmsNumber>>(
                "numbers"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<SmsNumber>?>(
                "numbers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// A sentence for reason_code: this market's own explanation, naming what is
    /// outstanding where that is you. Omitted while ACTIVE.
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
    /// value such as CHANNEL_001 (something you owe) or CHANNEL_009 (under review).
    /// Switch on this rather than on reason. Omitted while ACTIVE. Read-only; when
    /// nothing more specific is known it is the generic reason for the status.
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
    /// Where this market's sender stands, in terms of who is holding it up — PROVISIONING,
    /// ACTION_NEEDED, PENDING_REVIEW, ACTIVE or INACTIVE. Read-only.
    ///  Resolved rather than reported raw: a live sender reads ACTIVE whatever it
    /// still owes, a market with outstanding requirements or an open resubmission
    /// request reads ACTION_NEEDED, and a market that registers with a regime reads
    /// PENDING_REVIEW once its brand exists — filing to The Campaign Registry is
    /// ours to do and need not have happened yet, so a dedicated brand created through
    /// this API reads PENDING_REVIEW from the moment it is stored.              Describes
    /// whether the market can send, not each number: a market holding several numbers
    /// reads ACTIVE as soon as one of them is, whatever the others are doing. Each
    /// number's own status is in numbers.
    /// </summary>
    public ApiEnum<string, Status>? Status {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Status>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Compliance?.Validate();
        _ = this.Country;
        _ = this.NumberType;
        foreach (var item in this.Numbers ?? [])
        {
            item.Validate();
        }
        _ = this.Reason;
        _ = this.ReasonCode;
        this.Status?.Validate();
    }

    public ChannelMarket ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public ChannelMarket (ChannelMarket channelMarket) : base(channelMarket)
    {  }
    #pragma warning restore CS8618

    public ChannelMarket (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    ChannelMarket (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="ChannelMarketFromRaw.FromRawUnchecked"/>
    public static ChannelMarket FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class ChannelMarketFromRaw : IFromRawJson<ChannelMarket>
{
    /// <inheritdoc/>
    public ChannelMarket FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>ChannelMarket.FromRawUnchecked(rawData);
}

/// <summary>
/// Channel reads, including lists, can include this market's identity and documents.
/// Sender profile responses put compliance at the profile root and leave this field unset.
/// </summary>
[JsonConverter(typeof(ChannelMarketComplianceConverter))]
public record class ChannelMarketCompliance : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ChannelMarketCompliance (
        SuppliedCompliance value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ChannelMarketCompliance (JsonElement element)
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
        System::Action<SuppliedCompliance> supplied,
        System::Action<JsonElement> jsonElement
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
                throw new SentInvalidDataException("Data did not match any variant of ChannelMarketCompliance");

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
    (
        System::Func<SuppliedCompliance, T> supplied,
        System::Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SuppliedCompliance value=>supplied(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ChannelMarketCompliance")
        } ;
    }

    public static implicit operator ChannelMarketCompliance (
        SuppliedCompliance value
    )=> new(value) ;

    public static implicit operator ChannelMarketCompliance (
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
            throw new SentInvalidDataException("Data did not match any variant of ChannelMarketCompliance");
        }
        this.Switch((supplied) => supplied.Validate(), (_) => {});
    }

    public virtual bool Equals(ChannelMarketCompliance? other)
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
}sealed class ChannelMarketComplianceConverter : JsonConverter<ChannelMarketCompliance?>
{
    public override ChannelMarketCompliance? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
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
        catch (System::Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<JsonElement>(element, options));
        }
        catch (System::Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        ChannelMarketCompliance? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Where this market's sender stands, in terms of who is holding it up — PROVISIONING,
/// ACTION_NEEDED, PENDING_REVIEW, ACTIVE or INACTIVE. Read-only.              Resolved
/// rather than reported raw: a live sender reads ACTIVE whatever it still owes, a
/// market with outstanding requirements or an open resubmission request reads ACTION_NEEDED,
/// and a market that registers with a regime reads PENDING_REVIEW once its brand
/// exists — filing to The Campaign Registry is ours to do and need not have happened
/// yet, so a dedicated brand created through this API reads PENDING_REVIEW from
/// the moment it is stored.              Describes whether the market can send, not
/// each number: a market holding several numbers reads ACTIVE as soon as one of
/// them is, whatever the others are doing. Each number's own status is in numbers.
/// </summary>
[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    /// <summary>
    /// We are working on it and there is nothing for you to do — a number is being
    /// procured, or a registration is being assembled. Minutes to hours.
    /// </summary>
    Provisioning,
    /// <summary>
    /// **Waiting on you.** Something the market asks for has not been supplied,
    /// a regulator rejected what was, or we have asked you to correct and resubmit
    /// your identity data. Nothing progresses until you act. For an SMS market,
    /// `GET /v3/channels/sms/{country}/{type}` names what it wants and `PATCH` on
    /// the same path supplies it — compliance values, documents and numbers alike.
    /// </summary>
    ActionNeeded,
    /// <summary>
    /// With a regulator or carrier — filed, or assembled and queued for us to file
    /// — and their answer is what moves it, to `ACTIVE` or back to `ACTION_NEEDED`.
    /// Nothing on your side changes it. Days for SMS, weeks for RCS.
    /// </summary>
    PendingReview,
    /// <summary>
    /// Can carry traffic now. A channel a sender profile runs on its organization's
    /// reads `ACTIVE` too — it sends, which is what the field is about.
    /// </summary>
    Active,
    /// <summary>
    /// **It had a working sender and no longer does** — the number was released,
    /// or the campaign it carried lapsed. Distinct from `PROVISIONING`, which means
    /// it has never sent yet: the same absence of a sender, opposite news. Sends
    /// will fail until it returns to `ACTIVE`.
    /// </summary>
    Inactive
}sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "PROVISIONING"=>Status.Provisioning,
            "ACTION_NEEDED"=>Status.ActionNeeded,
            "PENDING_REVIEW"=>Status.PendingReview,
            "ACTIVE"=>Status.Active,
            "INACTIVE"=>Status.Inactive,
            _ =>(Status)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer, Status value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            Status.Provisioning=>"PROVISIONING",
            Status.ActionNeeded=>"ACTION_NEEDED",
            Status.PendingReview=>"PENDING_REVIEW",
            Status.Active=>"ACTIVE",
            Status.Inactive=>"INACTIVE",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}