using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// The review of one version of a template on one channel.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateVersionChannel, TemplateVersionChannelFromRaw>))]
public sealed record class TemplateVersionChannel : JsonModel
{
    /// <summary>
    /// The channel: sms, whatsapp, rcs or mms
    /// </summary>
    public string? Channel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("channel");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("channel", value);
        }
    }

    /// <summary>
    /// Whether this is the version the channel sends, when it sends: approved there
    /// and not stopped by Meta. Whether the account can send on the channel (an active
    /// sender) is not part of it
    /// </summary>
    public bool? Live
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("live");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("live", value);
        }
    }

    /// <summary>
    /// Why the channel is not approved, when a reason was given
    /// </summary>
    public string? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <summary>
    /// Who a channel in review is waiting on: meta once it was submitted to Meta,
    /// or sent for Sent's own review. Null for a channel not in review, and for
    /// WhatsApp while it was not submitted to Meta
    /// </summary>
    public string? Reviewer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reviewer");
        }
        init { this._rawData.Set("reviewer", value); }
    }

    /// <summary>
    /// PENDING, APPROVED, REJECTED, REVOKED when an approval was withdrawn, SUPERSEDED
    /// when a newer version replaced it before a decision, or the state WhatsApp
    /// reports for the template (PAUSED, DISABLED, DELETED and the like)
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
    /// When the channel was decided, or submitted while it is in review
    /// </summary>
    public DateTimeOffset? UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("updated_at");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("updated_at", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Channel;
        _ = this.Live;
        _ = this.Reason;
        _ = this.Reviewer;
        _ = this.Status;
        _ = this.UpdatedAt;
    }

    public TemplateVersionChannel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateVersionChannel(TemplateVersionChannel templateVersionChannel)
        : base(templateVersionChannel) { }
#pragma warning restore CS8618

    public TemplateVersionChannel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateVersionChannel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateVersionChannelFromRaw.FromRawUnchecked"/>
    public static TemplateVersionChannel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateVersionChannelFromRaw : IFromRawJson<TemplateVersionChannel>
{
    /// <inheritdoc/>
    public TemplateVersionChannel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateVersionChannel.FromRawUnchecked(rawData);
}
