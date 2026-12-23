using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// Interactive button in a message template
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateButton, TemplateButtonFromRaw>))]
public sealed record class TemplateButton : JsonModel
{
    /// <summary>
    /// Except for OTP, include text. QUICK_REPLY needs quickReplyType, PHONE_NUMBER
    /// needs countryCode and phoneNumber, COPY_CODE needs offerCode, VOICE_CALL needs
    /// activeFor, and URL needs urlType and url. A dynamic URL needs one trailing variable.
    /// </summary>
    public required TemplateButtonProps Props
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<TemplateButtonProps>("props");
        }
        init { this._rawData.Set("props", value); }
    }

    /// <summary>
    /// Use QUICK_REPLY, URL, VOICE_CALL, PHONE_NUMBER, COPY_CODE or OTP. Button types
    /// are case-sensitive.
    /// </summary>
    public required string Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The button's identifier (1-based index), unique within the template.
    ///         Omitting it is only safe for a template holding a single button. The
    /// field is a non-nullable int, so every button that leaves it out defaults to
    /// 0, and two such buttons are refused by the unique-id rule ("Button IDs must
    /// be unique"). Number them from 1 in the order they should appear — order matters
    /// on RCS, where only the first four buttons render.
    /// </summary>
    public int? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("id", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Props.Validate();
        _ = this.Type;
        _ = this.ID;
    }

    public TemplateButton() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateButton(TemplateButton templateButton)
        : base(templateButton) { }
#pragma warning restore CS8618

    public TemplateButton(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateButton(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateButtonFromRaw.FromRawUnchecked"/>
    public static TemplateButton FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateButtonFromRaw : IFromRawJson<TemplateButton>
{
    /// <inheritdoc/>
    public TemplateButton FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplateButton.FromRawUnchecked(rawData);
}
