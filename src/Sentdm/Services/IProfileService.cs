using System;
using System.Threading;
using System.Threading.Tasks;
using Sentdm.Core;
using Sentdm.Models.Profiles;
using Sentdm.Services.Profiles;

namespace Sentdm.Services;

/// <summary>
/// **Deprecated — use Sender Profiles.**
///
/// <para>The original profile resource, kept because it has live callers. It still
/// works, and its replacement is `/v3/sender-profiles`, which takes the identity
/// and the campaign in one call instead of across three.</para>
///
/// <para>New integrations should not start here.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IProfileService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IProfileServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IProfileService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    ICampaignService Campaigns { get; }

    /// <summary>
    /// **Deprecated.** This endpoint is replaced by `/v3/sender-profiles` and will be
    /// removed in a future release. New integrations should use `/v3/sender-profiles`,
    /// which models a profile's markets, compliance, brand, campaigns and billing
    /// explicitly.
    ///
    /// <para>Creates a new sender profile within an organization. Profiles represent
    /// different brands, departments, or use cases, each with their own messaging
    /// configuration and settings. Requires admin role in the organization: a signed-in
    /// admin, or an API key issued with the admin role.</para>
    ///
    /// <para>## WhatsApp Business Account</para>
    ///
    /// <para>To connect WhatsApp, provide `whatsapp_business_account` with `waba_id`
    /// and `access_token`. You can also supply `phone_number_id` for an existing
    /// number. Obtain these from Meta Business Manager by creating a System User with
    /// `whatsapp_business_messaging` and `whatsapp_business_management` permissions.
    /// With a number, Sent’s Meta app must be subscribed to the account’s webhooks:
    /// Sent subscribes it with your `access_token`, which has to be issued for Sent’s
    /// app. The request fails when the subscription cannot be confirmed.</para>
    ///
    /// <para>Omit the object to create a profile without WhatsApp. The organization’s
    /// account is never inherited. Only creation with credentials returns a live
    /// `waba_id`. Profile reads and updates omit it. Sandbox creation can return a
    /// placeholder ID.</para>
    ///
    /// <para>## Brand</para>
    ///
    /// <para>Include the optional `brand` field to create the brand for this profile at
    /// the same time. Cannot be used when `inherit_tcr_brand` is `true`.</para>
    ///
    /// <para>## Payment Details</para>
    ///
    /// <para>`billing_model` defaults to `profile`. Explicit `profile` and
    /// `profile_and_organization` require `billing_contact` for validation. This legacy
    /// route does not save an invoice recipient or register a card. Omit
    /// `payment_details` and manage payment methods in the dashboard.</para>
    /// </summary>
    [Obsolete("deprecated")]
    Task<ApiResponseOfProfileDetail> Create(
        ProfileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// **Deprecated.** This endpoint is replaced by `/v3/sender-profiles` and will be
    /// removed in a future release. New integrations should use `/v3/sender-profiles`,
    /// which models a profile's markets, compliance, brand, campaigns and billing
    /// explicitly.
    ///
    /// <para>Retrieves detailed information about a specific sender profile within an
    /// organization, including brand and KYC information if a brand has been
    /// configured.</para>
    /// </summary>
    [Obsolete("deprecated")]
    Task<ApiResponseOfProfileDetail> Retrieve(
        ProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ProfileRetrieveParams, CancellationToken)"/>
    [Obsolete("deprecated")]
    Task<ApiResponseOfProfileDetail> Retrieve(
        string profileID,
        ProfileRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// **Deprecated.** This endpoint is replaced by `/v3/sender-profiles` and will be
    /// removed in a future release. New integrations should use `/v3/sender-profiles`,
    /// which models a profile's markets, compliance, brand, campaigns and billing
    /// explicitly.
    ///
    /// <para>Updates a profile's configuration and settings. Requires admin role in the
    /// organization: a signed-in admin, or an API key issued with the admin role.
    /// Supply at least one supported change. An SMS number can be changed on its own.
    /// Number transfers involve separate operations. If release or association fails,
    /// other profile edits may already be saved and the old number may have been
    /// released. Check assignments before retrying. Replace an existing US SMS sender
    /// with a US number. Without a US sender, a first non-US assignment adds a sender
    /// in that market and `sending_phone_number` stays null. Check `GET
    /// /v3/channels/sms` for market senders. A number being released cannot be the
    /// final sender on the other channel. A WhatsApp-only change cannot release a
    /// number used by SMS in any market, MMS or voice. Configure WhatsApp on the
    /// profile before assigning a WhatsApp number. Changing the number clears its old
    /// Meta phone number ID. The new number needs registration before it can send. An
    /// empty `sending_phone_number` releases the current US sender when paired with
    /// another supported edit. Empty input alone returns 400. Whitespace alone is
    /// ignored. Set `short_name` to `""` to clear it. Omission, null and
    /// whitespace-only input leave it unchanged.</para>
    ///
    /// <para>## Brand Management</para>
    ///
    /// <para>Include the optional `brand` field to create or update the brand
    /// associated with this profile. The brand holds KYC and TCR compliance data (legal
    /// business info, contact details, messaging vertical). Once a brand has been
    /// submitted to TCR it cannot be modified. Setting `inherit_tcr_brand: true` and
    /// providing `brand` in the same request is not allowed.</para>
    ///
    /// <para>## Payment Details</para>
    ///
    /// <para>Only `billing_model` changes billing. Switching to `profile` or
    /// `profile_and_organization` requires `billing_contact`. It is validated for
    /// compatibility but does not change the invoice recipient. A change of payer
    /// returns `400` while the current payer has a negative balance. Sandbox checks
    /// billing transitions only for an existing profile you administer in this
    /// organization, and does not check the payer's balance: a change it accepts can
    /// still return `400` live. A request with only `billing_contact` returns `400`. Do
    /// not send `payment_details`: this route does not register a card. Manage payment
    /// methods in the dashboard.</para>
    ///
    /// <para>## Deprecated fields</para>
    ///
    /// <para>`sending_phone_number_profile_id` and `sending_whatsapp_number_profile_id`
    /// are **accepted and ignored**. Sender borrowing is gone: a profile cannot send
    /// from another profile's number, because two profiles behind one sender makes an
    /// inbound reply and a delivery receipt ambiguous about whose they are.</para>
    ///
    /// <para>Neither field counts as a change. Sending only retired fields returns
    /// `400`. Both read back as `null`.</para>
    ///
    /// <para>Give the profile a sender of its own instead — `POST /v3/channels/sms` or
    /// `POST /v3/channels/whatsapp`, sent with the `x-profile-id` header naming it.</para>
    /// </summary>
    [Obsolete("deprecated")]
    Task<ApiResponseOfProfileDetail> Update(
        ProfileUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(ProfileUpdateParams, CancellationToken)"/>
    [Obsolete("deprecated")]
    Task<ApiResponseOfProfileDetail> Update(
        string profileID,
        ProfileUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// **Deprecated.** This endpoint is replaced by `/v3/sender-profiles` and will be
    /// removed in a future release. New integrations should use `/v3/sender-profiles`,
    /// which models a profile's markets, compliance, brand, campaigns and billing
    /// explicitly.
    ///
    /// <para>Retrieves all sender profiles within an organization, including brand
    /// information for each profile. Profiles represent different brands, departments,
    /// or use cases within an organization, each with their own messaging
    /// configuration. When authenticated as a specific sender profile, only that
    /// profile is returned.</para>
    /// </summary>
    [Obsolete("deprecated")]
    Task<ApiResponseOfProfilesList> List(
        ProfileListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// **Deprecated.** This endpoint is replaced by `/v3/sender-profiles` and will be
    /// removed in a future release. New integrations should use `/v3/sender-profiles`,
    /// which models a profile's markets, compliance, brand, campaigns and billing
    /// explicitly.
    ///
    /// <para>Soft deletes a sender profile. The profile will be marked as deleted but
    /// data is retained. Resource cleanup is best effort. Numbers may remain assigned.
    /// WhatsApp deregistration is attempted only for the last live account using the
    /// number. Requires admin role in the organization: a signed-in admin, or an API
    /// key issued with the admin role.</para>
    ///
    /// <para>A number it holds that your WhatsApp Business Account still carries
    /// refuses the delete with a `409 CONFLICT_012`, and nothing is deleted: the number
    /// would return to our shared inventory while Meta still routes WhatsApp to it, and
    /// only you can take it off the account — deregister **and** delete it in WhatsApp
    /// Manager, then try again. A `409 CONFLICT_013` means the account could not be
    /// read, so we cannot tell.</para>
    /// </summary>
    [Obsolete("deprecated")]
    Task Delete(ProfileDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(ProfileDeleteParams, CancellationToken)"/>
    [Obsolete("deprecated")]
    Task Delete(
        string profileID,
        ProfileDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// **Deprecated.** This endpoint is replaced by `/v3/sender-profiles` and will be
    /// removed in a future release. New integrations should use `/v3/sender-profiles`,
    /// which models a profile's markets, compliance, brand, campaigns and billing
    /// explicitly.
    ///
    /// <para>Checks setup prerequisites in order. A failure returns 400 at that step;
    /// correct it and retry to check the remaining steps. An already onboarded profile
    /// that passes the initial checks returns 200. Otherwise a successful request
    /// returns 202 and starts background provisioning. Sent attempts to report the
    /// outcome to `webHookUrl`. A 202 does not guarantee activation or callback
    /// delivery.</para>
    ///
    /// <para>Requires admin role: a signed-in admin, or an API key issued with the
    /// admin role. The key can be the organization's or the profile's own, and its
    /// account must be an admin or owner of the profile, or of the organization it
    /// belongs to. The key a new profile is issued is a developer key and is refused.</para>
    ///
    /// <para>Live setup checks the following prerequisites. The last check applies only
    /// to profiles that still need onboarding. Sandbox returns a simulated 202 after
    /// access checks and skips provisioning.</para>
    ///
    /// <para>- Profile must have a name, short name, and description (short name max 50
    /// characters, description max 5000) - webHookUrl must be supplied on the request -
    /// A KYC form submission is required - A brand is required, either on the profile
    /// or inherited from the parent organization - TCR applications must have at least
    /// one campaign, own or inherited - Main destinations outside the US must satisfy
    /// the applicable document groups - TCR applications must state whether they
    /// inherit the organization's TCR brand and campaign</para>
    ///
    /// <para>Outcome: - Successful onboarding sets the profile's public status to
    /// `approved`. Check the brand, campaigns and channels separately for registration
    /// and availability. - A profile can complete setup without WhatsApp. - If the
    /// callback does not arrive, read the profile before retrying. A failed attempt can
    /// leave some setup steps complete.</para>
    /// </summary>
    [Obsolete("deprecated")]
    Task<ApiResponseOfProfileCompletionResult> Complete(
        ProfileCompleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Complete(ProfileCompleteParams, CancellationToken)"/>
    [Obsolete("deprecated")]
    Task<ApiResponseOfProfileCompletionResult> Complete(
        string profileID,
        ProfileCompleteParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IProfileService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IProfileServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IProfileServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    ICampaignServiceWithRawResponse Campaigns { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/profiles</c>, but is otherwise the
    /// same as <see cref="IProfileService.Create(ProfileCreateParams?, CancellationToken)"/>.
    /// </summary>
    [Obsolete("deprecated")]
    Task<HttpResponse<ApiResponseOfProfileDetail>> Create(
        ProfileCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/profiles/{profileId}</c>, but is otherwise the
    /// same as <see cref="IProfileService.Retrieve(ProfileRetrieveParams, CancellationToken)"/>.
    /// </summary>
    [Obsolete("deprecated")]
    Task<HttpResponse<ApiResponseOfProfileDetail>> Retrieve(
        ProfileRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ProfileRetrieveParams, CancellationToken)"/>
    [Obsolete("deprecated")]
    Task<HttpResponse<ApiResponseOfProfileDetail>> Retrieve(
        string profileID,
        ProfileRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /v3/profiles/{profileId}</c>, but is otherwise the
    /// same as <see cref="IProfileService.Update(ProfileUpdateParams, CancellationToken)"/>.
    /// </summary>
    [Obsolete("deprecated")]
    Task<HttpResponse<ApiResponseOfProfileDetail>> Update(
        ProfileUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(ProfileUpdateParams, CancellationToken)"/>
    [Obsolete("deprecated")]
    Task<HttpResponse<ApiResponseOfProfileDetail>> Update(
        string profileID,
        ProfileUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/profiles</c>, but is otherwise the
    /// same as <see cref="IProfileService.List(ProfileListParams?, CancellationToken)"/>.
    /// </summary>
    [Obsolete("deprecated")]
    Task<HttpResponse<ApiResponseOfProfilesList>> List(
        ProfileListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v3/profiles/{profileId}</c>, but is otherwise the
    /// same as <see cref="IProfileService.Delete(ProfileDeleteParams, CancellationToken)"/>.
    /// </summary>
    [Obsolete("deprecated")]
    Task<HttpResponse> Delete(
        ProfileDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(ProfileDeleteParams, CancellationToken)"/>
    [Obsolete("deprecated")]
    Task<HttpResponse> Delete(
        string profileID,
        ProfileDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/profiles/{profileId}/complete</c>, but is otherwise the
    /// same as <see cref="IProfileService.Complete(ProfileCompleteParams, CancellationToken)"/>.
    /// </summary>
    [Obsolete("deprecated")]
    Task<HttpResponse<ApiResponseOfProfileCompletionResult>> Complete(
        ProfileCompleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Complete(ProfileCompleteParams, CancellationToken)"/>
    [Obsolete("deprecated")]
    Task<HttpResponse<ApiResponseOfProfileCompletionResult>> Complete(
        string profileID,
        ProfileCompleteParams parameters,
        CancellationToken cancellationToken = default
    );
}
