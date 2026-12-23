using System;
using System.Threading;
using System.Threading.Tasks;
using Sentdm.Core;
using Sentdm.Models.Conversations;

namespace Sentdm.Services;

/// <summary>
/// Inbound and outbound messages, grouped by the person they are with.
///
/// <para>A conversation is the thread for one contact across every channel — a reply
/// by SMS and one by WhatsApp belong to the same conversation, because they are
/// the same person talking to you.</para>
///
/// <para>Read-only. Sending is **Messages**; a reply arrives here and through your webhooks.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IConversationService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IConversationServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConversationService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Lists messages across conversations, newest first. Recent messages can take a
    /// moment to appear. Excludes WhatsApp Business app echoes and imported history.
    /// </summary>
    Task<ConversationListPage> List(
        ConversationListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the authenticated customer's messages in one conversation, newest first.
    /// Excludes WhatsApp Business app echoes and imported history.
    /// </summary>
    Task<ConversationListMessagesPage> ListMessages(
        ConversationListMessagesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListMessages(ConversationListMessagesParams, CancellationToken)"/>
    Task<ConversationListMessagesPage> ListMessages(
        string id,
        ConversationListMessagesParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IConversationService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IConversationServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConversationServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/conversations</c>, but is otherwise the
    /// same as <see cref="IConversationService.List(ConversationListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ConversationListPage>> List(
        ConversationListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/conversations/{id}</c>, but is otherwise the
    /// same as <see cref="IConversationService.ListMessages(ConversationListMessagesParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ConversationListMessagesPage>> ListMessages(
        ConversationListMessagesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="ListMessages(ConversationListMessagesParams, CancellationToken)"/>
    Task<HttpResponse<ConversationListMessagesPage>> ListMessages(
        string id,
        ConversationListMessagesParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
