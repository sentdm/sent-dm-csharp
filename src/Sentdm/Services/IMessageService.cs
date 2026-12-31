using System;
using System.Threading;
using System.Threading.Tasks;
using Sentdm.Core;
using Sentdm.Models.Messages;

namespace Sentdm.Services;

/// <summary>
/// Send a message and follow what happened to it.
///
/// <para>One endpoint sends on any channel: pass `channel: "sent"` and we pick between
/// SMS, WhatsApp and RCS per recipient using your routing rules, or name a channel
/// to pin it. A send is accepted asynchronously — `POST /v3/messages` returns an
/// id, and delivery is reported through `GET /v3/messages/{id}`, its activities,
/// or a webhook.</para>
///
/// <para>**A message needs a sender.** What you can send, where, and at what cost
/// is decided by the markets under **Channels**. A `202` can be followed by a routing
/// failure if there is no sender for the destination. Check the individual message status.</para>
///
/// <para>**A message can be resent.** `POST /v3/messages/{id}/resend` sends a finished
/// message — typically one BLOCKED for insufficient balance — again, as a new message
/// with its own id. It is a new send, not a free retry: every policy runs again,
/// the new message is billed, and its status webhooks fire for its own id. A FILTERED
/// message is never resendable.</para>
///
/// <para>**A scheduled message can be called off.** `POST /v3/messages/{id}/cancel`
/// cancels a send you scheduled with `scheduled_at`, as long as it has not been released
/// yet. Cancelling is free, fires `message.cancelled`, and is final — a cancelled
/// message cannot be resent.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IMessageService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IMessageServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IMessageService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Calls off a message you scheduled with `scheduled_at`, before it is released for
    /// sending. The message moves to `CANCELLED`, which is terminal, and it is never
    /// sent.
    ///
    /// <para>**Only a SCHEDULED message can be cancelled.** A message that has already
    /// been released — queued, in flight, or finished — returns 409. The release
    /// sweeper runs continuously, so a cancellation sent within about a minute of the
    /// scheduled instant can lose that race and be refused; cancel with time to spare.</para>
    ///
    /// <para>**One message per call.** A send to many recipients, or on several
    /// channels, becomes one message per recipient × channel, each with its own id;
    /// cancel the ones you want stopped. There is no bulk cancellation.</para>
    ///
    /// <para>**Cancelling is free**, and nothing was charged for the hold in the first
    /// place — a scheduled message is only priced and billed at release.</para>
    ///
    /// <para>**The `message.cancelled` event** carries the original `scheduled_at`.
    /// Repeating the cancellation returns `200` without creating another event. Webhook
    /// delivery can retry. `Idempotency-Key` is honoured.</para>
    ///
    /// <para>A cancelled message cannot be resent — send a new one.</para>
    ///
    /// <para>The response is the message itself, in the same shape `GET
    /// /v3/messages/{id}` returns, so the `status` you read back is the one now stored
    /// on the row, and `scheduled_at` is the time it would have gone out. `GET
    /// /v3/messages/{id}` keeps reporting both afterwards.</para>
    ///
    /// <para>Sent writes CANCELLED before reading the timeline, so the returned
    /// `events` includes the cancellation. A separate cached message lookup can briefly
    /// show the previous state.</para>
    /// </summary>
    Task<ApiResponseOfCancelledMessage> Cancel(
        MessageCancelParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Cancel(MessageCancelParams, CancellationToken)"/>
    Task<ApiResponseOfCancelledMessage> Cancel(
        string id,
        MessageCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Resends a message you already sent, as a new message, without rebuilding the
    /// request. The typical use is recovering a BLOCKED message — for example one
    /// refused for insufficient balance — after the account has been topped up.
    ///
    /// <para>**A resend is a new message.** It gets its own message id, returned in
    /// `recipients[0].message_id`, with its own status, delivery attempts and charge.
    /// The message you resent is left exactly as it was. Each accepted resend is
    /// billed; a client that resends on every failure is charged on every loop.</para>
    ///
    /// <para>**Every policy runs again.** The resend goes back through the full send
    /// pipeline — consent, balance, KYC and channel quota, template approval, quiet
    /// hours and channel health — so it can land on BLOCKED, FILTERED or SCHEDULED
    /// again rather than being sent, exactly as a fresh send would. Status webhooks
    /// (message.queued, message.sent, message.delivered, message.blocked,
    /// message.filtered, message.failed) fire for the new message id.</para>
    ///
    /// <para>**What can be resent.** A message in a terminal state — DELIVERED, FAILED,
    /// READ or BLOCKED — or one stuck at SENT for more than 15 minutes. A FILTERED
    /// message can never be resent: the recipient opted out or a routing rule refused
    /// the send. A message still in flight (QUEUED, PROCESSED, ROUTED), held for quiet
    /// hours (SCHEDULED), or SENT less than 15 minutes ago returns 409. A message can
    /// be resent more than once, one resend at a time: while an earlier resend of it is
    /// still in flight, a new resend returns 409. Each accepted resend is another new
    /// message. A resend can itself be resent; the new message's parent is still the
    /// original.</para>
    ///
    /// <para>The resend keeps the channel the message was originally requested on; the
    /// channel cannot be changed on a resend. To change channels, send a new message.
    /// An identical retry with the same `Idempotency-Key` can replay a stored success.
    /// Check the outcome before retrying to avoid duplicate sends.</para>
    ///
    /// <para>The response has the same shape as `POST /v3/messages`: `recipients` has a
    /// single entry whose `message_id` is the new message's id.</para>
    /// </summary>
    Task<MessageSendResponse> Resend(
        MessageResendParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Resend(MessageResendParams, CancellationToken)"/>
    Task<MessageSendResponse> Resend(
        string id,
        MessageResendParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the activity log for a specific message. Activities track the message
    /// lifecycle including acceptance, processing, sending, delivery, and any errors.
    /// Only the newest entry per status is returned, including SCHEDULED, CANCELLED,
    /// FILTERED and BLOCKED. SCHEDULED and CANCELLED can carry scheduled_at, the latest
    /// hold's due time. Prices are message totals repeated on each activity.
    /// </summary>
    Task<ApiResponseOfMessageActivities> RetrieveActivities(
        MessageRetrieveActivitiesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveActivities(MessageRetrieveActivitiesParams, CancellationToken)"/>
    Task<ApiResponseOfMessageActivities> RetrieveActivities(
        string id,
        MessageRetrieveActivitiesParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves the current status and details of a message by ID. Includes delivery
    /// status, timestamps, and error information if applicable. A message that is or
    /// was held for a later time (a send you scheduled with scheduled_at, a quiet-hours
    /// hold, or a message you cancelled while it was held) is returned as a
    /// ScheduledMessageResponse: the same fields plus scheduled_at, the instant it is
    /// held for in UTC — or, on a CANCELLED message, the instant that was called off. A
    /// message sent immediately has no scheduled_at key.
    /// </summary>
    Task<ApiResponseOfMessage> RetrieveStatus(
        MessageRetrieveStatusParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveStatus(MessageRetrieveStatusParams, CancellationToken)"/>
    Task<ApiResponseOfMessage> RetrieveStatus(
        string id,
        MessageRetrieveStatusParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a template or plain text to one or more recipients. A `202` confirms
    /// acceptance. A missing SMS route can cause a later delivery failure. Supports
    /// multi-channel broadcast — when multiple channels are specified (e.g. ["sms",
    /// "whatsapp"]), a separate message is created for each distinct (recipient,
    /// channel) pair: a recipient or channel listed twice is sent once. To choose which
    /// of your own numbers a send goes out from, use 'channels': {"sms": [{"from":
    /// ["+12125550000", "+14155550000"]}]}. Each channel holds a list of entries, each
    /// with 'from' and optionally 'country' and 'strategy'; 'country' and 'strategy'
    /// are stored but not acted on yet, so every entry's numbers apply to every
    /// recipient on that channel. Every number listed must be an active sender on your
    /// account. Like the other account-level preconditions below, that is checked per
    /// message rather than when the request is received: the request is still accepted
    /// with 202, and each affected message is reported as BLOCKED with error code
    /// BUSINESS_029 on GET /v3/messages/{id} and the message.blocked webhook. Each
    /// channel's numbers restrict which numbers that channel may use; it does not
    /// choose channels — 'channel' does, and the two can be combined. With 'channel'
    /// left at auto-detect, a recipient best served by a channel you listed no numbers
    /// for still goes out on it. Where several of the listed numbers could serve a
    /// recipient, routing prefers the one whose area code matches theirs. Keys: sms,
    /// whatsapp, rcs, mms. Returns immediately with per-recipient message IDs for async
    /// tracking via webhooks or the GET /v3/messages/{id} endpoint. Use sandbox: true
    /// to simulate without template lookup, message storage, queueing, callbacks or
    /// charges. An omitted or false flag allows delivery. On a live send, an unknown
    /// template returns 404 (RESOURCE_002), and an explicitly requested channel without
    /// template approval can return 400 (BUSINESS_012). Later preconditions include
    /// insufficient balance, a template not approved for sending, or free-form content
    /// with no open conversation with the contact. These later gates can produce
    /// BLOCKED after 202 on GET /v3/messages/{id} and the message.blocked webhook. To
    /// send later, set scheduled_at (ISO-8601 with an explicit UTC offset; a value
    /// without one is rejected) between 1 minute and 30 days ahead: the response is a
    /// ScheduledSendMessageResponse (the same fields plus scheduled_at; status is still
    /// QUEUED). A message held as SCHEDULED becomes eligible for asynchronous release
    /// at that time, and a message.scheduled webhook fires once it is held. Balance and
    /// template approval are evaluated at release, not at acceptance. Quiet hours are
    /// not checked when the request is accepted: if the time falls inside a legally
    /// protected quiet-hours window for a recipient, that message is moved to the next
    /// allowed time at release and a second message.scheduled webhook reports the new
    /// scheduled_at. An account may hold at most 1,000,000 scheduled messages at once:
    /// a message scheduled past that is reported as BLOCKED (LIMIT_001) instead of
    /// being held. Pass an optional agent_id (UUID of one of your non-retired Sent
    /// Agents) to hand off each recipient to that agent once their message is accepted
    /// by the provider (SENT). For scheduled messages, enrollment runs after release
    /// when the message is sent; cancelled, blocked, or failed sends (including carrier
    /// failures received before enrollment runs) are not enrolled, and a carrier
    /// failure arriving after enrollment ends the newly created instance if no turn has
    /// started yet. The agent's configured mode governs routing and wakes, and the
    /// transactional send does not count against the agent's spend cap.
    /// </summary>
    Task<MessageSendResponse> Send(
        MessageSendParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IMessageService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IMessageServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IMessageServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/messages/{id}/cancel</c>, but is otherwise the
    /// same as <see cref="IMessageService.Cancel(MessageCancelParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseOfCancelledMessage>> Cancel(
        MessageCancelParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Cancel(MessageCancelParams, CancellationToken)"/>
    Task<HttpResponse<ApiResponseOfCancelledMessage>> Cancel(
        string id,
        MessageCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/messages/{id}/resend</c>, but is otherwise the
    /// same as <see cref="IMessageService.Resend(MessageResendParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MessageSendResponse>> Resend(
        MessageResendParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Resend(MessageResendParams, CancellationToken)"/>
    Task<HttpResponse<MessageSendResponse>> Resend(
        string id,
        MessageResendParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/messages/{id}/activities</c>, but is otherwise the
    /// same as <see cref="IMessageService.RetrieveActivities(MessageRetrieveActivitiesParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseOfMessageActivities>> RetrieveActivities(
        MessageRetrieveActivitiesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveActivities(MessageRetrieveActivitiesParams, CancellationToken)"/>
    Task<HttpResponse<ApiResponseOfMessageActivities>> RetrieveActivities(
        string id,
        MessageRetrieveActivitiesParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/messages/{id}</c>, but is otherwise the
    /// same as <see cref="IMessageService.RetrieveStatus(MessageRetrieveStatusParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseOfMessage>> RetrieveStatus(
        MessageRetrieveStatusParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveStatus(MessageRetrieveStatusParams, CancellationToken)"/>
    Task<HttpResponse<ApiResponseOfMessage>> RetrieveStatus(
        string id,
        MessageRetrieveStatusParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/messages</c>, but is otherwise the
    /// same as <see cref="IMessageService.Send(MessageSendParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<MessageSendResponse>> Send(
        MessageSendParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
