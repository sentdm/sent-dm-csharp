using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Profiles;

/// <summary>
/// Billing contact info returned in profile responses
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ProfileBillingContact, ProfileBillingContactFromRaw>))]
public sealed record class ProfileBillingContact : JsonModel
{
    public string? Address {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "address"
            );
        }
        init { this._rawData.Set("address", value); }
    }

    public string? Email {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "email"
            );
        }
        init { this._rawData.Set("email", value); }
    }

    public string? Name {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "name"
            );
        }
        init { this._rawData.Set("name", value); }
    }

    public string? Phone {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "phone"
            );
        }
        init { this._rawData.Set("phone", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Address;
        _ = this.Email;
        _ = this.Name;
        _ = this.Phone;
    }

    public ProfileBillingContact ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProfileBillingContact (
        ProfileBillingContact profileBillingContact
    ) : base(profileBillingContact)
    {  }
    #pragma warning restore CS8618

    public ProfileBillingContact (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    ProfileBillingContact (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="ProfileBillingContactFromRaw.FromRawUnchecked"/>
    public static ProfileBillingContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class ProfileBillingContactFromRaw : IFromRawJson<ProfileBillingContact>
{
    /// <inheritdoc/>
    public ProfileBillingContact FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>ProfileBillingContact.FromRawUnchecked(rawData);
}