using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Me;

/// <summary>
/// Account response for GET /v3/me endpoint. Returns organization (with profiles),
/// user (standalone), or profile (child of an organization) data depending on the
/// API key type. Always includes messaging channel configuration.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Account, AccountFromRaw>))]
public sealed record class Account : JsonModel
{
    /// <summary>
    /// Customer ID (organization, account, or profile)
    /// </summary>
    public string? ID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("id", value);
        }
    }

    /// <summary>
    /// Messaging channel configuration. All three channels are always present. Each
    /// channel has a "configured" flag; configured channels expose additional details.
    /// </summary>
    public AccountChannels? Channels {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<AccountChannels>(
                "channels"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("channels", value);
        }
    }

    /// <summary>
    /// When the account was created
    /// </summary>
    public DateTimeOffset? CreatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "created_at"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("created_at", value);
        }
    }

    /// <summary>
    /// Account description
    /// </summary>
    public string? Description {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "description"
            );
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// Contact email address
    /// </summary>
    public string? Email {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "email"
            );
        }
        init { this._rawData.Set("email", value); }
    }

    /// <summary>
    /// Whether this account may mark a template for automatic creation on its sender
    /// profiles. Granted by Sent per account and off by default, so it is what a
    /// template-create form reads to decide whether to offer the option at all —
    /// marking a template without it does nothing.              Top-level rather
    /// than inside settings, which is written for type: "profile" only and so would
    /// never carry it to the account type that can act on it.              This
    /// is the capability, not the stored flag: a profile reports false whatever
    /// its own row holds. A sender profile owns no sender profiles, so a template
    /// it marked would have nothing to be created on and the fan-out would never
    /// read the flag. The admin GET /customers/{id} reports the stored value instead,
    /// because that is the one an operator granted.
    /// </summary>
    public bool? EnableTemplateAutoCreationForSp {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "enable_template_auto_creation_for_sp"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("enable_template_auto_creation_for_sp", value);
        }
    }

    /// <summary>
    /// Account icon URL
    /// </summary>
    public string? Icon {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "icon"
            );
        }
        init { this._rawData.Set("icon", value); }
    }

    /// <summary>
    /// Account name
    /// </summary>
    public string? Name {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("name", value);
        }
    }

    /// <summary>
    /// Organization ID (only for profile type — the parent organization)
    /// </summary>
    public string? OrganizationID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "organization_id"
            );
        }
        init { this._rawData.Set("organization_id", value); }
    }

    /// <summary>
    /// List of profiles (populated for organization type, empty for user and profile types)
    /// </summary>
    public IReadOnlyList<AccountProfile>? Profiles {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<AccountProfile>>(
                "profiles"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<AccountProfile>?>(
                "profiles",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Configured US SMS sender: a phone number, short code or alphanumeric sender
    /// ID. Null when the account has no US SMS sender.              The same value
    /// as channels.sms.phone_number. Neither name is preferred over the other and
    /// neither is deprecated.              The same value, not the same presence:
    /// this key is always written, including as null, whereas channels.sms.phone_number
    /// is left out entirely when there is no sender.
    /// </summary>
    public string? SendingPhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "sending_phone_number"
            );
        }
        init { this._rawData.Set("sending_phone_number", value); }
    }

    /// <summary>
    /// The account that holds sending_phone_number in number inventory: normally
    /// this account itself, and a different account when the number is held elsewhere.
    /// Null when there is no US sender, or when the sender is not a number drawn
    /// from inventory — an alphanumeric sender ID or a short code.
    /// </summary>
    public string? SendingPhoneNumberProfileID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "sending_phone_number_profile_id"
            );
        }
        init { this._rawData.Set("sending_phone_number_profile_id", value); }
    }

    /// <summary>
    /// Profile settings (only for profile type)
    /// </summary>
    public Settings? Settings {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Settings>(
                "settings"
            );
        }
        init { this._rawData.Set("settings", value); }
    }

    /// <summary>
    /// Short name / abbreviation (only for profile type)
    /// </summary>
    public string? ShortName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "short_name"
            );
        }
        init { this._rawData.Set("short_name", value); }
    }

    /// <summary>
    /// Profile status (only for profile type): incomplete, pending_review, approved, etc.
    /// </summary>
    public string? Status {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Account type: "organization" (has profiles), "user" (no profiles), or "profile"
    /// (child of an organization)
    /// </summary>
    public string? Type {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "type"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("type", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Channels?.Validate();
        _ = this.CreatedAt;
        _ = this.Description;
        _ = this.Email;
        _ = this.EnableTemplateAutoCreationForSp;
        _ = this.Icon;
        _ = this.Name;
        _ = this.OrganizationID;
        foreach (var item in this.Profiles ?? [])
        {
            item.Validate();
        }
        _ = this.SendingPhoneNumber;
        _ = this.SendingPhoneNumberProfileID;
        this.Settings?.Validate();
        _ = this.ShortName;
        _ = this.Status;
        _ = this.Type;
    }

    public Account ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public Account (Account account) : base(account)
    {  }
    #pragma warning restore CS8618

    public Account (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    Account (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="AccountFromRaw.FromRawUnchecked"/>
    public static Account FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class AccountFromRaw : IFromRawJson<Account>
{
    /// <inheritdoc/>
    public Account FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>Account.FromRawUnchecked(rawData);
}

/// <summary>
/// Profile settings (only for profile type)
/// </summary>
[JsonConverter(typeof(SettingsConverter))]
public record class Settings : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Settings (ProfileSettings value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Settings (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="ProfileSettings"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickProfile(out var value)) {
///     // `value` is of type `ProfileSettings`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickProfile([NotNullWhen(true)] out ProfileSettings? value)
    {
        value =this.Value as ProfileSettings ;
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
///     (ProfileSettings value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<ProfileSettings> profile, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case ProfileSettings value:
                profile(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of Settings");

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
///     (ProfileSettings value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<ProfileSettings, T> profile, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            ProfileSettings value=>profile(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of Settings")
        } ;
    }

    public static implicit operator Settings (
        ProfileSettings value
    )=> new(value) ;

    public static implicit operator Settings (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Settings");
        }
        this.Switch((profile) => profile.Validate(), (_) => {});
    }

    public virtual bool Equals(Settings? other)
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
        { ProfileSettings _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class SettingsConverter : JsonConverter<Settings?>
{
    public override Settings? Read(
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
            var deserialized = JsonSerializer.Deserialize<ProfileSettings>(element, options);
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
        Utf8JsonWriter writer, Settings? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}