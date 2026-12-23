using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Profiles;

/// <summary>
/// Detailed profile response for v3 API
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ProfileDetail, ProfileDetailFromRaw>))]
public sealed record class ProfileDetail : JsonModel
{
    /// <summary>
    /// Profile unique identifier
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
    /// Always false. A profile no longer shares contacts with sibling profiles —
    /// it sees only what it owns. Retained so existing v3 clients reading allow_contact_sharing
    /// keep deserializing; it carries no information.
    /// </summary>
    [Obsolete("deprecated")]
    public bool? AllowContactSharing {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "allow_contact_sharing"
            );
        }
        init { this._rawData.Set("allow_contact_sharing", value); }
    }

    /// <summary>
    /// Whether number changes are allowed during onboarding. Populated on writes only.
    /// </summary>
    public bool? AllowNumberChangeDuringOnboarding {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "allow_number_change_during_onboarding"
            );
        }
        init {
            this._rawData.Set("allow_number_change_during_onboarding", value);
        }
    }

    /// <summary>
    /// Always false. A profile no longer shares templates with sibling profiles.
    /// Retained so existing v3 clients reading allow_template_sharing keep deserializing;
    /// it carries no information.
    /// </summary>
    [Obsolete("deprecated")]
    public bool? AllowTemplateSharing {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "allow_template_sharing"
            );
        }
        init { this._rawData.Set("allow_template_sharing", value); }
    }

    /// <summary>
    /// Legacy field. Live profile responses leave it unset for every billing model.
    /// </summary>
    public ProfileDetailBillingContact? BillingContact {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ProfileDetailBillingContact>(
                "billing_contact"
            );
        }
        init { this._rawData.Set("billing_contact", value); }
    }

    /// <summary>
    /// Billing model: profile, organization, or profile_and_organization
    /// </summary>
    public string? BillingModel {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "billing_model"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("billing_model", value);
        }
    }

    /// <summary>
    /// Brand associated with this profile. Null if no brand has been configured
    /// yet. Includes KYC information and TCR registration status.
    /// </summary>
    public ProfileDetailBrand? Brand {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ProfileDetailBrand>(
                "brand"
            );
        }
        init { this._rawData.Set("brand", value); }
    }

    /// <summary>
    /// When the profile was created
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
    /// Profile description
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
    /// Profile email (inherited from organization)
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
    /// Profile icon URL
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
    /// Always false. A profile no longer inherits its organization's contacts. Retained
    /// so existing v3 clients reading inherit_contacts keep deserializing; it carries
    /// no information.
    /// </summary>
    [Obsolete("deprecated")]
    public bool? InheritContacts {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "inherit_contacts"
            );
        }
        init { this._rawData.Set("inherit_contacts", value); }
    }

    /// <summary>
    /// Whether this profile inherits TCR brand from the organization
    /// </summary>
    public bool? InheritTcrBrand {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "inherit_tcr_brand"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("inherit_tcr_brand", value);
        }
    }

    /// <summary>
    /// Whether this profile inherits TCR campaign from the organization
    /// </summary>
    public bool? InheritTcrCampaign {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "inherit_tcr_campaign"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("inherit_tcr_campaign", value);
        }
    }

    /// <summary>
    /// Always false. A profile no longer inherits its organization's templates.
    /// Retained so existing v3 clients reading inherit_templates keep deserializing;
    /// it carries no information.
    /// </summary>
    [Obsolete("deprecated")]
    public bool? InheritTemplates {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>(
                "inherit_templates"
            );
        }
        init { this._rawData.Set("inherit_templates", value); }
    }

    /// <summary>
    /// Profile name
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
    /// Parent organization ID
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
    /// SMS number when available on create or update. Unset on list and detail reads.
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
    /// Deprecated. Always null. Sender borrowing is gone: a profile no longer points
    /// at another profile for its SMS sender, and every profile owns the sender it
    /// sends from.              Kept on the wire, and never populated, because those
    /// are two different promises. Removing the key changes the response's shape
    /// — a generated client loses the property and stops compiling on the next regenerate,
    /// for a value that is now null for every profile in existence. Keeping it null
    /// costs a key and breaks nobody, and null is the honest answer rather than a
    /// placeholder: there is no borrowing left to report.              Nothing could
    /// populate it. Migration 260813161500 dropped the column and copied each borrower
    /// its own channel-provider row; its Down() says outright that the borrower-to-lender
    /// pairing is not recoverable. The only surviving trace is a notes string on
    /// the copied row.
    /// </summary>
    [Obsolete("deprecated")]
    public string? SendingPhoneNumberProfileID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "sending_phone_number_profile_id"
            );
        }
        init { this._rawData.Set("sending_phone_number_profile_id", value); }
    }

    [Obsolete("deprecated")]
    public string? SendingWhatsappNumberProfileID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "sending_whatsapp_number_profile_id"
            );
        }
        init { this._rawData.Set("sending_whatsapp_number_profile_id", value); }
    }

    /// <summary>
    /// Profile short name/abbreviation. 3–11 characters: letters, numbers, and spaces
    /// only, with at least one letter.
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
    /// Profile setup status: incomplete, processing, pending_review or approved.
    /// </summary>
    public ApiEnum<string, ProfileDetailStatus>? Status {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ProfileDetailStatus>>(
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
    /// When the profile was last updated
    /// </summary>
    public DateTimeOffset? UpdatedAt {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>(
                "updated_at"
            );
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// WhatsApp Business Account ID on live creation with supplied credentials.
    /// Unset on reads and updates.
    /// </summary>
    public string? WabaID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "waba_id"
            );
        }
        init { this._rawData.Set("waba_id", value); }
    }

    /// <summary>
    /// WhatsApp number when available on create or update. Unset on list and detail reads.
    /// </summary>
    public string? WhatsappPhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "whatsapp_phone_number"
            );
        }
        init { this._rawData.Set("whatsapp_phone_number", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.AllowContactSharing;
        _ = this.AllowNumberChangeDuringOnboarding;
        _ = this.AllowTemplateSharing;
        this.BillingContact?.Validate();
        _ = this.BillingModel;
        this.Brand?.Validate();
        _ = this.CreatedAt;
        _ = this.Description;
        _ = this.Email;
        _ = this.Icon;
        _ = this.InheritContacts;
        _ = this.InheritTcrBrand;
        _ = this.InheritTcrCampaign;
        _ = this.InheritTemplates;
        _ = this.Name;
        _ = this.OrganizationID;
        _ = this.SendingPhoneNumber;
        _ = this.SendingPhoneNumberProfileID;
        _ = this.SendingWhatsappNumberProfileID;
        _ = this.ShortName;
        this.Status?.Validate();
        _ = this.UpdatedAt;
        _ = this.WabaID;
        _ = this.WhatsappPhoneNumber;
    }

    public ProfileDetail ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProfileDetail (ProfileDetail profileDetail) : base(profileDetail)
    {  }
    #pragma warning restore CS8618

    public ProfileDetail (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    ProfileDetail (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="ProfileDetailFromRaw.FromRawUnchecked"/>
    public static ProfileDetail FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class ProfileDetailFromRaw : IFromRawJson<ProfileDetail>
{
    /// <inheritdoc/>
    public ProfileDetail FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>ProfileDetail.FromRawUnchecked(rawData);
}

/// <summary>
/// Legacy field. Live profile responses leave it unset for every billing model.
/// </summary>
[JsonConverter(typeof(ProfileDetailBillingContactConverter))]
public record class ProfileDetailBillingContact : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ProfileDetailBillingContact (
        ProfileBillingContact value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ProfileDetailBillingContact (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="ProfileBillingContact"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickBillingContact(out var value)) {
///     // `value` is of type `ProfileBillingContact`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickBillingContact(
        [NotNullWhen(true)] out ProfileBillingContact? value
    )
    {
        value =this.Value as ProfileBillingContact ;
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
///     (ProfileBillingContact value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<ProfileBillingContact> billingContact,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case ProfileBillingContact value:
                billingContact(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ProfileDetailBillingContact");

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
///     (ProfileBillingContact value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<ProfileBillingContact, T> billingContact,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            ProfileBillingContact value=>billingContact(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ProfileDetailBillingContact")
        } ;
    }

    public static implicit operator ProfileDetailBillingContact (
        ProfileBillingContact value
    )=> new(value) ;

    public static implicit operator ProfileDetailBillingContact (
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
            throw new SentInvalidDataException("Data did not match any variant of ProfileDetailBillingContact");
        }
        this.Switch((billingContact) => billingContact.Validate(), (_) => {});
    }

    public virtual bool Equals(ProfileDetailBillingContact? other)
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
        { ProfileBillingContact _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class ProfileDetailBillingContactConverter : JsonConverter<ProfileDetailBillingContact?>
{
    public override ProfileDetailBillingContact? Read(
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
            var deserialized = JsonSerializer.Deserialize<ProfileBillingContact>(element, options);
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
        ProfileDetailBillingContact? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Brand associated with this profile. Null if no brand has been configured yet.
/// Includes KYC information and TCR registration status.
/// </summary>
[JsonConverter(typeof(ProfileDetailBrandConverter))]
public record class ProfileDetailBrand : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ProfileDetailBrand (BrandWithKyc value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ProfileDetailBrand (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="BrandWithKyc"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickWithKyc(out var value)) {
///     // `value` is of type `BrandWithKyc`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickWithKyc([NotNullWhen(true)] out BrandWithKyc? value)
    {
        value =this.Value as BrandWithKyc ;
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
///     (BrandWithKyc value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<BrandWithKyc> withKyc, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case BrandWithKyc value:
                withKyc(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ProfileDetailBrand");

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
///     (BrandWithKyc value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<BrandWithKyc, T> withKyc, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            BrandWithKyc value=>withKyc(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ProfileDetailBrand")
        } ;
    }

    public static implicit operator ProfileDetailBrand (
        BrandWithKyc value
    )=> new(value) ;

    public static implicit operator ProfileDetailBrand (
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
            throw new SentInvalidDataException("Data did not match any variant of ProfileDetailBrand");
        }
        this.Switch((withKyc) => withKyc.Validate(), (_) => {});
    }

    public virtual bool Equals(ProfileDetailBrand? other)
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
        { BrandWithKyc _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}sealed class ProfileDetailBrandConverter : JsonConverter<ProfileDetailBrand?>
{
    public override ProfileDetailBrand? Read(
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
            var deserialized = JsonSerializer.Deserialize<BrandWithKyc>(element, options);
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
        ProfileDetailBrand? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}/// <summary>
/// Profile setup status: incomplete, processing, pending_review or approved.
/// </summary>
[JsonConverter(typeof(ProfileDetailStatusConverter))]
public enum ProfileDetailStatus
{
    Incomplete, Processing, PendingReview, Approved
}sealed class ProfileDetailStatusConverter : JsonConverter<ProfileDetailStatus>
{
    public override ProfileDetailStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "incomplete"=>ProfileDetailStatus.Incomplete,
            "processing"=>ProfileDetailStatus.Processing,
            "pending_review"=>ProfileDetailStatus.PendingReview,
            "approved"=>ProfileDetailStatus.Approved,
            _ =>(ProfileDetailStatus)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ProfileDetailStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            ProfileDetailStatus.Incomplete=>"incomplete",
            ProfileDetailStatus.Processing=>"processing",
            ProfileDetailStatus.PendingReview=>"pending_review",
            ProfileDetailStatus.Approved=>"approved",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}