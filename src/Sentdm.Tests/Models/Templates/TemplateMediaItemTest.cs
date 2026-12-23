using System.Text.Json;
using Sentdm.Core;
using Sentdm.Exceptions;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateMediaItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",MediaType = MediaType.Image,
        };

        string expectedUrl = "https://example.com";
        ApiEnum<string, MediaType> expectedMediaType = MediaType.Image;

        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedMediaType, model.MediaType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",MediaType = MediaType.Image,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMediaItem>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",MediaType = MediaType.Image,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateMediaItem>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedUrl = "https://example.com";
        ApiEnum<string, MediaType> expectedMediaType = MediaType.Image;

        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedMediaType, deserialized.MediaType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",MediaType = MediaType.Image,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",
        };

        Assert.Null(model.MediaType);
        Assert.False(model.RawData.ContainsKey("mediaType"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",

            MediaType = null,
        };

        Assert.Null(model.MediaType);
        Assert.True(model.RawData.ContainsKey("mediaType"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",

            MediaType = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateMediaItem
        {
            Url = "https://example.com",MediaType = MediaType.Image,
        };

        TemplateMediaItem copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MediaTypeTest : TestBase
{
    [Theory][InlineData(MediaType.Image)][InlineData(MediaType.Video)][InlineData(MediaType.Document)][InlineData(MediaType.Contact)]
    public void Validation_Works(MediaType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MediaType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MediaType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<SentInvalidDataException>(() => value.Validate());
    }

    [Theory][InlineData(MediaType.Image)][InlineData(MediaType.Video)][InlineData(MediaType.Document)][InlineData(MediaType.Contact)]
    public void SerializationRoundtrip_Works(MediaType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, MediaType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MediaType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, MediaType>>(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, MediaType>>(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}