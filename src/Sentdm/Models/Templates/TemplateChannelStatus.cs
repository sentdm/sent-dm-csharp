using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// Where a template stands on one channel.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TemplateChannelStatus, TemplateChannelStatusFromRaw>))]
public sealed record class TemplateChannelStatus : JsonModel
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
    /// APPROVED while the channel sends the template. Otherwise where its review
    /// stands: PENDING while it is in review, REJECTED once it was rejected, REVOKED
    /// when an approval was withdrawn, or the state WhatsApp reports for the template
    /// (PAUSED, DISABLED, DELETED and the like).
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
    /// When the channel's status was last decided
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
        _ = this.Reason;
        _ = this.Reviewer;
        _ = this.Status;
        _ = this.UpdatedAt;
    }

    public TemplateChannelStatus() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateChannelStatus(TemplateChannelStatus templateChannelStatus)
        : base(templateChannelStatus) { }
#pragma warning restore CS8618

    public TemplateChannelStatus(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateChannelStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TemplateChannelStatusFromRaw.FromRawUnchecked"/>
    public static TemplateChannelStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TemplateChannelStatusFromRaw : IFromRawJson<TemplateChannelStatus>
{
    /// <inheritdoc/>
    public TemplateChannelStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => TemplateChannelStatus.FromRawUnchecked(rawData);
}
