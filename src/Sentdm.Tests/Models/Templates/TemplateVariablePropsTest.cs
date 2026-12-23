using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Templates;

namespace Sentdm.Tests.Models.Templates;

public class TemplateVariablePropsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",MediaType = "x",Regex = "regex",Sample = "x",ShortUrl = "shortUrl",Url = "x",VariableType = "x",
        };

        string expectedAlt = "alt";
        string expectedMediaType = "x";
        string expectedRegex = "regex";
        string expectedSample = "x";
        string expectedShortUrl = "shortUrl";
        string expectedUrl = "x";
        string expectedVariableType = "x";

        Assert.Equal(expectedAlt, model.Alt);
        Assert.Equal(expectedMediaType, model.MediaType);
        Assert.Equal(expectedRegex, model.Regex);
        Assert.Equal(expectedSample, model.Sample);
        Assert.Equal(expectedShortUrl, model.ShortUrl);
        Assert.Equal(expectedUrl, model.Url);
        Assert.Equal(expectedVariableType, model.VariableType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",MediaType = "x",Regex = "regex",Sample = "x",ShortUrl = "shortUrl",Url = "x",VariableType = "x",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariableProps>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",MediaType = "x",Regex = "regex",Sample = "x",ShortUrl = "shortUrl",Url = "x",VariableType = "x",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TemplateVariableProps>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedAlt = "alt";
        string expectedMediaType = "x";
        string expectedRegex = "regex";
        string expectedSample = "x";
        string expectedShortUrl = "shortUrl";
        string expectedUrl = "x";
        string expectedVariableType = "x";

        Assert.Equal(expectedAlt, deserialized.Alt);
        Assert.Equal(expectedMediaType, deserialized.MediaType);
        Assert.Equal(expectedRegex, deserialized.Regex);
        Assert.Equal(expectedSample, deserialized.Sample);
        Assert.Equal(expectedShortUrl, deserialized.ShortUrl);
        Assert.Equal(expectedUrl, deserialized.Url);
        Assert.Equal(expectedVariableType, deserialized.VariableType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",MediaType = "x",Regex = "regex",Sample = "x",ShortUrl = "shortUrl",Url = "x",VariableType = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",Regex = "regex",ShortUrl = "shortUrl",
        };

        Assert.Null(model.MediaType);
        Assert.False(model.RawData.ContainsKey("mediaType"));Assert.Null(model.Sample);
        Assert.False(model.RawData.ContainsKey("sample"));Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));Assert.Null(model.VariableType);
        Assert.False(model.RawData.ContainsKey("variableType"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",Regex = "regex",ShortUrl = "shortUrl",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",Regex = "regex",ShortUrl = "shortUrl",

            // Null should be interpreted as omitted for these properties
            MediaType = null,Sample = null,Url = null,VariableType = null,
        };

        Assert.Null(model.MediaType);
        Assert.False(model.RawData.ContainsKey("mediaType"));Assert.Null(model.Sample);
        Assert.False(model.RawData.ContainsKey("sample"));Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));Assert.Null(model.VariableType);
        Assert.False(model.RawData.ContainsKey("variableType"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",Regex = "regex",ShortUrl = "shortUrl",

            // Null should be interpreted as omitted for these properties
            MediaType = null,Sample = null,Url = null,VariableType = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TemplateVariableProps
        {
            MediaType = "x",Sample = "x",Url = "x",VariableType = "x",
        };

        Assert.Null(model.Alt);
        Assert.False(model.RawData.ContainsKey("alt"));Assert.Null(model.Regex);
        Assert.False(model.RawData.ContainsKey("regex"));Assert.Null(model.ShortUrl);
        Assert.False(model.RawData.ContainsKey("shortUrl"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TemplateVariableProps
        {
            MediaType = "x",Sample = "x",Url = "x",VariableType = "x",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TemplateVariableProps
        {
            MediaType = "x",Sample = "x",Url = "x",VariableType = "x",

            Alt = null,Regex = null,ShortUrl = null,
        };

        Assert.Null(model.Alt);
        Assert.True(model.RawData.ContainsKey("alt"));Assert.Null(model.Regex);
        Assert.True(model.RawData.ContainsKey("regex"));Assert.Null(model.ShortUrl);
        Assert.True(model.RawData.ContainsKey("shortUrl"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TemplateVariableProps
        {
            MediaType = "x",Sample = "x",Url = "x",VariableType = "x",

            Alt = null,Regex = null,ShortUrl = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TemplateVariableProps
        {
            Alt = "alt",MediaType = "x",Regex = "regex",Sample = "x",ShortUrl = "shortUrl",Url = "x",VariableType = "x",
        };

        TemplateVariableProps copied = new(model);

        Assert.Equal(model, copied);
    }
}