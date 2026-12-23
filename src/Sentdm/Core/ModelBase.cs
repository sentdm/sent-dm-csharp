using System.Text.Json;
using Sentdm.Exceptions;
using Markets = Sentdm.Models.Channels.Markets;
using ChannelsRcs = Sentdm.Models.Channels.Rcs;
using ChannelsSms = Sentdm.Models.Channels.Sms;
using Sentdm.Models.Channels.Sms.TenDlc;
using Voice = Sentdm.Models.Channels.Voice;
using ChannelsWhatsapp = Sentdm.Models.Channels.Whatsapp;
using Sentdm.Models.Messages;
using Sentdm.Models.Profiles;
using Campaigns = Sentdm.Models.Profiles.Campaigns;
using Sentdm.Models.SenderProfiles;
using Sentdm.Models.Templates;
using Sentdm.Models.Users;
using Sentdm.Models.Voice.Agents;
using Calls = Sentdm.Models.Voice.Calls;
using Sentdm.Models.Voice.Calls.Participants;
using Sentdm.Models.Webhooks;

namespace Sentdm.Core;

/// <summary>
/// The base class for all API objects with properties.
///
/// <para>API objects such as enums do not inherit from this class.</para>
/// </summary>
public abstract record class ModelBase
{
    protected ModelBase (ModelBase modelBase)
    {
        // Nothing to copy. Just so that subclasses can define copy constructors.
    }

    internal static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Converters = { new FrozenDictionaryConverterFactory(),
        new ApiEnumConverter<string, WebhookSenderProfileConfigEventType>(),
        new ApiEnumConverter<string, EventType>(),
        new ApiEnumConverter<string, WebhookUpdateParamsEventType>(),
        new ApiEnumConverter<string, Role>(),
        new ApiEnumConverter<string, UserUpdateRoleParamsRole>(),
        new ApiEnumConverter<string, Type>(),
        new ApiEnumConverter<string, UnionMember1Type>(),
        new ApiEnumConverter<string, UnionMember2Type>(),
        new ApiEnumConverter<string, UnionMember3Type>(),
        new ApiEnumConverter<string, UnionMember4Type>(),
        new ApiEnumConverter<string, UrlTypeUrlType>(),
        new ApiEnumConverter<string, PropsUnionMember1UrlType>(),
        new ApiEnumConverter<string, UnionMember5Type>(),
        new ApiEnumConverter<string, QuickReplyType>(),
        new ApiEnumConverter<string, TemplateButtonPropsUrlType>(),
        new ApiEnumConverter<string, MediaType>(),
        new ApiEnumConverter<string, TemplateVariableUnionMember0Type>(),
        new ApiEnumConverter<string, TemplateVariableUnionMember1Type>(),
        new ApiEnumConverter<string, TemplateVariableUnionMember2Type>(),
        new ApiEnumConverter<string, VariableType>(),
        new ApiEnumConverter<string, Category>(),
        new ApiEnumConverter<string, TemplateUpdateParamsCategory>(),
        new ApiEnumConverter<string, EntityType>(),
        new ApiEnumConverter<string, BrandRelationship>(),
        new ApiEnumConverter<string, Vertical>(),
        new ApiEnumConverter<string, IdentityStatus>(),
        new ApiEnumConverter<string, Status>(),
        new ApiEnumConverter<string, ProfileEntityType>(),
        new ApiEnumConverter<string, ProfileDetailStatus>(),
        new ApiEnumConverter<string, TcrBrandIdentityStatus>(),
        new ApiEnumConverter<string, TcrBrandRelationship>(),
        new ApiEnumConverter<string, TcrBrandStatus>(),
        new ApiEnumConverter<string, TcrCampaignStatus>(),
        new ApiEnumConverter<string, TcrVertical>(),
        new ApiEnumConverter<string, BillingModel>(),
        new ApiEnumConverter<string, ProfileUpdateParamsBillingModel>(),
        new ApiEnumConverter<string, Campaigns::Status>(),
        new ApiEnumConverter<string, Campaigns::MessagingUseCaseUs>(),
        new ApiEnumConverter<string, AgentUseCase>(),
        new ApiEnumConverter<string, BillingCategory>(),
        new ApiEnumConverter<string, HostingRegion>(),
        new ApiEnumConverter<string, UnionMember1AgentUseCase>(),
        new ApiEnumConverter<string, UnionMember1BillingCategory>(),
        new ApiEnumConverter<string, UnionMember1HostingRegion>(),
        new ApiEnumConverter<string, NumberType>(),
        new ApiEnumConverter<string, ChannelsSms::EntityType>(),
        new ApiEnumConverter<string, ChannelsSms::UseCaseUseCase>(),
        new ApiEnumConverter<string, Notifications>(),
        new ApiEnumConverter<string, SentDmServicesEndpointsCustomerApIv3SenderProfilesRequestsPatchSenderProfileRequestPropertiesNotifications>(),
        new ApiEnumConverter<string, Channel>(),
        new ApiEnumConverter<string, Calls::Direction>(),
        new ApiEnumConverter<string, Calls::Mode>(),
        new ApiEnumConverter<string, Calls::Status>(),
        new ApiEnumConverter<string, Calls::Action>(),
        new ApiEnumConverter<string, Kind>(),
        new ApiEnumConverter<string, UnionMember1Kind>(),
        new ApiEnumConverter<string, SessionType>(),
        new ApiEnumConverter<string, AgentUpdateParamsSessionType>(),
        new ApiEnumConverter<string, Markets::Status>(),
        new ApiEnumConverter<string, Markets::Channel>(),
        new ApiEnumConverter<string, Markets::Type>(),
        new ApiEnumConverter<string, Markets::MarketUpdateParamsChannel>(),
        new ApiEnumConverter<string, Markets::MarketUpdateParamsType>(),
        new ApiEnumConverter<string, Markets::MarketListParamsChannel>(),
        new ApiEnumConverter<string, Markets::MarketAddNumbersParamsChannel>(),
        new ApiEnumConverter<string, Markets::MarketAddNumbersParamsType>(),
        new ApiEnumConverter<string, Markets::MarketListNumbersParamsChannel>(),
        new ApiEnumConverter<string, Markets::MarketListNumbersParamsType>(),
        new ApiEnumConverter<string, Markets::MarketReplaceNumbersParamsChannel>(),
        new ApiEnumConverter<string, Markets::MarketReplaceNumbersParamsType>(),
        new ApiEnumConverter<string, ChannelsSms::NumberType>(),
        new ApiEnumConverter<string, UseCase>(),
        new ApiEnumConverter<string, ChannelsRcs::Status>(),
        new ApiEnumConverter<string, ChannelsRcs::AgentUseCase>(),
        new ApiEnumConverter<string, ChannelsWhatsapp::Status>(),
        new ApiEnumConverter<string, Voice::Status>() },
    };

    internal static readonly JsonSerializerOptions ToStringSerializerOptions = new(SerializerOptions) { WriteIndented = true };

    /// <summary>
/// Validates that all required fields are set and that each field's value is of the expected type.
/// 
/// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
/// 
/// <exception cref="SentInvalidDataException">
/// Thrown when the instance does not pass validation.
/// </exception>
/// </summary>
    public abstract void Validate()
    ;
}