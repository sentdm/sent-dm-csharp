using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;
using Sentdm.Exceptions;

namespace Sentdm.Models.Messages;

/// <summary>
/// The result of a multi-recipient send.              Declared here rather than
/// in the service layer. POST /v3/messages used to publish MessageSendResult — a
/// type in Common.Services.Messaging.Contracts — so the public contract was whatever
/// the send service happened to return, and changing that service for an internal
/// reason changed the API. The service keeps its result; this is what a caller sees,
/// and the mapping between them is a decision the endpoint makes.              The
/// shape of an immediate send: it never has a scheduled_at key. A send that carried
/// scheduled_at is a ScheduledSendMessageResponse, and the endpoint decides which
/// of the two to answer with. From always returns this type.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MessageSendResult, MessageSendResultFromRaw>))]
public sealed record class MessageSendResult : JsonModel
{
    public required IReadOnlyList<MessageRecipient> Recipients
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<MessageRecipient>>("recipients");
        }
        init
        {
            this._rawData.Set<ImmutableArray<MessageRecipient>>(
                "recipients",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// QUEUED: the batch is accepted. A request that carried scheduled_at is QUEUED
    ///             here too; each message moves to SCHEDULED once it is held, as
    /// GET /v3/messages/{id} and the             message.scheduled webhook report.
    /// </summary>
    public required ApiEnum<string, Status> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Status>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required string TemplateID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("template_id");
        }
        init { this._rawData.Set("template_id", value); }
    }

    public required string TemplateName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("template_name");
        }
        init { this._rawData.Set("template_name", value); }
    }

    /// <summary>
    /// UTC release time when the message was scheduled. Omitted for immediate sends.
    /// </summary>
    public DateTimeOffset? ScheduledAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("scheduled_at");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("scheduled_at", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Recipients)
        {
            item.Validate();
        }
        this.Status.Validate();
        _ = this.TemplateID;
        _ = this.TemplateName;
        _ = this.ScheduledAt;
    }

    public MessageSendResult() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageSendResult(MessageSendResult messageSendResult)
        : base(messageSendResult) { }
#pragma warning restore CS8618

    public MessageSendResult(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageSendResult(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MessageSendResultFromRaw.FromRawUnchecked"/>
    public static MessageSendResult FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MessageSendResultFromRaw : IFromRawJson<MessageSendResult>
{
    /// <inheritdoc/>
    public MessageSendResult FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MessageSendResult.FromRawUnchecked(rawData);
}

/// <summary>
/// QUEUED: the batch is accepted. A request that carried scheduled_at is QUEUED
///             here too; each message moves to SCHEDULED once it is held, as GET
/// /v3/messages/{id} and the             message.scheduled webhook report.
/// </summary>
[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    Queued,
}

sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "QUEUED" => Status.Queued,
            _ => (Status)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Status.Queued => "QUEUED",
                _ => throw new SentInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
