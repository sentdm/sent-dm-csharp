using System.Text.Json;
using Sentdm.Exceptions;
using Sentdm.Models.Channels.Markets;
using Sentdm.Models.Channels.Sms.TenDlc;
using Sentdm.Models.Profiles;
using Sentdm.Models.Profiles.Campaigns;
using Sentdm.Models.Templates;
using Rcs = Sentdm.Models.Channels.Rcs;
using Sms = Sentdm.Models.Channels.Sms;
using Voice = Sentdm.Models.Channels.Voice;
using Whatsapp = Sentdm.Models.Channels.Whatsapp;

namespace Sentdm.Core;

/// <summary>
/// The base class for all API objects with properties.
///
/// <para>API objects such as enums do not inherit from this class.</para>
/// </summary>
public abstract record class ModelBase
{
    protected ModelBase(ModelBase modelBase)
    {
        // Nothing to copy. Just so that subclasses can define copy constructors.
    }

    internal static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Converters =
        {
            new FrozenDictionaryConverterFactory(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageStlVersion>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageAuthMethod>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageAuthDelivery>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageButtonType>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageButtonOpen>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageButtonSize>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageCardButtonType>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageCardButtonOpen>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageCardButtonSize>(),
            new ApiEnumConverter<
                string,
                TemplateTemplateDefinitionStlMessageCardLayoutMediaHeight
            >(),
            new ApiEnumConverter<
                string,
                TemplateTemplateDefinitionStlMessageCardLayoutOrientation
            >(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageCardMediaType>(),
            new ApiEnumConverter<
                string,
                TemplateTemplateDefinitionStlMessageCarouselCardButtonType
            >(),
            new ApiEnumConverter<
                string,
                TemplateTemplateDefinitionStlMessageCarouselCardButtonOpen
            >(),
            new ApiEnumConverter<
                string,
                TemplateTemplateDefinitionStlMessageCarouselCardButtonSize
            >(),
            new ApiEnumConverter<
                string,
                TemplateTemplateDefinitionStlMessageCarouselCardMediaType
            >(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageCarouselWidth>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageFormat>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageMediaType>(),
            new ApiEnumConverter<string, TemplateTemplateDefinitionStlMessageTemplateCategory>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageStlVersion>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageAuthMethod>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageAuthDelivery>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageButtonType>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageButtonOpen>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageButtonSize>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCardButtonType>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCardButtonOpen>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCardButtonSize>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCardLayoutMediaHeight>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCardLayoutOrientation>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCardMediaType>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCarouselCardButtonType>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCarouselCardButtonOpen>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCarouselCardButtonSize>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCarouselCardMediaType>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageCarouselWidth>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageFormat>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageMediaType>(),
            new ApiEnumConverter<string, ChannelDefinitionStlMessageTemplateCategory>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageStlVersion>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageAuthMethod>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageAuthDelivery>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageButtonType>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageButtonOpen>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageButtonSize>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCardButtonType>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCardButtonOpen>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCardButtonSize>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCardLayoutMediaHeight>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCardLayoutOrientation>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCardMediaType>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCarouselCardButtonType>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCarouselCardButtonOpen>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCarouselCardButtonSize>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCarouselCardMediaType>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageCarouselWidth>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageFormat>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageMediaType>(),
            new ApiEnumConverter<string, VersionDefinitionStlMessageTemplateCategory>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageStlVersion>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageAuthMethod>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageAuthDelivery>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageButtonType>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageButtonOpen>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageButtonSize>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageCardButtonType>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageCardButtonOpen>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageCardButtonSize>(),
            new ApiEnumConverter<
                string,
                TemplatesListTemplateDefinitionStlMessageCardLayoutMediaHeight
            >(),
            new ApiEnumConverter<
                string,
                TemplatesListTemplateDefinitionStlMessageCardLayoutOrientation
            >(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageCardMediaType>(),
            new ApiEnumConverter<
                string,
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonType
            >(),
            new ApiEnumConverter<
                string,
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonOpen
            >(),
            new ApiEnumConverter<
                string,
                TemplatesListTemplateDefinitionStlMessageCarouselCardButtonSize
            >(),
            new ApiEnumConverter<
                string,
                TemplatesListTemplateDefinitionStlMessageCarouselCardMediaType
            >(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageCarouselWidth>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageFormat>(),
            new ApiEnumConverter<string, TemplatesListTemplateDefinitionStlMessageMediaType>(),
            new ApiEnumConverter<
                string,
                TemplatesListTemplateDefinitionStlMessageTemplateCategory
            >(),
            new ApiEnumConverter<string, StlVersion>(),
            new ApiEnumConverter<string, Method>(),
            new ApiEnumConverter<string, Delivery>(),
            new ApiEnumConverter<string, Type>(),
            new ApiEnumConverter<string, Open>(),
            new ApiEnumConverter<string, Size>(),
            new ApiEnumConverter<string, CardButtonType>(),
            new ApiEnumConverter<string, CardButtonOpen>(),
            new ApiEnumConverter<string, CardButtonSize>(),
            new ApiEnumConverter<string, MediaHeight>(),
            new ApiEnumConverter<string, Orientation>(),
            new ApiEnumConverter<string, MediaType>(),
            new ApiEnumConverter<string, CarouselCardButtonType>(),
            new ApiEnumConverter<string, CarouselCardButtonOpen>(),
            new ApiEnumConverter<string, CarouselCardButtonSize>(),
            new ApiEnumConverter<string, CarouselCardMediaType>(),
            new ApiEnumConverter<string, Width>(),
            new ApiEnumConverter<string, Format>(),
            new ApiEnumConverter<string, StlMessageMediaType>(),
            new ApiEnumConverter<string, Category>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageStlVersion>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageAuthMethod>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageAuthDelivery>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageButtonType>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageButtonOpen>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageButtonSize>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageCardButtonType>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageCardButtonOpen>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageCardButtonSize>(),
            new ApiEnumConverter<
                string,
                TemplateUpdateParamsDefinitionStlMessageCardLayoutMediaHeight
            >(),
            new ApiEnumConverter<
                string,
                TemplateUpdateParamsDefinitionStlMessageCardLayoutOrientation
            >(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageCardMediaType>(),
            new ApiEnumConverter<
                string,
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonType
            >(),
            new ApiEnumConverter<
                string,
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonOpen
            >(),
            new ApiEnumConverter<
                string,
                TemplateUpdateParamsDefinitionStlMessageCarouselCardButtonSize
            >(),
            new ApiEnumConverter<
                string,
                TemplateUpdateParamsDefinitionStlMessageCarouselCardMediaType
            >(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageCarouselWidth>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageFormat>(),
            new ApiEnumConverter<string, TemplateUpdateParamsDefinitionStlMessageMediaType>(),
            new ApiEnumConverter<
                string,
                TemplateUpdateParamsDefinitionStlMessageTemplateCategory
            >(),
            new ApiEnumConverter<string, EntityType>(),
            new ApiEnumConverter<string, TcrBrandIdentityStatus>(),
            new ApiEnumConverter<string, TcrBrandRelationship>(),
            new ApiEnumConverter<string, TcrBrandStatus>(),
            new ApiEnumConverter<string, TcrCampaignStatus>(),
            new ApiEnumConverter<string, TcrVertical>(),
            new ApiEnumConverter<string, MessagingUseCaseUs>(),
            new ApiEnumConverter<string, Sms::EntityType>(),
            new ApiEnumConverter<string, Sms::UseCaseUseCase>(),
            new ApiEnumConverter<string, Status>(),
            new ApiEnumConverter<string, Sms::NumberType>(),
            new ApiEnumConverter<string, UseCase>(),
            new ApiEnumConverter<string, Rcs::Status>(),
            new ApiEnumConverter<string, Rcs::AgentUseCase>(),
            new ApiEnumConverter<string, Whatsapp::Status>(),
            new ApiEnumConverter<string, Voice::Status>(),
        },
    };

    internal static readonly JsonSerializerOptions ToStringSerializerOptions = new(
        SerializerOptions
    )
    {
        WriteIndented = true,
    };

    /// <summary>
    /// Validates that all required fields are set and that each field's value is of the expected type.
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="SentInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public abstract void Validate();
}
