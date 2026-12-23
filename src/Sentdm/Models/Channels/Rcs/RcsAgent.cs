using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Channels.Rcs;

/// <summary>
/// An RCS agent as its owner sees it: the order form back, plus where the submission
/// stands.              Not RcsSenderResponse. That one is the admin projection and
/// carries the pipeline we track about a customer's request — internalStatus, statusReason,
/// isLaunched — and the S3 keys behind the assets. None of that is the customer's
/// to read: an internal status is a note to ourselves, and an S3 key is a storage
/// detail that would become a contract the moment it was published.
/// What is here is what the caller sent, in the names it sent them under, plus the
/// three things only we can answer: the record's id, its status, and the number
/// it sends from. So a read after a write shows the form as stored rather than as echoed.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<RcsAgent, RcsAgentFromRaw>))]
public sealed record class RcsAgent : JsonModel
{
    /// <summary>
    /// The agent record. Stable across the whole approval, and what support will
    /// ask for.              Nullable and omitted when absent: a sender profile
    /// with RCS intent records the channel but has no agent until the order form
    /// is submitted, so no id exists to report. A zero GUID is not a valid id and
    /// is worse than the field being absent.
    /// </summary>
    public string? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "id"
            );
        }
        init { this._rawData.Set("id", value); }
    }

    public string? AgentUseCase {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "agent_use_case"
            );
        }
        init { this._rawData.Set("agent_use_case", value); }
    }

    public string? BrandColor {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brand_color"
            );
        }
        init { this._rawData.Set("brand_color", value); }
    }

    public string? BrandEmail {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brand_email"
            );
        }
        init { this._rawData.Set("brand_email", value); }
    }

    public string? BrandName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brand_name"
            );
        }
        init { this._rawData.Set("brand_name", value); }
    }

    public string? BrandPhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brand_phone_number"
            );
        }
        init { this._rawData.Set("brand_phone_number", value); }
    }

    public string? BriefCompanyDescription {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brief_company_description"
            );
        }
        init { this._rawData.Set("brief_company_description", value); }
    }

    public string? CompanyEin {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "company_ein"
            );
        }
        init { this._rawData.Set("company_ein", value); }
    }

    public string? ContactNameAndTitle {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "contact_name_and_title"
            );
        }
        init { this._rawData.Set("contact_name_and_title", value); }
    }

    /// <summary>
    /// Omitted when no real agent record exists — the intent-only path has no creation timestamp.
    /// </summary>
    public DateTimeOffset? CreatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "created_at"
            );
        }
        init { this._rawData.Set("created_at", value); }
    }

    public string? CustomerSupportEmail {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "customer_support_email"
            );
        }
        init { this._rawData.Set("customer_support_email", value); }
    }

    public string? CustomerSupportPhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "customer_support_phone_number"
            );
        }
        init { this._rawData.Set("customer_support_phone_number", value); }
    }

    public string? Description {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "description"
            );
        }
        init { this._rawData.Set("description", value); }
    }

    public string? DisplayName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "display_name"
            );
        }
        init { this._rawData.Set("display_name", value); }
    }

    public string? EntityType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "entity_type"
            );
        }
        init { this._rawData.Set("entity_type", value); }
    }

    public string? HelpMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "help_message"
            );
        }
        init { this._rawData.Set("help_message", value); }
    }

    /// <summary>
    /// The registered address of the company behind the agent.
    /// </summary>
    public OfficialAddress? OfficialAddress {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<OfficialAddress>(
                "official_address"
            );
        }
        init { this._rawData.Set("official_address", value); }
    }

    public string? OptInProcessDescription {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "opt_in_process_description"
            );
        }
        init { this._rawData.Set("opt_in_process_description", value); }
    }

    /// <summary>
    /// The number the agent sends from, derived from brand_phone_number.
    /// </summary>
    public string? PhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "phone_number"
            );
        }
        init { this._rawData.Set("phone_number", value); }
    }

    public string? PrivacyPolicyUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "privacy_policy_url"
            );
        }
        init { this._rawData.Set("privacy_policy_url", value); }
    }

    /// <summary>
    /// A sentence for reason_code, saying what to do where it is yours. Omitted while ACTIVE.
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
    /// Why the agent is not ACTIVE, as a stable code: an ErrorCodes CHANNEL_xxx value
    /// such as CHANNEL_001 (something you owe) or CHANNEL_009 (under review). Switch
    /// on this rather than on reason. Omitted while ACTIVE. Read-only; when nothing
    /// more specific is known it is the generic reason for the status.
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

    public IReadOnlyList<string>? SampleMessages {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>(
                "sample_messages"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<string>?>(
                "sample_messages",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? StartMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "start_message"
            );
        }
        init { this._rawData.Set("start_message", value); }
    }

    /// <summary>
    /// Where the agent stands, in terms of who is holding it up — PROVISIONING,
    /// ACTION_NEEDED, PENDING_REVIEW or ACTIVE.              Resolved from both of
    /// the provider's axes rather than reported raw: an agent whose resubmission
    /// we have asked for reads ACTION_NEEDED however its carrier status still reads,
    /// and an agent not yet handed over reads PROVISIONING rather than pending a
    /// review nobody has started.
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

    public string? StopMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "stop_message"
            );
        }
        init { this._rawData.Set("stop_message", value); }
    }

    public string? TermsAndConditionsUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "terms_and_conditions_url"
            );
        }
        init { this._rawData.Set("terms_and_conditions_url", value); }
    }

    public string? WebsiteUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "website_url"
            );
        }
        init { this._rawData.Set("website_url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AgentUseCase;
        _ = this.BrandColor;
        _ = this.BrandEmail;
        _ = this.BrandName;
        _ = this.BrandPhoneNumber;
        _ = this.BriefCompanyDescription;
        _ = this.CompanyEin;
        _ = this.ContactNameAndTitle;
        _ = this.CreatedAt;
        _ = this.CustomerSupportEmail;
        _ = this.CustomerSupportPhoneNumber;
        _ = this.Description;
        _ = this.DisplayName;
        _ = this.EntityType;
        _ = this.HelpMessage;
        this.OfficialAddress?.Validate();
        _ = this.OptInProcessDescription;
        _ = this.PhoneNumber;
        _ = this.PrivacyPolicyUrl;
        _ = this.Reason;
        _ = this.ReasonCode;
        _ = this.SampleMessages;
        _ = this.StartMessage;
        this.Status?.Validate();
        _ = this.StopMessage;
        _ = this.TermsAndConditionsUrl;
        _ = this.WebsiteUrl;
    }

    public RcsAgent ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public RcsAgent (RcsAgent rcsAgent) : base(rcsAgent)
    {  }
    #pragma warning restore CS8618

    public RcsAgent (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    RcsAgent (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="RcsAgentFromRaw.FromRawUnchecked"/>
    public static RcsAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class RcsAgentFromRaw : IFromRawJson<RcsAgent>
{
    /// <inheritdoc/>
    public RcsAgent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>RcsAgent.FromRawUnchecked(rawData);
}

/// <summary>
/// The registered address of the company behind the agent.
/// </summary>
[JsonConverter(typeof(OfficialAddressConverter))]
public record class OfficialAddress : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public OfficialAddress (RcsAddress value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public OfficialAddress (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="RcsAddress"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickRcs(out var value)) {
///     // `value` is of type `RcsAddress`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickRcs([NotNullWhen(true)] out RcsAddress? value)
    {
        value =this.Value as RcsAddress ;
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
///     (RcsAddress value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(Action<RcsAddress> rcs, Action<JsonElement> jsonElement)
    {
        switch (this.Value)
        {
            case RcsAddress value:
                rcs(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of OfficialAddress");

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
///     (RcsAddress value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<RcsAddress, T> rcs, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            RcsAddress value=>rcs(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of OfficialAddress")
        } ;
    }

    public static implicit operator OfficialAddress (
        RcsAddress value
    )=> new(value) ;

    public static implicit operator OfficialAddress (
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
            throw new SentInvalidDataException("Data did not match any variant of OfficialAddress");
        }
        this.Switch((rcs) => rcs.Validate(), (_) => {});
    }

    public virtual bool Equals(OfficialAddress? other)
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
        { RcsAddress _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class OfficialAddressConverter : JsonConverter<OfficialAddress?>
{
    public override OfficialAddress? Read(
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
            var deserialized = JsonSerializer.Deserialize<RcsAddress>(element, options);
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
        OfficialAddress? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Where the agent stands, in terms of who is holding it up — PROVISIONING, ACTION_NEEDED,
/// PENDING_REVIEW or ACTIVE.              Resolved from both of the provider's axes
/// rather than reported raw: an agent whose resubmission we have asked for reads
/// ACTION_NEEDED however its carrier status still reads, and an agent not yet handed
/// over reads PROVISIONING rather than pending a review nobody has started.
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
    Active
}sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "PROVISIONING"=>Status.Provisioning,
            "ACTION_NEEDED"=>Status.ActionNeeded,
            "PENDING_REVIEW"=>Status.PendingReview,
            "ACTIVE"=>Status.Active,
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
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}