using System = System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Templates;

[JsonConverter(typeof(JsonModelConverter<TemplateButtonProps, TemplateButtonPropsFromRaw>))]
public sealed record class TemplateButtonProps : JsonModel
{
    public int? ActiveFor {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
                "activeFor"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("activeFor", value);
        }
    }

    public string? AutofillText {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "autofillText"
            );
        }
        init { this._rawData.Set("autofillText", value); }
    }

    public string? CountryCode {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "countryCode"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("countryCode", value);
        }
    }

    public string? OfferCode {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "offerCode"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("offerCode", value);
        }
    }

    public string? OtpType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "otpType"
            );
        }
        init { this._rawData.Set("otpType", value); }
    }

    public string? PackageName {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "packageName"
            );
        }
        init { this._rawData.Set("packageName", value); }
    }

    public string? PhoneNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "phoneNumber"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("phoneNumber", value);
        }
    }

    public ApiEnum<string, QuickReplyType>? QuickReplyType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, QuickReplyType>>(
                "quickReplyType"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("quickReplyType", value);
        }
    }

    public string? SignatureHash {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "signatureHash"
            );
        }
        init { this._rawData.Set("signatureHash", value); }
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
    public string? Text {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "text"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("text", value);
        }
    }

    /// <summary>
    /// Static URLs have no variables. A dynamic URL ends in its single variable placeholder.
    /// </summary>
    public string? Url {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "url"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("url", value);
        }
    }

    public ApiEnum<string, TemplateButtonPropsUrlType>? UrlType {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, TemplateButtonPropsUrlType>>(
                "urlType"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("urlType", value);
        }
    }

    /// <summary>
    /// Variables embedded in a dynamic URL button (only when UrlType = dynamic).
    /// Count is capped by TemplateContentLimits.MaxUrlButtonVariables; the placeholder
    /// must appear at the end of Url (validated in TemplateDefinitionValidator).
    /// </summary>
    public IReadOnlyList<TemplateVariable>? Variables {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplateVariable>>(
                "variables"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateVariable>?>(
                "variables",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ActiveFor;
        _ = this.AutofillText;
        _ = this.CountryCode;
        _ = this.OfferCode;
        _ = this.OtpType;
        _ = this.PackageName;
        _ = this.PhoneNumber;
        this.QuickReplyType?.Validate();
        _ = this.SignatureHash;
        _ = this.Text;
        _ = this.Url;
        this.UrlType?.Validate();
        foreach (var item in this.Variables ?? [])
        {
            item.Validate();
        }
    }

    public TemplateButtonProps ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateButtonProps (TemplateButtonProps templateButtonProps) : base(
        templateButtonProps
    )
    {  }
    #pragma warning restore CS8618

    public TemplateButtonProps (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateButtonProps (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="TemplateButtonPropsFromRaw.FromRawUnchecked"/>
    public static TemplateButtonProps FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class TemplateButtonPropsFromRaw : IFromRawJson<TemplateButtonProps>
{
    /// <inheritdoc/>
    public TemplateButtonProps FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>TemplateButtonProps.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(QuickReplyTypeConverter))]
public enum QuickReplyType
{
    Custom, PreConfigured
}sealed class QuickReplyTypeConverter : JsonConverter<QuickReplyType>
{
    public override QuickReplyType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "custom"=>QuickReplyType.Custom,
            "pre-configured"=>QuickReplyType.PreConfigured,
            _ =>(QuickReplyType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        QuickReplyType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            QuickReplyType.Custom=>"custom",
            QuickReplyType.PreConfigured=>"pre-configured",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}[JsonConverter(typeof(TemplateButtonPropsUrlTypeConverter))]
public enum TemplateButtonPropsUrlType
{
    Static, Dynamic
}sealed class TemplateButtonPropsUrlTypeConverter : JsonConverter<TemplateButtonPropsUrlType>
{
    public override TemplateButtonPropsUrlType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "static"=>TemplateButtonPropsUrlType.Static,
            "dynamic"=>TemplateButtonPropsUrlType.Dynamic,
            _ =>(TemplateButtonPropsUrlType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TemplateButtonPropsUrlType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            TemplateButtonPropsUrlType.Static=>"static",
            TemplateButtonPropsUrlType.Dynamic=>"dynamic",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}