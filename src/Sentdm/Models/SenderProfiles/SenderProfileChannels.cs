using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.SenderProfiles;

/// <summary>
/// The channels the profile sends on. Each is independently the profile's own or
/// absent — none can be inherited, so none carries a mode and presence is the whole
/// of the request.              A profile can send SMS in several markets, but create
/// takes one — the market it starts in. Further markets are added through POST /v3/channels/sms
/// with x-profile-id, and a read returns them all as a list. Create stays singular
/// permanently rather than being a list that accepts one entry: the constraint is
/// in the type, and there is no later widening to break the contract.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SenderProfileChannels, SenderProfileChannelsFromRaw>))]
public sealed record class SenderProfileChannels : JsonModel
{
    /// <summary>
    /// An empty object or an object with only null values defers setup. For a full
    /// application supply every field except hosting_region, billing_category and
    /// opt_in_screenshot_url. Supply nonblank text, a complete official address,
    /// HTTP or HTTPS URLs and at least one sample message.
    /// </summary>
    public SenderProfileRcs? Rcs
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SenderProfileRcs>("rcs");
        }
        init { this._rawData.Set("rcs", value); }
    }

    /// <summary>
    /// One SMS market a profile sends in — a country and a sender type.
    ///      A profile may have several. It is a tenant, not a market: a business
    /// sending to two countries is one customer of yours, and forcing it into two
    /// profiles would give it two API keys, two inboxes and two contact lists for
    /// one business. The platform already assumes many — CustomerChannelProviders
    /// is unique on (customer, channel, iso, number).              No mode: a sender
    /// is the profile's own or it has none. Listing a market is the request for one.
    ///              Also the discriminator for everything else: the compliance catalog
    /// is keyed on (country, number type), and that pair decides which fields brand
    /// accepts and what compliance is asked for.
    /// </summary>
    public SenderProfileSms? Sms
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SenderProfileSms>("sms");
        }
        init { this._rawData.Set("sms", value); }
    }

    /// <summary>
    /// The profile's own WhatsApp Business Account, named by the two identifiers
    /// the organization cannot answer for you.              No mode: a profile's
    /// WABA is its own or it has none. Sharing the organization's would mean sharing
    /// its inbox and its throughput, which makes the two indistinguishable to a recipient
    /// — so inheriting is not offered rather than refused.              Everything
    /// derivable is derived. Whenever this block is present, the solution the account
    /// arrived through, the client business portfolio that owns it, the access token
    /// and that token's expiry are all resolved from the organization by IPartnerSolutionService.ResolveAccountCredentialsAsync
    /// — the first two off the org's shared-account listing, the token minted against
    /// the org's own solution. They were previously asked for and are no longer
    /// accepted: solution_id and owner_business_id are Meta's answer about provenance,
    /// so taking them from the caller let a request assert a partnership Meta disagreed
    /// with, and the listing has to be consulted regardless because it is what proves
    /// the account is one this organization may reach.              No access token,
    /// and there never was one here: it is minted per client business portfolio and
    /// rotates roughly every sixty days, so a pasted value would be stale before
    /// it was useful. Asking a customer to mint a System User token in Meta Business
    /// Manager is skilled work in a console they were never meant to see, and it
    /// would say nothing about which solution the account came from or when it is revoked.
    /// </summary>
    public SenderProfileWhatsapp? Whatsapp
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SenderProfileWhatsapp>("whatsapp");
        }
        init { this._rawData.Set("whatsapp", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Rcs?.Validate();
        this.Sms?.Validate();
        this.Whatsapp?.Validate();
    }

    public SenderProfileChannels() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SenderProfileChannels(SenderProfileChannels senderProfileChannels)
        : base(senderProfileChannels) { }
#pragma warning restore CS8618

    public SenderProfileChannels(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SenderProfileChannels(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SenderProfileChannelsFromRaw.FromRawUnchecked"/>
    public static SenderProfileChannels FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SenderProfileChannelsFromRaw : IFromRawJson<SenderProfileChannels>
{
    /// <inheritdoc/>
    public SenderProfileChannels FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SenderProfileChannels.FromRawUnchecked(rawData);
}
