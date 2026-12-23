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

namespace Sentdm.Models.Profiles;

/// <summary>
/// **Deprecated.** This endpoint is replaced by `/v3/sender-profiles` and will be
/// removed in a future release. It still behaves exactly as before, so nothing needs
/// to change today — but new integrations should use `/v3/sender-profiles`, which
/// models a profile's markets, compliance, brand, campaigns and billing explicitly.
///
/// <para>Updates a profile's configuration and settings. Requires admin role in
/// the organization: a signed-in admin, or an API key issued with the admin role.
/// Supply at least one supported change. An SMS number can be changed on its own.
/// Number transfers involve separate operations. If release or association fails,
/// other profile edits may already be saved and the old number may have been released.
/// Check assignments before retrying. Replace an existing US SMS sender with a US
/// number. Blank SMS input is ignored. Set `short_name` to `""` to clear it. Omission,
/// null and whitespace-only input leave it unchanged.</para>
///
/// <para>## Brand Management</para>
///
/// <para>Include the optional `brand` field to create or update the brand associated
/// with this profile. The brand holds KYC and TCR compliance data (legal business
/// info, contact details, messaging vertical). Once a brand has been submitted to
/// TCR it cannot be modified. Setting `inherit_tcr_brand: true` and providing `brand`
/// in the same request is not allowed.</para>
///
/// <para>## Payment Details</para>
///
/// <para>Only `billing_model` changes billing. Switching to `profile` or `profile_and_organization`
/// requires `billing_contact`. It is validated for compatibility but does not change
/// the invoice recipient. A request with only `billing_contact` returns `400`. Do
/// not send `payment_details`: this route does not register a card. Manage payment
/// methods in the dashboard.</para>
///
/// <para>## Deprecated fields</para>
///
/// <para>`sending_phone_number_profile_id` and `sending_whatsapp_number_profile_id`
/// are **accepted and ignored**. Sender borrowing is gone: a profile cannot send
/// from another profile's number, because two profiles behind one sender makes an
/// inbound reply and a delivery receipt ambiguous about whose they are.</para>
///
/// <para>Neither field counts as a change. Sending only retired fields returns `400`.
/// Both read back as `null`.</para>
///
/// <para>Give the profile a sender of its own instead — `POST /v3/channels/sms`
/// or `POST /v3/channels/whatsapp`, sent with the `x-profile-id` header naming it.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
[Obsolete("deprecated")]
public record class ProfileUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();public IReadOnlyDictionary<string, JsonElement> RawBodyData {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? ProfileID { get; init; }

