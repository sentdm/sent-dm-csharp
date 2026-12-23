using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Rcs;

namespace Sentdm.Models.SenderProfiles;

/// <summary>
/// Asks for an RCS agent of the profile's own, optionally with the full order form
/// inline.              Two modes, distinguished by whether any field is populated:
/// "rcs": {} — intent only. Records that the profile wants its own agent; the order
/// form is submitted separately through POST /v3/channels/rcs once the fields are
/// ready. "rcs": { ...fields... } — full form. All required fields must be present;
/// the agent is created alongside the profile in one call. Omitting opt_in_screenshot_url
/// is allowed.
/// </summary>
[JsonConverter(typeof(SenderProfileRcsConverter))]
public record class SenderProfileRcs : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json {
        get {
            return this._element ??= JsonSerializer.SerializeToElement(this.Value, ModelBase.SerializerOptions);
        }
    }

    public string? BannerUrl {
        get {
            return Match<string?>(unionMember0: ( x )=>x.BannerUrl,
            unionMember1: ( x )=>x.BannerUrl);
        }
    }

    public string? BrandColor {
        get {
            return Match<string?>(unionMember0: ( x )=>x.BrandColor,
            unionMember1: ( x )=>x.BrandColor);
        }
    }

    public string? BrandEmail {
        get {
            return Match<string?>(unionMember0: ( x )=>x.BrandEmail,
            unionMember1: ( x )=>x.BrandEmail);
        }
    }

    public string? BrandName {
        get {
            return Match<string?>(unionMember0: ( x )=>x.BrandName,
            unionMember1: ( x )=>x.BrandName);
        }
    }

    public string? BrandPhoneNumber {
        get {
            return Match<string?>(unionMember0: ( x )=>x.BrandPhoneNumber,
            unionMember1: ( x )=>x.BrandPhoneNumber);
        }
    }

    public string? BriefCompanyDescription {
        get {
            return Match<string?>(unionMember0: ( x )=>x.BriefCompanyDescription,
            unionMember1: ( x )=>x.BriefCompanyDescription);
        }
    }

    public string? CompanyEin {
        get {
            return Match<string?>(unionMember0: ( x )=>x.CompanyEin,
            unionMember1: ( x )=>x.CompanyEin);
        }
    }

    public string? ContactNameAndTitle {
        get {
            return Match<string?>(unionMember0: ( x )=>x.ContactNameAndTitle,
            unionMember1: ( x )=>x.ContactNameAndTitle);
        }
    }

    public string? CustomerSupportEmail {
        get {
            return Match<string?>(unionMember0: ( x )=>x.CustomerSupportEmail,
            unionMember1: ( x )=>x.CustomerSupportEmail);
        }
    }

    public string? CustomerSupportPhoneNumber {
        get {
            return Match<string?>(unionMember0: ( x )=>x.CustomerSupportPhoneNumber,
            unionMember1: ( x )=>x.CustomerSupportPhoneNumber);
        }
    }

    public string? Description {
        get {
            return Match<string?>(unionMember0: ( x )=>x.Description,
            unionMember1: ( x )=>x.Description);
        }
    }

    public string? DisplayName {
        get {
            return Match<string?>(unionMember0: ( x )=>x.DisplayName,
            unionMember1: ( x )=>x.DisplayName);
        }
    }

    public string? EntityType {
        get {
            return Match<string?>(unionMember0: ( x )=>x.EntityType,
            unionMember1: ( x )=>x.EntityType);
        }
    }

    public string? HelpMessage {
        get {
            return Match<string?>(unionMember0: ( x )=>x.HelpMessage,
            unionMember1: ( x )=>x.HelpMessage);
        }
    }

    public string? LogoUrl {
        get {
            return Match<string?>(unionMember0: ( x )=>x.LogoUrl,
            unionMember1: ( x )=>x.LogoUrl);
        }
    }

    public RcsAddress? OfficialAddress {
        get {
            return Match<RcsAddress?>(unionMember0: ( x )=>x.OfficialAddress,
            unionMember1: ( x )=>x.OfficialAddress);
        }
    }

    public string? OptInProcessDescription {
        get {
            return Match<string?>(unionMember0: ( x )=>x.OptInProcessDescription,
            unionMember1: ( x )=>x.OptInProcessDescription);
        }
    }

    public string? OptInScreenshotUrl {
        get {
            return Match<string?>(unionMember0: ( x )=>x.OptInScreenshotUrl,
            unionMember1: ( x )=>x.OptInScreenshotUrl);
        }
    }

    public string? PrivacyPolicyUrl {
        get {
            return Match<string?>(unionMember0: ( x )=>x.PrivacyPolicyUrl,
            unionMember1: ( x )=>x.PrivacyPolicyUrl);
        }
    }

    public string? StartMessage {
        get {
            return Match<string?>(unionMember0: ( x )=>x.StartMessage,
            unionMember1: ( x )=>x.StartMessage);
        }
    }

    public string? StopMessage {
        get {
            return Match<string?>(unionMember0: ( x )=>x.StopMessage,
            unionMember1: ( x )=>x.StopMessage);
        }
    }

    public string? TermsAndConditionsUrl {
        get {
            return Match<string?>(unionMember0: ( x )=>x.TermsAndConditionsUrl,
            unionMember1: ( x )=>x.TermsAndConditionsUrl);
        }
    }

    public string? WebsiteUrl {
        get {
            return Match<string?>(unionMember0: ( x )=>x.WebsiteUrl,
            unionMember1: ( x )=>x.WebsiteUrl);
        }
    }

    public SenderProfileRcs (UnionMember0 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public SenderProfileRcs (UnionMember1 value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public SenderProfileRcs (JsonElement element)
    { this._element = element; }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UnionMember0"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUnionMember0(out var value)) {
///     // `value` is of type `UnionMember0`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUnionMember0([NotNullWhen(true)] out UnionMember0? value)
    {
        value =this.Value as UnionMember0 ;
        return value != null ;
    }

    /// <summary>
/// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
/// type <see cref="UnionMember1"/>.
/// 
/// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
/// 
/// <example>
/// <code>
/// if (instance.TryPickUnionMember1(out var value)) {
///     // `value` is of type `UnionMember1`
///     Console.WriteLine(value);
/// }
/// </code>
/// </example>
/// </summary>
    public bool TryPickUnionMember1([NotNullWhen(true)] out UnionMember1? value)
    {
        value =this.Value as UnionMember1 ;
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
///     (UnionMember0 value) =&gt; {...},
///     (UnionMember1 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public void Switch(
        Action<UnionMember0> unionMember0, Action<UnionMember1> unionMember1
    )
    {
        switch (this.Value)
        {
            case UnionMember0 value:
                unionMember0(value);
                break;
            case UnionMember1 value:
                unionMember1(value);
                break;
            default:
                throw new SentInvalidDataException("Data did not match any variant of SenderProfileRcs");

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
///     (UnionMember0 value) =&gt; {...},
///     (UnionMember1 value) =&gt; {...}
/// );
/// </code>
/// </example>
/// </summary>
    public T Match<T>
    (Func<UnionMember0, T> unionMember0, Func<UnionMember1, T> unionMember1)
    {
        return this.Value switch
        {
            UnionMember0 value=>unionMember0(value),
            UnionMember1 value=>unionMember1(value),
            _ =>throw new SentInvalidDataException("Data did not match any variant of SenderProfileRcs")
        } ;
    }

    public static implicit operator SenderProfileRcs (
        UnionMember0 value
    )=> new(value) ;

    public static implicit operator SenderProfileRcs (
        UnionMember1 value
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
            throw new SentInvalidDataException("Data did not match any variant of SenderProfileRcs");
        }
        this.Switch((unionMember0) => unionMember0.Validate(),
        (unionMember1) => unionMember1.Validate());
    }

    public virtual bool Equals(SenderProfileRcs? other)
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
        { UnionMember0 _=>0, UnionMember1 _=>1, _ =>-1 } ;
    }
}

sealed class SenderProfileRcsConverter : JsonConverter<SenderProfileRcs>
{
    public override SenderProfileRcs? Read(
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
            var deserialized = JsonSerializer.Deserialize<UnionMember1>(element, options);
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
            var deserialized = JsonSerializer.Deserialize<UnionMember0>(element, options);
            if (deserialized != null) {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (Exception e)when( e is JsonException || e is SentInvalidDataException )
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        SenderProfileRcs value,
        JsonSerializerOptions options
    )
    { JsonSerializer.Serialize(writer, value.Json, options); }
}

[JsonConverter(typeof(JsonModelConverter<UnionMember0, UnionMember0FromRaw>))]
public sealed record class UnionMember0 : JsonModel
{
    public ApiEnum<string, global::Sentdm.Models.SenderProfiles.AgentUseCase>? AgentUseCase {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, global::Sentdm.Models.SenderProfiles.AgentUseCase>>(
                "agent_use_case"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("agent_use_case", value);
        }
    }

    public string? BannerUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "banner_url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("banner_url", value);
        }
    }

    public ApiEnum<string, BillingCategory>? BillingCategory {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, BillingCategory>>(
                "billing_category"
            );
        }
        init { this._rawData.Set("billing_category", value); }
    }

    public string? BrandColor {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brand_color"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("brand_color", value);
        }
    }

    public string? BrandEmail {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brand_email"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("brand_email", value);
        }
    }

    public string? BrandName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brand_name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("brand_name", value);
        }
    }

    public string? BrandPhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brand_phone_number"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("brand_phone_number", value);
        }
    }

    public string? BriefCompanyDescription {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "brief_company_description"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("brief_company_description", value);
        }
    }

    public string? CompanyEin {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "company_ein"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("company_ein", value);
        }
    }

    public string? ContactNameAndTitle {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "contact_name_and_title"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("contact_name_and_title", value);
        }
    }

    public string? CustomerSupportEmail {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "customer_support_email"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("customer_support_email", value);
        }
    }

    public string? CustomerSupportPhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "customer_support_phone_number"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("customer_support_phone_number", value);
        }
    }

    public string? Description {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "description"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("description", value);
        }
    }

    public string? DisplayName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "display_name"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("display_name", value);
        }
    }

    public string? EntityType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "entity_type"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("entity_type", value);
        }
    }

    public string? HelpMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "help_message"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("help_message", value);
        }
    }

    public ApiEnum<string, HostingRegion>? HostingRegion {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, HostingRegion>>(
                "hosting_region"
            );
        }
        init { this._rawData.Set("hosting_region", value); }
    }

    public string? LogoUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "logo_url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("logo_url", value);
        }
    }

    /// <summary>
    /// The registered address of the company behind the agent.
    /// </summary>
    public RcsAddress? OfficialAddress {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<RcsAddress>(
                "official_address"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("official_address", value);
        }
    }

    public string? OptInProcessDescription {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "opt_in_process_description"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("opt_in_process_description", value);
        }
    }

    /// <summary>
    /// Optional — uploaded separately and its URL may not be known at submission time.
    /// </summary>
    public string? OptInScreenshotUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "opt_in_screenshot_url"
            );
        }
        init { this._rawData.Set("opt_in_screenshot_url", value); }
    }

    public string? PrivacyPolicyUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "privacy_policy_url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("privacy_policy_url", value);
        }
    }

    public IReadOnlyList<string>? SampleMessages {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>(
                "sample_messages"
            );
        }
        init {
            if (value == null) {
                return;
            }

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
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("start_message", value);
        }
    }

    public string? StopMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "stop_message"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("stop_message", value);
        }
    }

    public string? TermsAndConditionsUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "terms_and_conditions_url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("terms_and_conditions_url", value);
        }
    }

    public string? WebsiteUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "website_url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("website_url", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.AgentUseCase?.Validate();
        _ = this.BannerUrl;
        this.BillingCategory?.Validate();
        _ = this.BrandColor;
        _ = this.BrandEmail;
        _ = this.BrandName;
        _ = this.BrandPhoneNumber;
        _ = this.BriefCompanyDescription;
        _ = this.CompanyEin;
        _ = this.ContactNameAndTitle;
        _ = this.CustomerSupportEmail;
        _ = this.CustomerSupportPhoneNumber;
        _ = this.Description;
        _ = this.DisplayName;
        _ = this.EntityType;
        _ = this.HelpMessage;
        this.HostingRegion?.Validate();
        _ = this.LogoUrl;
        this.OfficialAddress?.Validate();
        _ = this.OptInProcessDescription;
        _ = this.OptInScreenshotUrl;
        _ = this.PrivacyPolicyUrl;
        _ = this.SampleMessages;
        _ = this.StartMessage;
        _ = this.StopMessage;
        _ = this.TermsAndConditionsUrl;
        _ = this.WebsiteUrl;
    }

    public UnionMember0 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnionMember0 (UnionMember0 unionMember0) : base(unionMember0)
    {  }
    #pragma warning restore CS8618

    public UnionMember0 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UnionMember0 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UnionMember0FromRaw.FromRawUnchecked"/>
    public static UnionMember0 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class UnionMember0FromRaw : IFromRawJson<UnionMember0>
{
    /// <inheritdoc/>
    public UnionMember0 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UnionMember0.FromRawUnchecked(rawData);
}[JsonConverter(typeof(global::Sentdm.Models.SenderProfiles.AgentUseCaseConverter))]
public enum AgentUseCase
{
    Verification, Notifications, Marketing, MultiUse
}sealed class AgentUseCaseConverter : JsonConverter<global::Sentdm.Models.SenderProfiles.AgentUseCase>
{
    public override global::Sentdm.Models.SenderProfiles.AgentUseCase Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "VERIFICATION"=>global::Sentdm.Models.SenderProfiles.AgentUseCase.Verification,
            "NOTIFICATIONS"=>global::Sentdm.Models.SenderProfiles.AgentUseCase.Notifications,
            "MARKETING"=>global::Sentdm.Models.SenderProfiles.AgentUseCase.Marketing,
            "MULTI_USE"=>global::Sentdm.Models.SenderProfiles.AgentUseCase.MultiUse,
            _ =>(global::Sentdm.Models.SenderProfiles.AgentUseCase)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::Sentdm.Models.SenderProfiles.AgentUseCase value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            global::Sentdm.Models.SenderProfiles.AgentUseCase.Verification=>"VERIFICATION",
            global::Sentdm.Models.SenderProfiles.AgentUseCase.Notifications=>"NOTIFICATIONS",
            global::Sentdm.Models.SenderProfiles.AgentUseCase.Marketing=>"MARKETING",
            global::Sentdm.Models.SenderProfiles.AgentUseCase.MultiUse=>"MULTI_USE",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(BillingCategoryConverter))]
