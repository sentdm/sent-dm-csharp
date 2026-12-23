using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Exceptions;

namespace Sentdm.Models.Profiles;

[JsonConverter(typeof(ProfileEntityTypeConverter))]
public enum ProfileEntityType
{
    PrivateProfit, PublicProfit, NonProfit, SoleProprietor, Government
}

sealed class ProfileEntityTypeConverter : JsonConverter<ProfileEntityType>
{
    public override ProfileEntityType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "PRIVATE_PROFIT"=>ProfileEntityType.PrivateProfit,
            "PUBLIC_PROFIT"=>ProfileEntityType.PublicProfit,
            "NON_PROFIT"=>ProfileEntityType.NonProfit,
            "SOLE_PROPRIETOR"=>ProfileEntityType.SoleProprietor,
            "GOVERNMENT"=>ProfileEntityType.Government,
            _ =>(ProfileEntityType)(-1)
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ProfileEntityType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value switch
        {
            ProfileEntityType.PrivateProfit=>"PRIVATE_PROFIT",
            ProfileEntityType.PublicProfit=>"PUBLIC_PROFIT",
            ProfileEntityType.NonProfit=>"NON_PROFIT",
            ProfileEntityType.SoleProprietor=>"SOLE_PROPRIETOR",
            ProfileEntityType.Government=>"GOVERNMENT",
            _ => throw new SentInvalidDataException(string.Format("Invalid value '{0}' in {1}",
            value,
            nameof(value)))
        }, options);
    }
}