    /// <summary>
    /// Deprecated. Accepted and ignored. Contact and template sharing between sender
    /// profiles is gone — a profile sees only what it owns, and the organization
    /// still sees all of its profiles' contacts and templates through read-time widening.
    /// The four columns behind these flags were dropped by M260720120000.
    ///        Retired the same way as SendingPhoneNumberProfileId, and for the same
    /// reason: the properties stay bound so an SDK that assigns them keeps compiling,
    /// and a 400 would break a working integration over a capability that is gone
    /// regardless. Every profile reports all four as false, so a caller that checks
    /// its own write can see it did not take.
    /// </summary>
    [Obsolete("deprecated")]
    public bool? AllowContactSharing {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "allow_contact_sharing"
            );
        }
        init { this._rawBodyData.Set("allow_contact_sharing", value); }
    }

    /// <summary>
    /// Whether number changes are allowed during onboarding (optional)
    /// </summary>
    public bool? AllowNumberChangeDuringOnboarding {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "allow_number_change_during_onboarding"
            );
        }
        init {
            this._rawBodyData.Set("allow_number_change_during_onboarding", value);
        }
    }

    [Obsolete("deprecated")]
    public bool? AllowTemplateSharing {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "allow_template_sharing"
            );
        }
        init { this._rawBodyData.Set("allow_template_sharing", value); }
    }

    /// <summary>
    /// Required when switching to profile or profile_and_organization. Validated
    /// but never saved. A request with only this field returns 400, including in sandbox.
    /// </summary>
    public ProfileUpdateParamsBillingContact? BillingContact {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ProfileUpdateParamsBillingContact>(
                "billing_contact"
            );
        }
        init { this._rawBodyData.Set("billing_contact", value); }
    }

    /// <summary>
    /// Billing model: profile, organization, or profile_and_organization (optional).
    /// Switching to either profile billing model requires billing_contact. - "organization":
    /// the organization's billing details are used; no profile-level billing info
    /// needed. - "profile": the profile is billed independently. - "profile_and_organization":
    /// the profile is billed first with the organization as fallback.
    /// </summary>
    public ApiEnum<string, ProfileUpdateParamsBillingModel>? BillingModel {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, ProfileUpdateParamsBillingModel>>(
                "billing_model"
            );
        }
        init { this._rawBodyData.Set("billing_model", value); }
    }

    /// <summary>
    /// Brand and KYC information for this profile (optional). When provided, creates
    /// or updates the brand associated with this profile. Cannot be set when inherit_tcr_brand
    /// is true. Once a brand has been submitted to TCR it cannot be modified.
    /// </summary>
    public ProfileUpdateParamsBrand? Brand {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ProfileUpdateParamsBrand>(
                "brand"
            );
        }
        init { this._rawBodyData.Set("brand", value); }
    }

    /// <summary>
    /// Profile description (optional)
    /// </summary>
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
    /// Profile icon URL (optional)
    /// </summary>
    public string? Icon {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "icon"
            );
        }
        init { this._rawBodyData.Set("icon", value); }
    }

    [Obsolete("deprecated")]
    public bool? InheritContacts {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "inherit_contacts"
            );
        }
        init { this._rawBodyData.Set("inherit_contacts", value); }
    }

    /// <summary>
    /// Whether this profile inherits TCR brand from organization (optional)
    /// </summary>
    public bool? InheritTcrBrand {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "inherit_tcr_brand"
            );
        }
        init { this._rawBodyData.Set("inherit_tcr_brand", value); }
    }

    /// <summary>
    /// Whether this profile inherits TCR campaign from organization (optional)
    /// </summary>
    public bool? InheritTcrCampaign {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "inherit_tcr_campaign"
            );
        }
        init { this._rawBodyData.Set("inherit_tcr_campaign", value); }
    }

    [Obsolete("deprecated")]
    public bool? InheritTemplates {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>(
                "inherit_templates"
            );
        }
        init { this._rawBodyData.Set("inherit_templates", value); }
    }

    /// <summary>
    /// Profile name (optional)
    /// </summary>
    public string? Name {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "name"
            );
        }
        init { this._rawBodyData.Set("name", value); }
    }

    /// <summary>
    /// Deprecated. Omit this field. No card is registered or forwarded to a payment processor.
    /// </summary>
    [Obsolete("deprecated")]
    public ProfileUpdateParamsPaymentDetails? PaymentDetails {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ProfileUpdateParamsPaymentDetails>(
                "payment_details"
            );
        }
        init { this._rawBodyData.Set("payment_details", value); }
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
    /// Direct phone number for SMS sending (optional). Replace a US sender with
    /// another US number. Blank input leaves the current number in place and does
    /// not count as a change.
    /// </summary>
    public string? SendingPhoneNumber {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "sending_phone_number"
            );
        }
        init { this._rawBodyData.Set("sending_phone_number", value); }
    }

    /// <summary>
    /// Deprecated. Accepted and ignored. Sender borrowing is gone: a profile cannot
    /// send from another profile's SMS number. This field reads back as null. A
    /// request with only retired fields returns 400.              Give the profile
    /// a sender of its own instead: POST /v3/channels/sms with the x-profile-id header
    /// naming it.
    /// </summary>
    [Obsolete("deprecated")]
    public string? SendingPhoneNumberProfileID {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "sending_phone_number_profile_id"
            );
        }
        init {
            this._rawBodyData.Set("sending_phone_number_profile_id", value);
        }
    }

    [Obsolete("deprecated")]
    public string? SendingWhatsappNumberProfileID {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "sending_whatsapp_number_profile_id"
            );
        }
        init {
            this._rawBodyData.Set("sending_whatsapp_number_profile_id", value);
        }
    }

    /// <summary>
    /// Set to an empty string to clear. Omit or send null to leave unchanged. A new
    /// name must be 3–11 ASCII letters, digits and spaces, including at least one
    /// letter. Whitespace alone is ignored.
    /// </summary>
    public string? ShortName {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "short_name"
            );
        }
        init { this._rawBodyData.Set("short_name", value); }
    }

    /// <summary>
    /// Direct phone number for WhatsApp sending (optional)
    /// </summary>
    public string? WhatsappPhoneNumber {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>(
                "whatsapp_phone_number"
            );
        }
        init { this._rawBodyData.Set("whatsapp_phone_number", value); }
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

    public string? XProfileID {
        get {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>(
                "x-profile-id"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawHeaderData.Set("x-profile-id", value);
        }
    }

    public ProfileUpdateParams ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProfileUpdateParams (ProfileUpdateParams profileUpdateParams) : base(
        profileUpdateParams
    )
    {
        this.ProfileID = profileUpdateParams.ProfileID;

        this._rawBodyData = new(profileUpdateParams._rawBodyData);
    }
    #pragma warning restore CS8618

    public ProfileUpdateParams (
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
    ProfileUpdateParams (
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string profileID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.ProfileID = profileID;
    }
    #pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ProfileUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string profileID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            profileID
        ) ;
    }

    public override string ToString()
    =>JsonSerializer.Serialize(FriendlyJsonPrinter.PrintValue(new Dictionary<string, JsonElement>(

    )
    {
        ["ProfileID"] = JsonSerializer.SerializeToElement(this.ProfileID),
        ["HeaderData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())),
        ["QueryData"] = FriendlyJsonPrinter.PrintValue(JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())),
        ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
    }), ModelBase.ToStringSerializerOptions);

    public virtual bool Equals(ProfileUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.ProfileID?.Equals(other.ProfileID) ?? other.ProfileID == null)&&this._rawHeaderData.Equals(other._rawHeaderData)&&this._rawQueryData.Equals(other._rawQueryData)&&this._rawBodyData.Equals(
            other._rawBodyData
        ) ;
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/') + string.Format("/v3/profiles/{0}",
            this.ProfileID)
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
/// Required when switching to profile or profile_and_organization. Validated but
/// never saved. A request with only this field returns 400, including in sandbox.
/// </summary>
[JsonConverter(typeof(ProfileUpdateParamsBillingContactConverter))]
public record class ProfileUpdateParamsBillingContact : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ProfileUpdateParamsBillingContact (
        BillingContactInfo value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ProfileUpdateParamsBillingContact (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="BillingContactInfo"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickInfo(out var value)) {
///     // `value` is of type `BillingContactInfo`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickInfo([NotNullWhen(true)] out BillingContactInfo? value)
    {
        value =this.Value as BillingContactInfo ;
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
///     (BillingContactInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<BillingContactInfo> info, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case BillingContactInfo value:
                info(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsBillingContact");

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
///     (BillingContactInfo value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<BillingContactInfo, T> info, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            BillingContactInfo value=>info(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsBillingContact")
        } ;
    }

    public static implicit operator ProfileUpdateParamsBillingContact (
        BillingContactInfo value
    )=> new(value) ;

    public static implicit operator ProfileUpdateParamsBillingContact (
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
            throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsBillingContact");
        }
        this.Switch((info) => info.Validate(), (_) => {});
    }

    public virtual bool Equals(ProfileUpdateParamsBillingContact? other)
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
        { BillingContactInfo _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class ProfileUpdateParamsBillingContactConverter : JsonConverter<ProfileUpdateParamsBillingContact?>
{
    public override ProfileUpdateParamsBillingContact? Read(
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
            var deserialized = JsonSerializer.Deserialize<BillingContactInfo>(element, options);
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
        ProfileUpdateParamsBillingContact? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// Billing model: profile, organization, or profile_and_organization (optional).
/// Switching to either profile billing model requires billing_contact. - "organization":
/// the organization's billing details are used; no profile-level billing info needed.
/// - "profile": the profile is billed independently. - "profile_and_organization":
/// the profile is billed first with the organization as fallback.
/// </summary>
[JsonConverter(typeof(ProfileUpdateParamsBillingModelConverter))]
public enum ProfileUpdateParamsBillingModel
{
    Profile, Organization, ProfileAndOrganization
}

sealed class ProfileUpdateParamsBillingModelConverter : JsonConverter<ProfileUpdateParamsBillingModel>
{
    public override ProfileUpdateParamsBillingModel Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "profile"=>ProfileUpdateParamsBillingModel.Profile,
            "organization"=>ProfileUpdateParamsBillingModel.Organization,
            "profile_and_organization"=>ProfileUpdateParamsBillingModel.ProfileAndOrganization,
            _ =>(ProfileUpdateParamsBillingModel)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ProfileUpdateParamsBillingModel value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            ProfileUpdateParamsBillingModel.Profile=>"profile",
            ProfileUpdateParamsBillingModel.Organization=>"organization",
            ProfileUpdateParamsBillingModel.ProfileAndOrganization=>"profile_and_organization",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}

/// <summary>
/// Brand and KYC information for this profile (optional). When provided, creates
/// or updates the brand associated with this profile. Cannot be set when inherit_tcr_brand
/// is true. Once a brand has been submitted to TCR it cannot be modified.
/// </summary>
[JsonConverter(typeof(ProfileUpdateParamsBrandConverter))]
public record class ProfileUpdateParamsBrand : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ProfileUpdateParamsBrand (
        BrandsBrandData value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ProfileUpdateParamsBrand (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="BrandsBrandData"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickBrandsBrandData(out var value)) {
///     // `value` is of type `BrandsBrandData`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickBrandsBrandData(
        [NotNullWhen(true)] out BrandsBrandData? value
    )
    {
        value =this.Value as BrandsBrandData ;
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
///     (BrandsBrandData value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<BrandsBrandData> brandsBrandData, Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case BrandsBrandData value:
                brandsBrandData(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsBrand");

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
///     (BrandsBrandData value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<BrandsBrandData, T> brandsBrandData, Func<JsonElement, T> jsonElement)
    {
        return this.Value switch
        {
            BrandsBrandData value=>brandsBrandData(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsBrand")
        } ;
    }

    public static implicit operator ProfileUpdateParamsBrand (
        BrandsBrandData value
    )=> new(value) ;

    public static implicit operator ProfileUpdateParamsBrand (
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
            throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsBrand");
        }
        this.Switch((brandsBrandData) => brandsBrandData.Validate(), (_) => {});
    }

    public virtual bool Equals(ProfileUpdateParamsBrand? other)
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
        { BrandsBrandData _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class ProfileUpdateParamsBrandConverter : JsonConverter<ProfileUpdateParamsBrand?>
{
    public override ProfileUpdateParamsBrand? Read(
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
            var deserialized = JsonSerializer.Deserialize<BrandsBrandData>(element, options);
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
        ProfileUpdateParamsBrand? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// Deprecated. Omit this field. No card is registered or forwarded to a payment processor.
/// </summary>
[Obsolete("deprecated")][JsonConverter(typeof(ProfileUpdateParamsPaymentDetailsConverter))]
public record class ProfileUpdateParamsPaymentDetails : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public ProfileUpdateParamsPaymentDetails (
        ProfilePaymentDetails value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ProfileUpdateParamsPaymentDetails (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="ProfilePaymentDetails"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickPaymentDetails(out var value)) {
///     // `value` is of type `ProfilePaymentDetails`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickPaymentDetails(
        [NotNullWhen(true)] out ProfilePaymentDetails? value
    )
    {
        value =this.Value as ProfilePaymentDetails ;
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
///     (ProfilePaymentDetails value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<ProfilePaymentDetails> paymentDetails,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case ProfilePaymentDetails value:
                paymentDetails(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsPaymentDetails");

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
///     (ProfilePaymentDetails value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<ProfilePaymentDetails, T> paymentDetails,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            ProfilePaymentDetails value=>paymentDetails(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsPaymentDetails")
        } ;
    }

    public static implicit operator ProfileUpdateParamsPaymentDetails (
        ProfilePaymentDetails value
    )=> new(value) ;

    public static implicit operator ProfileUpdateParamsPaymentDetails (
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
            throw new SentInvalidDataException("Data did not match any variant of ProfileUpdateParamsPaymentDetails");
        }
        this.Switch((paymentDetails) => paymentDetails.Validate(), (_) => {});
    }

    public virtual bool Equals(ProfileUpdateParamsPaymentDetails? other)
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
        { ProfilePaymentDetails _=>0, JsonElement _=>1, _ =>-1 } ;
    }
}

sealed class ProfileUpdateParamsPaymentDetailsConverter : JsonConverter<ProfileUpdateParamsPaymentDetails?>
{
    public override ProfileUpdateParamsPaymentDetails? Read(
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
            var deserialized = JsonSerializer.Deserialize<ProfilePaymentDetails>(element, options);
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
        ProfileUpdateParamsPaymentDetails? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}