public enum BillingCategory
{
    Conversational, SingleMessage, BasicMessage
}sealed class BillingCategoryConverter : JsonConverter<BillingCategory>
{
    public override BillingCategory Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CONVERSATIONAL"=>BillingCategory.Conversational,
            "SINGLE_MESSAGE"=>BillingCategory.SingleMessage,
            "BASIC_MESSAGE"=>BillingCategory.BasicMessage,
            _ =>(BillingCategory)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BillingCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            BillingCategory.Conversational=>"CONVERSATIONAL",
            BillingCategory.SingleMessage=>"SINGLE_MESSAGE",
            BillingCategory.BasicMessage=>"BASIC_MESSAGE",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(HostingRegionConverter))]
public enum HostingRegion
{
    Us, Eu
}sealed class HostingRegionConverter : JsonConverter<HostingRegion>
{
    public override HostingRegion Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "us"=>HostingRegion.Us,
            "eu"=>HostingRegion.Eu,
            _ =>(HostingRegion)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        HostingRegion value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            HostingRegion.Us=>"us",
            HostingRegion.Eu=>"eu",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(JsonModelConverter<UnionMember1, UnionMember1FromRaw>))]
public sealed record class UnionMember1 : JsonModel
{
    public required ApiEnum<string, UnionMember1AgentUseCase> AgentUseCase {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UnionMember1AgentUseCase>>(
                "agent_use_case"
            );
        }
        init { this._rawData.Set("agent_use_case", value); }
    }

    public required string BannerUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "banner_url"
            );
        }
        init { this._rawData.Set("banner_url", value); }
    }

    public required string BrandColor {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "brand_color"
            );
        }
        init { this._rawData.Set("brand_color", value); }
    }

    public required string BrandEmail {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "brand_email"
            );
        }
        init { this._rawData.Set("brand_email", value); }
    }

    public required string BrandName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "brand_name"
            );
        }
        init { this._rawData.Set("brand_name", value); }
    }

    public required string BrandPhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "brand_phone_number"
            );
        }
        init { this._rawData.Set("brand_phone_number", value); }
    }

    public required string BriefCompanyDescription {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "brief_company_description"
            );
        }
        init { this._rawData.Set("brief_company_description", value); }
    }

    public required string CompanyEin {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "company_ein"
            );
        }
        init { this._rawData.Set("company_ein", value); }
    }

    public required string ContactNameAndTitle {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "contact_name_and_title"
            );
        }
        init { this._rawData.Set("contact_name_and_title", value); }
    }

    public required string CustomerSupportEmail {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "customer_support_email"
            );
        }
        init { this._rawData.Set("customer_support_email", value); }
    }

    public required string CustomerSupportPhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "customer_support_phone_number"
            );
        }
        init { this._rawData.Set("customer_support_phone_number", value); }
    }

    public required string Description {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "description"
            );
        }
        init { this._rawData.Set("description", value); }
    }

    public required string DisplayName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "display_name"
            );
        }
        init { this._rawData.Set("display_name", value); }
    }

    public required string EntityType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "entity_type"
            );
        }
        init { this._rawData.Set("entity_type", value); }
    }

    public required string HelpMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "help_message"
            );
        }
        init { this._rawData.Set("help_message", value); }
    }

    public required string LogoUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "logo_url"
            );
        }
        init { this._rawData.Set("logo_url", value); }
    }

    /// <summary>
    /// The registered address of the company behind the agent.
    /// </summary>
    public required RcsAddress OfficialAddress {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<RcsAddress>(
                "official_address"
            );
        }
        init { this._rawData.Set("official_address", value); }
    }

    public required string OptInProcessDescription {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "opt_in_process_description"
            );
        }
        init { this._rawData.Set("opt_in_process_description", value); }
    }

    public required string PrivacyPolicyUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "privacy_policy_url"
            );
        }
        init { this._rawData.Set("privacy_policy_url", value); }
    }

    public required IReadOnlyList<string> SampleMessages {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>(
                "sample_messages"
            );
        }
        init {
            this._rawData.Set<ImmutableArray<string>>(
                "sample_messages",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required string StartMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "start_message"
            );
        }
        init { this._rawData.Set("start_message", value); }
    }

    public required string StopMessage {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "stop_message"
            );
        }
        init { this._rawData.Set("stop_message", value); }
    }

    public required string TermsAndConditionsUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "terms_and_conditions_url"
            );
        }
        init { this._rawData.Set("terms_and_conditions_url", value); }
    }

    public required string WebsiteUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "website_url"
            );
        }
        init { this._rawData.Set("website_url", value); }
    }

    public ApiEnum<string, UnionMember1BillingCategory>? BillingCategory {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, UnionMember1BillingCategory>>(
                "billing_category"
            );
        }
        init { this._rawData.Set("billing_category", value); }
    }

    public ApiEnum<string, UnionMember1HostingRegion>? HostingRegion {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, UnionMember1HostingRegion>>(
                "hosting_region"
            );
        }
        init { this._rawData.Set("hosting_region", value); }
    }

    /// <summary>
    /// Optional — uploaded separately and its URL may not be known at submission time.
    /// </summary>
    public string? OptInScreenshotUrl {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "opt_in_screenshot_url"
            );
        }
        init { this._rawData.Set("opt_in_screenshot_url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.AgentUseCase.Validate();
        _ = this.BannerUrl;
        _ = this.BrandColor;
        _ = this.BrandEmail;
        _ = this.BrandName;
        _ = this.BrandPhoneNumber;
        _ = this.BriefCompanyDescription;
        _ = this.CompanyEin;
        _ = this.ContactNameAndTitle;
        _ = this.CustomerSupportEmail;
        _ = this.CustomerSupportPhoneNumber;
        _ = this.Description;
        _ = this.DisplayName;
        _ = this.EntityType;
        _ = this.HelpMessage;
        _ = this.LogoUrl;
        this.OfficialAddress.Validate();
        _ = this.OptInProcessDescription;
        _ = this.PrivacyPolicyUrl;
        _ = this.SampleMessages;
        _ = this.StartMessage;
        _ = this.StopMessage;
        _ = this.TermsAndConditionsUrl;
        _ = this.WebsiteUrl;
        this.BillingCategory?.Validate();
        this.HostingRegion?.Validate();
        _ = this.OptInScreenshotUrl;
    }

    public UnionMember1 ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public UnionMember1 (UnionMember1 unionMember1) : base(unionMember1)
    {  }
    #pragma warning restore CS8618

    public UnionMember1 (IReadOnlyDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    UnionMember1 (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="UnionMember1FromRaw.FromRawUnchecked"/>
    public static UnionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}class UnionMember1FromRaw : IFromRawJson<UnionMember1>
{
    /// <inheritdoc/>
    public UnionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>UnionMember1.FromRawUnchecked(rawData);
}[JsonConverter(typeof(UnionMember1AgentUseCaseConverter))]
public enum UnionMember1AgentUseCase
{
    Verification, Notifications, Marketing, MultiUse
}sealed class UnionMember1AgentUseCaseConverter : JsonConverter<UnionMember1AgentUseCase>
{
    public override UnionMember1AgentUseCase Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "VERIFICATION"=>UnionMember1AgentUseCase.Verification,
            "NOTIFICATIONS"=>UnionMember1AgentUseCase.Notifications,
            "MARKETING"=>UnionMember1AgentUseCase.Marketing,
            "MULTI_USE"=>UnionMember1AgentUseCase.MultiUse,
            _ =>(UnionMember1AgentUseCase)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember1AgentUseCase value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember1AgentUseCase.Verification=>"VERIFICATION",
            UnionMember1AgentUseCase.Notifications=>"NOTIFICATIONS",
            UnionMember1AgentUseCase.Marketing=>"MARKETING",
            UnionMember1AgentUseCase.MultiUse=>"MULTI_USE",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(UnionMember1BillingCategoryConverter))]
public enum UnionMember1BillingCategory
{
    Conversational, SingleMessage, BasicMessage
}sealed class UnionMember1BillingCategoryConverter : JsonConverter<UnionMember1BillingCategory>
{
    public override UnionMember1BillingCategory Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CONVERSATIONAL"=>UnionMember1BillingCategory.Conversational,
            "SINGLE_MESSAGE"=>UnionMember1BillingCategory.SingleMessage,
            "BASIC_MESSAGE"=>UnionMember1BillingCategory.BasicMessage,
            _ =>(UnionMember1BillingCategory)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember1BillingCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember1BillingCategory.Conversational=>"CONVERSATIONAL",
            UnionMember1BillingCategory.SingleMessage=>"SINGLE_MESSAGE",
            UnionMember1BillingCategory.BasicMessage=>"BASIC_MESSAGE",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(UnionMember1HostingRegionConverter))]
public enum UnionMember1HostingRegion
{
    Us, Eu
}sealed class UnionMember1HostingRegionConverter : JsonConverter<UnionMember1HostingRegion>
{
    public override UnionMember1HostingRegion Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "us"=>UnionMember1HostingRegion.Us,
            "eu"=>UnionMember1HostingRegion.Eu,
            _ =>(UnionMember1HostingRegion)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnionMember1HostingRegion value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            UnionMember1HostingRegion.Us=>"us",
            UnionMember1HostingRegion.Eu=>"eu",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}