using System;
using System.Threading;
using System.Threading.Tasks;
using Sentdm.Core;
using Sentdm.Models.Users;

namespace Sentdm.Services;

/// <summary>
/// The people who can sign in to your organization, and what each may do.
///
/// <para>Users are dashboard access and nothing else — they do not send, and removing
/// one does not affect traffic. An API key is not a user: it belongs to the organization
/// or to a sender profile, so revoking a person's access leaves your integration running.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IUserServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUserService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Retrieves detailed information about a specific user in an organization or
    /// profile. Any account role can read a member. The owner entry in the list uses
    /// the account ID and has no membership record here.
    /// </summary>
    Task<ApiResponseOfUser> Retrieve(
        UserRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(UserRetrieveParams, CancellationToken)"/>
    Task<ApiResponseOfUser> Retrieve(
        string userID,
        UserRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists users of the selected account, including pending invitations. Any account
    /// role can read the list. The first entry represents the owner and uses the
    /// account ID. It cannot be managed through the individual user routes.
    /// </summary>
    Task<ApiResponseOfUsersList> List(
        UserListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends an invitation to a user to join the organization or profile with a
    /// specific role. Requires an owner, an admin or an admin API key. A successful
    /// response records the invitation; email delivery is asynchronous. Tokens expire
    /// after 7 days. Reinviting a pending member replaces the token and updates the
    /// role, keeping the original ID and creation time. An email that is already an
    /// active member is refused with 409, and their role is changed with PATCH
    /// /v3/users/{userId}.
    /// </summary>
    Task<ApiResponseOfUser> Invite(
        UserInviteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Removes a user's access to an organization or profile. Requires admin role: a
    /// signed-in admin, or an API key issued with the admin role. You cannot remove
    /// yourself or remove the last admin.
    /// </summary>
    Task Remove(UserRemoveParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Remove(UserRemoveParams, CancellationToken)"/>
    Task Remove(
        string userID,
        UserRemoveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Updates a user's role in the organization or profile. Requires admin role: a
    /// signed-in admin, or an API key issued with the admin role. You cannot change
    /// your own role or demote the last admin.
    /// </summary>
    Task<ApiResponseOfUser> UpdateRole(
        UserUpdateRoleParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateRole(UserUpdateRoleParams, CancellationToken)"/>
    Task<ApiResponseOfUser> UpdateRole(
        string userID,
        UserUpdateRoleParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IUserService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IUserServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUserServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/users/{userId}</c>, but is otherwise the
    /// same as <see cref="IUserService.Retrieve(UserRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseOfUser>> Retrieve(
        UserRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(UserRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<ApiResponseOfUser>> Retrieve(
        string userID,
        UserRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /v3/users</c>, but is otherwise the
    /// same as <see cref="IUserService.List(UserListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseOfUsersList>> List(
        UserListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /v3/users</c>, but is otherwise the
    /// same as <see cref="IUserService.Invite(UserInviteParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseOfUser>> Invite(
        UserInviteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /v3/users/{userId}</c>, but is otherwise the
    /// same as <see cref="IUserService.Remove(UserRemoveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Remove(
        UserRemoveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Remove(UserRemoveParams, CancellationToken)"/>
    Task<HttpResponse> Remove(
        string userID,
        UserRemoveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /v3/users/{userId}</c>, but is otherwise the
    /// same as <see cref="IUserService.UpdateRole(UserUpdateRoleParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ApiResponseOfUser>> UpdateRole(
        UserUpdateRoleParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateRole(UserUpdateRoleParams, CancellationToken)"/>
    Task<HttpResponse<ApiResponseOfUser>> UpdateRole(
        string userID,
        UserUpdateRoleParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
