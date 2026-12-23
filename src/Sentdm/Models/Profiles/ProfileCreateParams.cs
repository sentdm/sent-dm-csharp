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
/// <para>Creates a new sender profile within an organization. Profiles represent
/// different brands, departments, or use cases, each with their own messaging configuration
/// and settings. Requires admin role in the organization: a signed-in admin, or
/// an API key issued with the admin role.</para>
///
/// <para>## WhatsApp Business Account</para>
///
/// <para>To connect WhatsApp, provide `whatsapp_business_account` with `waba_id`
/// and `access_token`. You can also supply `phone_number_id` for an existing number.
/// Obtain these from Meta Business Manager by creating a System User with `whatsapp_business_messaging`
/// and `whatsapp_business_management` permissions.</para>
///
/// <para>Omit the object to create a profile without WhatsApp. The organization’s
/// account is never inherited. Only creation with credentials returns a live `waba_id`.
/// Profile reads and updates omit it. Sandbox creation can return a placeholder ID.</para>
///
/// <para>## Brand</para>
///
/// <para>Include the optional `brand` field to create the brand for this profile
/// at the same time. Cannot be used when `inherit_tcr_brand` is `true`.</para>
///
/// <para>## Payment Details</para>
///
/// <para>`billing_model` defaults to `profile`. Explicit `profile` and `profile_and_organization`
/// require `billing_contact` for validation. This legacy route does not save an invoice
/// recipient or register a card. Omit `payment_details` and manage payment methods
/// in the dashboard.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
[Obsolete("deprecated")]
public record class ProfileCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();public IReadOnlyDictionary<string, JsonElement> RawBodyData {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// Deprecated. Accepted and ignored. Contact and template sharing between sender
    /// profiles is gone — a profile sees only what it owns, and the organization
    /// still sees all of its profiles' contacts and templates through read-time widening.
    /// The four columns behind these flags were dropped by M260720120000.
    ///        Bound rather than dropped so the properties survive on the wire and
    /// in a generated client: an SDK that assigns them keeps compiling, which is
    /// the compatibility this exists for. Deliberately not refused either — a 400
    /// would break an integration that is otherwise working, and the capability
    /// they ask for is gone either way. Same rule as SendingPhoneNumberProfileId.
    ///              The read is what makes this survivable: every profile reports
    /// all four as false, so a caller that checks its own write can see it did not
    /// take. Requests carrying one are logged, so we can tell when nobody sends them
    /// any more and the fields can go for real.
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
    /// Required for validation when explicitly selecting profile or profile_and_organization.
    /// This legacy field does not change the invoice recipient.
    /// </summary>
    public BillingContact? BillingContact {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<BillingContact>(
                "billing_contact"
            );
        }
        init { this._rawBodyData.Set("billing_contact", value); }
    }

    /// <summary>
    /// Billing model: profile, organization, or profile_and_organization (default:
    /// profile). Explicitly selecting either profile billing model requires billing_contact.
    /// Omitting the model does not. - "organization": the organization's billing
    /// details are used; no profile-level billing info needed. - "profile": the profile
    /// is billed independently. - "profile_and_organization": the profile is billed
    /// first with the organization as fallback.
    /// </summary>
    public ApiEnum<string, BillingModel>? BillingModel {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, BillingModel>>(
                "billing_model"
            );
        }
        init { this._rawBodyData.Set("billing_model", value); }
    }

    /// <summary>
    /// Brand and KYC information for this profile (optional). When provided, creates
    /// the brand associated with this profile. Cannot be set when inherit_tcr_brand
    /// is true.
    /// </summary>
    public Brand? Brand {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Brand>(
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
    /// Whether this profile inherits TCR brand from organization (default: false)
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
    /// Whether this profile inherits TCR campaign from organization (default: false)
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
    /// Profile name (required)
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
    /// Deprecated. Omit this field. No card is registered or forwarded to a payment processor.
    /// </summary>
    [Obsolete("deprecated")]
    public PaymentDetails? PaymentDetails {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<PaymentDetails>(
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
    /// Profile short name/abbreviation (optional). Must be 3–11 characters, contain
    /// only letters, numbers, and spaces, and include at least one letter. Example:
    /// "SALES", "Mkt 2", "Support1".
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
    /// Direct WhatsApp Business Account credentials for this profile. When omitted,
    /// the profile is created without a WhatsApp account.
    /// </summary>
    public WhatsappBusinessAccount? WhatsappBusinessAccount {
        get {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<WhatsappBusinessAccount>(
                "whatsapp_business_account"
            );
        }
        init { this._rawBodyData.Set("whatsapp_business_account", value); }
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

    public ProfileCreateParams ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProfileCreateParams (ProfileCreateParams profileCreateParams) : base(
        profileCreateParams
    )
    { this._rawBodyData = new(profileCreateParams._rawBodyData); }
    #pragma warning restore CS8618

    public ProfileCreateParams (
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
    ProfileCreateParams (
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
    public static ProfileCreateParams FromRawUnchecked(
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

    public virtual bool Equals(ProfileCreateParams? other)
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
            options.BaseUrl.ToString().TrimEnd('/') + "/v3/profiles"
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
/// Required for validation when explicitly selecting profile or profile_and_organization.
/// This legacy field does not change the invoice recipient.
/// </summary>
[JsonConverter(typeof(BillingContactConverter))]
public record class BillingContact : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public BillingContact (
        BillingContactInfo value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public BillingContact (JsonElement element)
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
                throw new SentInvalidDataException("Data did not match any variant of BillingContact");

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
            _ =>throw new SentInvalidDataException("Data did not match any variant of BillingContact")
        } ;
    }

    public static implicit operator BillingContact (
        BillingContactInfo value
    )=> new(value) ;

    public static implicit operator BillingContact (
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
            throw new SentInvalidDataException("Data did not match any variant of BillingContact");
        }
        this.Switch((info) => info.Validate(), (_) => {});
    }

    public virtual bool Equals(BillingContact? other)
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

sealed class BillingContactConverter : JsonConverter<BillingContact?>
{
    public override BillingContact? Read(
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
        BillingContact? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// Billing model: profile, organization, or profile_and_organization (default: profile).
/// Explicitly selecting either profile billing model requires billing_contact. Omitting
/// the model does not. - "organization": the organization's billing details are
/// used; no profile-level billing info needed. - "profile": the profile is billed
/// independently. - "profile_and_organization": the profile is billed first with
/// the organization as fallback.
/// </summary>
[JsonConverter(typeof(BillingModelConverter))]
public enum BillingModel
{
    Profile, Organization, ProfileAndOrganization
}

sealed class BillingModelConverter : JsonConverter<BillingModel>
{
    public override BillingModel Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "profile"=>BillingModel.Profile,
            "organization"=>BillingModel.Organization,
            "profile_and_organization"=>BillingModel.ProfileAndOrganization,
            _ =>(BillingModel)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer, BillingModel value, JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            BillingModel.Profile=>"profile",
            BillingModel.Organization=>"organization",
            BillingModel.ProfileAndOrganization=>"profile_and_organization",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}

/// <summary>
/// Brand and KYC information for this profile (optional). When provided, creates
/// the brand associated with this profile. Cannot be set when inherit_tcr_brand
/// is true.
/// </summary>
[JsonConverter(typeof(BrandConverter))]
public record class Brand : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public Brand (BrandsBrandData value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Brand (JsonElement element)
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
                throw new SentInvalidDataException("Data did not match any variant of Brand");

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
            _ =>throw new SentInvalidDataException("Data did not match any variant of Brand")
        } ;
    }

    public static implicit operator Brand (BrandsBrandData value)=> new(value) ;

    public static implicit operator Brand (JsonElement value)=> new(value) ;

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
            throw new SentInvalidDataException("Data did not match any variant of Brand");
        }
        this.Switch((brandsBrandData) => brandsBrandData.Validate(), (_) => {});
    }

    public virtual bool Equals(Brand? other)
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

sealed class BrandConverter : JsonConverter<Brand?>
{
    public override Brand? Read(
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
        Utf8JsonWriter writer, Brand? value, JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// Deprecated. Omit this field. No card is registered or forwarded to a payment processor.
/// </summary>
[Obsolete("deprecated")][JsonConverter(typeof(PaymentDetailsConverter))]
public record class PaymentDetails : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public PaymentDetails (
        ProfilePaymentDetails value, JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public PaymentDetails (JsonElement element)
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
                throw new SentInvalidDataException("Data did not match any variant of PaymentDetails");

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
            _ =>throw new SentInvalidDataException("Data did not match any variant of PaymentDetails")
        } ;
    }

    public static implicit operator PaymentDetails (
        ProfilePaymentDetails value
    )=> new(value) ;

    public static implicit operator PaymentDetails (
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
            throw new SentInvalidDataException("Data did not match any variant of PaymentDetails");
        }
        this.Switch((paymentDetails) => paymentDetails.Validate(), (_) => {});
    }

    public virtual bool Equals(PaymentDetails? other)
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

sealed class PaymentDetailsConverter : JsonConverter<PaymentDetails?>
{
    public override PaymentDetails? Read(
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
        PaymentDetails? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// Direct WhatsApp Business Account credentials for this profile. When omitted,
/// the profile is created without a WhatsApp account.
/// </summary>
[JsonConverter(typeof(WhatsappBusinessAccountConverter))]
public record class WhatsappBusinessAccount : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public WhatsappBusinessAccount (
        SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public WhatsappBusinessAccount (JsonElement element)
    {
        this._element = element;
        this.Value = element;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickSentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(out var value)) {
///     // `value` is of type `SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickSentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(
        [NotNullWhen(true)] out SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials? value
    )
    {
        value =this.Value as SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials ;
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
///     (SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials> sentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials,
        Action<JsonElement> jsonElement
    )
    {
        switch (this.Value)
        {
            case SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials value:
                sentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(value);
                break;
            case JsonElement value:
                jsonElement(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of WhatsappBusinessAccount");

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
///     (SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials value) =&gt; {...},
///     (JsonElement value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (
        Func<SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials, T> sentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials,
        Func<JsonElement, T> jsonElement
    )
    {
        return this.Value switch
        {
            SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials value=>sentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials(value),
            JsonElement value=>jsonElement(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of WhatsappBusinessAccount")
        } ;
    }

    public static implicit operator WhatsappBusinessAccount (
        SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials value
    )=> new(value) ;

    public static implicit operator WhatsappBusinessAccount (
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
            throw new SentInvalidDataException("Data did not match any variant of WhatsappBusinessAccount");
        }
        this.Switch((sentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials) => sentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials.Validate(),
        (_) => {});
    }

    public virtual bool Equals(WhatsappBusinessAccount? other)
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
        {
            SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials _=>0,
            JsonElement _=>1,
            _ =>-1
        } ;
    }
}

sealed class WhatsappBusinessAccountConverter : JsonConverter<WhatsappBusinessAccount?>
{
    public override WhatsappBusinessAccount? Read(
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
            var deserialized = JsonSerializer.Deserialize<SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials>(element, options);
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
        WhatsappBusinessAccount? value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value?.Json, options); }
}

/// <summary>
/// Direct WhatsApp Business Account credentials for a profile. An omitted account
/// leaves WhatsApp unconfigured; it is never inherited. Credentials must be obtained
/// from Meta Business Manager by creating a System User with whatsapp_business_messaging
/// and whatsapp_business_management scopes.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials, SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentialsFromRaw>))]
public sealed record class SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials : JsonModel
{
    /// <summary>
    /// System User access token with whatsapp_business_messaging and whatsapp_business_management
    /// permissions. This value is stored securely and never returned in API responses.
    /// </summary>
    public required string AccessToken {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "access_token"
            );
        }
        init { this._rawData.Set("access_token", value); }
    }

    /// <summary>
    /// WhatsApp Business Account ID from Meta Business Manager
    /// </summary>
    public required string WabaID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "waba_id"
            );
        }
        init { this._rawData.Set("waba_id", value); }
    }

    /// <summary>
    /// Phone Number ID of an existing number already registered under this WABA
    /// in Meta Business Manager. Optional — when omitted, a number will be provisioned
    /// from our pool and registered in the WABA during the onboarding flow. When
    /// provided, the number must already exist in the WABA.
    /// </summary>
    public string? PhoneNumberID {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "phone_number_id"
            );
        }
        init { this._rawData.Set("phone_number_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AccessToken;
        _ = this.WabaID;
        _ = this.PhoneNumberID;
    }

    public SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials (

    )
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials (
        SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials sentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
    ) : base(
        sentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials
    )
    {  }
    #pragma warning restore CS8618

    public SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials (
        FrozenDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentialsFromRaw.FromRawUnchecked"/>
    public static SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentialsFromRaw : IFromRawJson<SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials>
{
    /// <inheritdoc/>
    public SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>SentDmServicesEndpointsCustomerApIv3ProfilesRequestsWhatsappBusinessAccountCredentials.FromRawUnchecked(rawData);
}