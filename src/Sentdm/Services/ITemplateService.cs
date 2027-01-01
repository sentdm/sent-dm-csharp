using System;
using System.Threading;
using System.Threading.Tasks;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Services;

/// <summary>
/// Reusable message bodies with named variables.
///
/// <para>A template is substituted at send time from the values you pass, so the
/// copy lives here rather than in your application. WhatsApp templates additionally
/// need Meta's approval before they can be sent, and a template's channel status
/// reports where that stands — an approved SMS template and an unapproved WhatsApp
/// one are the same template in two states.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface ITemplateService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ITemplateServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ITemplateService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Creates a new message template with header, body, footer, and buttons. The
    /// template can be submitted for review immediately or saved as draft for later
    /// submission. `name` is optional: when omitted or blank, a name is generated from
    /// the template's content. It can be changed afterwards with `PUT
    /// /v3/templates/{id}`. `definition` is either a legacy definition or an STL
    /// document (an object with `stlVersion`, see stl.schema.json). An STL template
    /// left without `name` or `language` (or with `language` set to `AUTO`) gets them
    /// from its text, and one left without `category` gets one too; its optional
    /// `channel_definitions` gives channels STL documents of their own (for example
    /// `sms`), and `submit_for_review` submits it. It answers `content_format: content`
    /// with the STL under `pending` until a version is approved. An STL template's
    /// `language` can be changed with `PUT /v3/templates/{id}`; WhatsApp takes it with
    /// the next version submitted. An STL document that is not valid answers 400
    /// VALIDATION_001 with `details` keyed by the path inside it (for example
    /// `definition.buttons.0.url`, or `channel_definitions.sms.body` for a channel's
    /// own). `created_by_agent_id` in the answer is read-only and not a request field:
    /// Sent sets it to the deployed agent whose conversation creates the template (or
    /// to the agent the Composer is building), and to null for anyone else. It is a
    /// label, not a limit: every agent of the account can see and use every template.
    ///
    /// <para>To create an auto-reply, the fixed answer to a keyword a contact sends,
    /// set `auto_reply_action` and give `auto_reply_keywords`. A template created
    /// without `auto_reply_action` is an ordinary one: it never answers a keyword,
    /// whatever its name or text says, and cannot be turned into an auto-reply
    /// afterwards. An auto-reply takes a legacy `definition` only (for example
    /// `{"body": {"multiChannel": {"type": "text", "template": "We are open 9 to
    /// 5."}}}`), its text cannot use variables, and it is reviewed by Sent on every
    /// channel once submitted and answers only when approved. Left without `name` it is
    /// called `Auto-Reply (ACTION)`, for example `Auto-Reply (HELP)`, and left without
    /// `category` it is `UTILITY`. The advice below to write templates as STL is not
    /// for auto-replies yet.</para>
    ///
    /// <para>Legacy definitions are deprecated and stop being accepted on 1 March 2027;
    /// write templates as STL (an object with `stlVersion`). A request whose
    /// `definition` is a legacy one is answered with the headers `Deprecation: true`
    /// and `Link: &lt;https://sent.dm/stl/1.0/stl.schema.json&gt;;
    /// rel="successor-version"`.</para>
    /// </summary>
    Task<ApiResponseTemplate> Create(
        TemplateCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a specific template by its ID. `status` and `definition` describe what
    /// the template sends now; for a template written as content (STL, `content_format:
    /// content`), `definition` is the STL document, null until a version is approved.
    /// `versions` lists the latest version and each older one a channel still needs,
    /// newest first, with its content and its review on each channel: `live` says which
    /// version a channel sends, and `reviewer` who a channel in review is waiting on
    /// (`meta` or `sent`). An edit not submitted yet is listed as `DRAFT`. The
    /// `version` query parameter returns that version alone in `versions` (404 when the
    /// template has no such version, 400 for a number below 1). A legacy template keeps
    /// no earlier versions and lists the current one as version 1. Example:
    /// `"definition": { "stlVersion": "1.0", "body": "Your order shipped" }`.
    /// </summary>
    Task<ApiResponseTemplate> Retrieve(
        TemplateRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(TemplateRetrieveParams, CancellationToken)"/>
    Task<ApiResponseTemplate> Retrieve(
        string id,
        TemplateRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates an existing template's name, category, language, definition, or submits
    /// it for review. `created_by_agent_id` is read-only: no update changes it. While a
    /// legacy template is in review (status PENDING, or any channel awaiting a verdict)
    /// its definition, category and language are frozen and a resubmission is refused —
    /// those requests answer 409 CONFLICT_006. The display name stays editable
    /// throughout.
    ///
    /// <para>A legacy template's `definition`, `category` and `language` are editable
    /// only from status DRAFT, REJECTED or APPROVED. An edit to any of them on a legacy
    /// template in another state (PAUSED, DISABLED or REVOKED) is refused with 400
    /// VALIDATION_001 and the detail "Template (except display name) cannot be updated
    /// unless it is in draft or rejected status"; `name` stays editable in every state.
    /// `submit_for_review` on a PAUSED, DISABLED or REVOKED template is accepted and
    /// answers 200, but opens no review and does not move the status — only the
    /// reviewer can reinstate it.</para>
    ///
    /// <para>For DRAFT and REJECTED legacy templates, save edits first and request
    /// review separately. `submit_for_review: true` submits the stored version and can
    /// return 200 without applying other edits. A change to the `definition`,
    /// `category` or `language` of an APPROVED legacy template is always submitted for
    /// review, also without `submit_for_review`: the template stops sending until it is
    /// approved again. An edit that cannot be submitted is refused, and the template
    /// keeps sending what was approved. A requested AUTHENTICATION category becomes
    /// UTILITY when the new or retained definition has a header.</para>
    ///
    /// <para>Protected onboarding templates can return 400 BUSINESS_030. Legacy display
    /// names reserve the `sent_` prefix.</para>
    ///
    /// <para>None of those status rules applies to an STL template: its draft is
    /// editable in any state, also while a version is in review, and what it sends
    /// changes only once a submitted version is approved.</para>
    ///
    /// <para>An STL template (`content_format: content`) takes `definition` as an STL
    /// document (an object with `stlVersion`, see stl.schema.json), and
    /// `channel_definitions` for channels with a document of their own (for example
    /// `rcs`; a null value takes it away). Either replaces the draft;
    /// `submit_for_review` then submits it as the next version, or answers the version
    /// already submitted when nothing changed. An STL document that is not valid
    /// answers 400 VALIDATION_001 with `details` keyed by the path inside it (for
    /// example `definition.buttons.0.url`, or `channel_definitions.rcs.body`). A
    /// document that fails that schema check writes nothing; a submit refused for
    /// readiness keeps the draft just saved (and `name`, `category` and `language`). An
    /// STL template's `language` can change at any time. WhatsApp takes it with the
    /// next submit, also when the content is unchanged, and keeps sending the approved
    /// version in its own language until WhatsApp approves the new one. An STL
    /// `definition` or `channel_definitions` on a legacy template answers 400
    /// VALIDATION_001, and a legacy `definition` on an STL template answers 409
    /// CONFLICT_026.</para>
    ///
    /// <para>Legacy definitions are deprecated and stop being accepted on 1 March 2027;
    /// write templates as STL (an object with `stlVersion`). A request whose
    /// `definition` is a legacy one is answered with the headers `Deprecation: true`
    /// and `Link: &lt;https://sent.dm/stl/1.0/stl.schema.json&gt;;
    /// rel="successor-version"`.</para>
    /// </summary>
    Task<ApiResponseTemplate> Update(
        TemplateUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(TemplateUpdateParams, CancellationToken)"/>
    Task<ApiResponseTemplate> Update(
        string id,
        TemplateUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieves a paginated list of message templates for the authenticated customer.
    /// Supports filtering by status, category, and search term. Each template's
    /// `channel_statuses` says where it stands on each channel it was submitted for;
    /// `definition` is what the template sends now, null for a template written as
    /// content (STL) until a version is approved. `GET /v3/templates/{id}` has its
    /// versions and their content. `created_by_agent_id` lists the templates one agent
    /// created; `created_by_agent_id=none` lists the templates no agent created. Every
    /// caller, a deployed agent included, lists and can use every template of its
    /// account; the filter only narrows the list.
    /// </summary>
    Task<TemplateListPage> List(
        TemplateListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Soft-deletes a template and can remove its automatic profile copies. Protected
    /// onboarding and required auto-reply templates return 400 BUSINESS_030.
    /// `delete_from_meta: true` requests best-effort Meta cleanup, skipped for
    /// non-imported drafts and previously deleted templates. An STL template's Meta
    /// templates (one for each version registered with Meta) are deleted only with
    /// `delete_from_meta: true`; one another template still sends with (an account
    /// sharing the WhatsApp Business Account), or one Meta fails to delete, is left at
    /// Meta. A 204 confirms local deletion only.
    /// </summary>
    Task Delete(TemplateDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(TemplateDeleteParams, CancellationToken)"/>
    Task Delete(
        string id,
        TemplateDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ITemplateService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ITemplateServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ITemplateServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/templates</c>, but is otherwise the
    /// same as <see cref="ITemplateService.Create(TemplateCreateParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseTemplate>> Create(
        TemplateCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/templates/{id}</c>, but is otherwise the
    /// same as <see cref="ITemplateService.Retrieve(TemplateRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseTemplate>> Retrieve(
        TemplateRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(TemplateRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<ApiResponseTemplate>> Retrieve(
        string id,
        TemplateRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /v3/templates/{id}</c>, but is otherwise the
    /// same as <see cref="ITemplateService.Update(TemplateUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseTemplate>> Update(
        TemplateUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(TemplateUpdateParams, CancellationToken)"/>
    Task<HttpResponse<ApiResponseTemplate>> Update(
        string id,
        TemplateUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/templates</c>, but is otherwise the
    /// same as <see cref="ITemplateService.List(TemplateListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<TemplateListPage>> List(
        TemplateListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v3/templates/{id}</c>, but is otherwise the
    /// same as <see cref="ITemplateService.Delete(TemplateDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        TemplateDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(TemplateDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string id,
        TemplateDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
