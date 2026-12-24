using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// Except for OTP, include text. QUICK_REPLY needs quickReplyType, PHONE_NUMBER needs
/// countryCode and phoneNumber, COPY_CODE needs offerCode, VOICE_CALL needs activeFor,
/// and URL needs urlType and url. A dynamic URL needs one trailing variable.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateButtonProps, TemplateButtonPropsFromRaw>))]
public sealed record class TemplateButtonProps : JsonModel
{
    public required int ActiveFor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("activeFor");
        }
        init { this._rawData.Set("activeFor", value); }
    }

    public required string CountryCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("countryCode");
        }
        init { this._rawData.Set("countryCode", value); }
    }

    public required string OfferCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("offerCode");
        }
        init { this._rawData.Set("offerCode", value); }
    }

    public required string PhoneNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("phoneNumber");
        }
        init { this._rawData.Set("phoneNumber", value); }
    }

    /// <summary>
    /// For QUICK_REPLY, use custom or pre-configured.
    /// </summary>
    public required string QuickReplyType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("quickReplyType");
        }
        init { this._rawData.Set("quickReplyType", value); }
    }

    /// <summary>
    /// The button's label. Required for every button type, and capped at TemplateContentLimits.MaxButtonTextLength
    /// (25) characters.              Meta accepts only static text here, so a label
    /// is refused when it contains a {{...}} variable placeholder, a newline, an
    /// emoji, or WhatsApp formatting markup (*, _, ~) — enforced by ApplyButtonLabelContentRules
    /// in TemplateButtonValidator. Meta reports all four as one error: "Buttons can't
    /// have any variables, newlines, emojis, or formatting characters."
    ///      AUTHENTICATION OTP buttons are the exception: Meta auto-localizes their
    /// label from the template language, and the converter drops whatever text was sent.
    /// </summary>
    public required string Text
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("text");
        }
        init { this._rawData.Set("text", value); }
    }

    /// <summary>
    /// An HTTP or HTTPS address. Static URLs have no variables. A dynamic URL ends
    /// in its single variable placeholder.
    /// </summary>
    public required string Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <summary>
    /// For URL, use static or dynamic.
    /// </summary>
    public required string UrlType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("urlType");
        }
        init { this._rawData.Set("urlType", value); }
    }

    /// <summary>
    /// Variables embedded in a dynamic URL button (only when UrlType = dynamic).
    /// Count is capped by TemplateContentLimits.MaxUrlButtonVariables; the placeholder
    /// must appear at the end of Url (validated in TemplateDefinitionValidator).
    /// </summary>
    public required IReadOnlyList<TemplateVariable> Variables
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<TemplateVariable>>("variables");
        }
        init
        {
            this._rawData.Set<ImmutableArray<TemplateVariable>>(
                "variables",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? AutofillText
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("autofillText");
        }
        init { this._rawData.Set("autofillText", value); }
    }

    public string? OtpType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("otpType");
        }
        init { this._rawData.Set("otpType", value); }
    }

    public string? PackageName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("packageName");
        }
        init { this._rawData.Set("packageName", value); }
    }

    public string? SignatureHash
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("signatureHash");
        }
        init { this._rawData.Set("signatureHash", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ActiveFor;
        _ = this.CountryCode;
        _ = this.OfferCode;
        _ = this.PhoneNumber;
        _ = this.QuickReplyType;
        _ = this.Text;
        _ = this.Url;
        _ = this.UrlType;
        foreach (var item in this.Variables)
        {
            item.Validate();
        }
        _ = this.AutofillText;
        _ = this.OtpType;
        _ = this.PackageName;
        _ = this.SignatureHash;
    }

    public TemplateButtonProps() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateButtonProps(TemplateButtonProps templateButtonProps)
        : base(templateButtonProps) { }
#pragma warning restore CS8618

    public TemplateButtonProps(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateButtonProps(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateButtonPropsFromRaw.FromRawUnchecked"/>
    public static TemplateButtonProps FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateButtonPropsFromRaw : IFromRawJson<TemplateButtonProps>
{
    /// <inheritdoc/>
    public TemplateButtonProps FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplateButtonProps.FromRawUnchecked(rawData);
}
