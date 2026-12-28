using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Messages;

/// <summary>
/// Structured message body format for database storage. Preserves channel-specific
/// components (header, header media, body, footer, buttons, MMS subject and media).
///              Persisted as the messageBody jsonb column on Messages. Every write
/// path goes through MessageUtils.MessageBodyJsonOptions, which writes nulls, so
/// the envelope shape is stable regardless of channel or status. Anything that rebuilds
/// this object field by field — the four IMessageBodyStrategy implementations and
/// MessageUtils.BuildSegmentBody — has to carry every member, or that member is silently
/// dropped on whichever path forgot it.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MessageBody, MessageBodyFromRaw>))]
public sealed record class MessageBody : JsonModel
{
    public IReadOnlyList<MessageButton>? Buttons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MessageButton>>("buttons");
        }
        init
        {
            this._rawData.Set<ImmutableArray<MessageButton>?>(
                "buttons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How many RCS rich cards the message sent in its card message: one is a standalone
    /// card, more is a carousel. Null on every other message, and on a card message
    /// recorded before it was kept (RcsBillingUnits then counts CardMedia). CardMedia
    /// cannot say it, as a card needs no image.
    /// </summary>
    public int? CardCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("cardCount");
        }
        init { this._rawData.Set("cardCount", value); }
    }

    /// <summary>
    /// The images and videos of the RCS rich cards a message sent, in card order;
    /// null on every other message. The cards' titles and descriptions are lines
    /// of Content and their suggestions are in Buttons, so history and the inbox
    /// show them as they show any message.              Not Media: a replay resends
    /// that as the request's attachments (MessageReplayCommandBuilder), which would
    /// turn a card's picture into an MMS attachment or a WhatsApp header on the
    /// next attempt.
    /// </summary>
    public IReadOnlyList<MessageMedia>? CardMedia
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MessageMedia>>("cardMedia");
        }
        init
        {
            this._rawData.Set<ImmutableArray<MessageMedia>?>(
                "cardMedia",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("content");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("content", value);
        }
    }

    /// <summary>
    /// The answers to a WhatsApp Flow, with the message the contact answered. The
    /// answers are kept as WhatsApp returned them, keyed by the Flow's own field
    /// names, which only the customer who built the Flow knows the meaning of.
    /// </summary>
    public FlowResponse? FlowResponse
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FlowResponse>("flowResponse");
        }
        init { this._rawData.Set("flowResponse", value); }
    }

    public string? Footer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("footer");
        }
        init { this._rawData.Set("footer", value); }
    }

    public string? Header
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("header");
        }
        init { this._rawData.Set("header", value); }
    }

    /// <summary>
    /// The media asset that rode a message's header, recorded as sent.
    /// </summary>
    public MessageHeaderMedia? HeaderMedia
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<MessageHeaderMedia>("headerMedia");
        }
        init { this._rawData.Set("headerMedia", value); }
    }

    /// <summary>
    /// Media recorded with the message, including MMS attachments, RCS files and
    /// template media, and captured inbound attachments.              Persisted
    /// rather than derived because a resend and a curfew release rebuild the send
    /// from the stored row — MessageReplayCommandBuilder reads templateId and templateVariables
    /// and nothing else — so media that lives only on the original request would
    /// silently turn a replayed MMS into a text message.
    /// </summary>
    public IReadOnlyList<MessageMedia>? Media
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<MessageMedia>>("media");
        }
        init
        {
            this._rawData.Set<ImmutableArray<MessageMedia>?>(
                "media",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// MMS subject line. Null on every other channel.
    /// </summary>
    public string? Subject
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subject");
        }
        init { this._rawData.Set("subject", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Buttons ?? [])
        {
            item.Validate();
        }
        _ = this.CardCount;
        foreach (var item in this.CardMedia ?? [])
        {
            item.Validate();
        }
        _ = this.Content;
        this.FlowResponse?.Validate();
        _ = this.Footer;
        _ = this.Header;
        this.HeaderMedia?.Validate();
        foreach (var item in this.Media ?? [])
        {
            item.Validate();
        }
        _ = this.Subject;
    }

    public MessageBody() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MessageBody(MessageBody messageBody)
        : base(messageBody) { }
#pragma warning restore CS8618

    public MessageBody(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MessageBody(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MessageBodyFromRaw.FromRawUnchecked"/>
    public static MessageBody FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MessageBodyFromRaw : IFromRawJson<MessageBody>
{
    /// <inheritdoc/>
    public MessageBody FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MessageBody.FromRawUnchecked(rawData);
}

/// <summary>
/// The answers to a WhatsApp Flow, with the message the contact answered. The answers
/// are kept as WhatsApp returned them, keyed by the Flow's own field names, which
/// only the customer who built the Flow knows the meaning of.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<FlowResponse, FlowResponseFromRaw>))]
public sealed record class FlowResponse : JsonModel
{
    public JsonElement? Answers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("answers");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("answers", value);
        }
    }

    /// <summary>
    /// The Flow the message's button opened, as the message recorded it.
    /// </summary>
    public string? FlowID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("flowId");
        }
        init { this._rawData.Set("flowId", value); }
    }

    /// <summary>
    /// The message whose Flow was submitted; null when the reply names none this
    /// customer sent.
    /// </summary>
    public string? InReplyTo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("inReplyTo");
        }
        init { this._rawData.Set("inReplyTo", value); }
    }

    /// <summary>
    /// The template that message was sent from.
    /// </summary>
    public string? TemplateID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("templateId");
        }
        init { this._rawData.Set("templateId", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Answers;
        _ = this.FlowID;
        _ = this.InReplyTo;
        _ = this.TemplateID;
    }

    public FlowResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public FlowResponse(FlowResponse flowResponse)
        : base(flowResponse) { }
#pragma warning restore CS8618

    public FlowResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    FlowResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="FlowResponseFromRaw.FromRawUnchecked"/>
    public static FlowResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class FlowResponseFromRaw : IFromRawJson<FlowResponse>
{
    /// <inheritdoc/>
    public FlowResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        FlowResponse.FromRawUnchecked(rawData);
}
