using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Profiles;

[JsonConverter(typeof(JsonModelConverter<ProfilePaymentDetails, ProfilePaymentDetailsFromRaw>))]
public sealed record class ProfilePaymentDetails : JsonModel
{
    /// <summary>
    /// Card number (digits only, 13–19 characters)
    /// </summary>
    public required string CardNumber {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "card_number"
            );
        }
        init { this._rawData.Set("card_number", value); }
    }

    /// <summary>
    /// Card security code (3–4 digits)
    /// </summary>
    public required string Cvc {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "cvc"
            );
        }
        init { this._rawData.Set("cvc", value); }
    }

    /// <summary>
    /// Card expiry date in MM/YY format (e.g. "09/27")
    /// </summary>
    public required string Expiry {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "expiry"
            );
        }
        init { this._rawData.Set("expiry", value); }
    }

    /// <summary>
    /// Billing ZIP / postal code associated with the card
    /// </summary>
    public required string ZipCode {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>(
                "zip_code"
            );
        }
        init { this._rawData.Set("zip_code", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CardNumber;
        _ = this.Cvc;
        _ = this.Expiry;
        _ = this.ZipCode;
    }

    public ProfilePaymentDetails ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProfilePaymentDetails (
        ProfilePaymentDetails profilePaymentDetails
    ) : base(profilePaymentDetails)
    {  }
    #pragma warning restore CS8618

    public ProfilePaymentDetails (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    ProfilePaymentDetails (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="ProfilePaymentDetailsFromRaw.FromRawUnchecked"/>
    public static ProfilePaymentDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class ProfilePaymentDetailsFromRaw : IFromRawJson<ProfilePaymentDetails>
{
    /// <inheritdoc/>
    public ProfilePaymentDetails FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>ProfilePaymentDetails.FromRawUnchecked(rawData);
}