using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// One version of a template.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateVersion, TemplateVersionFromRaw>))]
public sealed record class TemplateVersion : JsonModel
{
    /// <summary>
    /// For a template written as content (STL): the content of the channels that
    /// have their own, by channel. A channel not listed uses definition. Omitted
    /// when there is none.
    /// </summary>
    public IReadOnlyDictionary<string, AnyTemplateDefinition>? ChannelDefinitions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, AnyTemplateDefinition>>(
                "channel_definitions"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, AnyTemplateDefinition>?>(
                "channel_definitions",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// The review on each channel, in canonical order: sms, whatsapp, rcs, mms.
    /// A channel whose content did not change is not reviewed again and stays on
    /// its older version, which is listed too.
    /// </summary>
    public IReadOnlyList<TemplateVersionChannel>? Channels
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<TemplateVersionChannel>>(
                "channels"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<TemplateVersionChannel>?>(
                "channels",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// What a template sends: a legacy definition, or an STL document (an object
    /// with `stlVersion`).
    /// </summary>
    public AnyTemplateDefinition? Definition
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<AnyTemplateDefinition>("definition");
        }
        init { this._rawData.Set("definition", value); }
    }

    /// <summary>
    /// DRAFT for an edit not submitted yet, PENDING while it is in review, APPROVED
    /// once at least one channel approved it, REJECTED when no channel approved
    /// it or is reviewing it, or SUPERSEDED when a newer version replaced it before
    /// it was decided. A legacy template's is the template's own status.
    /// </summary>
    public string? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("status");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("status", value);
        }
    }

    /// <summary>
    /// When it was submitted for review. Null for a draft, and for a legacy template,
    /// which does not record it.
    /// </summary>
    public DateTimeOffset? SubmittedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("submitted_at");
        }
        init { this._rawData.Set("submitted_at", value); }
    }

    /// <summary>
    /// 1 for the first version, counting up
    /// </summary>
    public int? Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("version");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("version", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (this.ChannelDefinitions != null)
        {
            foreach (var item in this.ChannelDefinitions.Values)
            {
                item.Validate();
            }
        }
        foreach (var item in this.Channels ?? [])
        {
            item.Validate();
        }
        this.Definition?.Validate();
        _ = this.Status;
        _ = this.SubmittedAt;
        _ = this.Version;
    }

    public TemplateVersion() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateVersion(TemplateVersion templateVersion)
        : base(templateVersion) { }
#pragma warning restore CS8618

    public TemplateVersion(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateVersion(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateVersionFromRaw.FromRawUnchecked"/>
    public static TemplateVersion FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateVersionFromRaw : IFromRawJson<TemplateVersion>
{
    /// <inheritdoc/>
    public TemplateVersion FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TemplateVersion.FromRawUnchecked(rawData);
}
