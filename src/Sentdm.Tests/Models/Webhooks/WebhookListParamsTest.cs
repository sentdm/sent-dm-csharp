using System;
using System.Net.Http;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class WebhookListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new WebhookListParams
        {
            AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedByAgentID = "created_by_agent_id",
            IsActive = true,
            Page = 1,
            PageSize = 1,
            Search = "search",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedAgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedCreatedByAgentID = "created_by_agent_id";
        bool expectedIsActive = true;
        int expectedPage = 1;
        int expectedPageSize = 1;
        string expectedSearch = "search";
        string expectedXProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedAgentID, parameters.AgentID);
        Assert.Equal(expectedCreatedByAgentID, parameters.CreatedByAgentID);
        Assert.Equal(expectedIsActive, parameters.IsActive);
        Assert.Equal(expectedPage, parameters.Page);
        Assert.Equal(expectedPageSize, parameters.PageSize);
        Assert.Equal(expectedSearch, parameters.Search);
        Assert.Equal(expectedXProfileID, parameters.XProfileID);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new WebhookListParams
        {
            AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedByAgentID = "created_by_agent_id",
            IsActive = true,
            Search = "search",
        };

        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new WebhookListParams
        {
            AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedByAgentID = "created_by_agent_id",
            IsActive = true,
            Search = "search",

            // Null should be interpreted as omitted for these properties
            Page = null,
            PageSize = null,
            XProfileID = null,
        };

        Assert.Null(parameters.Page);
        Assert.False(parameters.RawQueryData.ContainsKey("page"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.XProfileID);
        Assert.False(parameters.RawHeaderData.ContainsKey("x-profile-id"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new WebhookListParams
        {
            Page = 1,
            PageSize = 1,
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        Assert.Null(parameters.AgentID);
        Assert.False(parameters.RawQueryData.ContainsKey("agent_id"));
        Assert.Null(parameters.CreatedByAgentID);
        Assert.False(parameters.RawQueryData.ContainsKey("created_by_agent_id"));
        Assert.Null(parameters.IsActive);
        Assert.False(parameters.RawQueryData.ContainsKey("is_active"));
        Assert.Null(parameters.Search);
        Assert.False(parameters.RawQueryData.ContainsKey("search"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new WebhookListParams
        {
            Page = 1,
            PageSize = 1,
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            AgentID = null,
            CreatedByAgentID = null,
            IsActive = null,
            Search = null,
        };

        Assert.Null(parameters.AgentID);
        Assert.True(parameters.RawQueryData.ContainsKey("agent_id"));
        Assert.Null(parameters.CreatedByAgentID);
        Assert.True(parameters.RawQueryData.ContainsKey("created_by_agent_id"));
        Assert.Null(parameters.IsActive);
        Assert.True(parameters.RawQueryData.ContainsKey("is_active"));
        Assert.Null(parameters.Search);
        Assert.True(parameters.RawQueryData.ContainsKey("search"));
    }

    [Fact]
    public void Url_Works()
    {
        WebhookListParams parameters = new()
        {
            AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedByAgentID = "created_by_agent_id",
            IsActive = true,
            Page = 1,
            PageSize = 1,
            Search = "search",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.sent.dm/v3/webhooks?agent_id=182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e&created_by_agent_id=created_by_agent_id&is_active=true&page=1&page_size=1&search=search"
                ),
                url
            )
        );
    }

    [Fact]
    public void AddHeadersToRequest_Works()
    {
        HttpRequestMessage requestMessage = new();
        WebhookListParams parameters = new()
        {
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        parameters.AddHeadersToRequest(requestMessage, new() { ApiKey = "My API Key" });

        Assert.Equal(
            ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            requestMessage.Headers.GetValues("x-profile-id")
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new WebhookListParams
        {
            AgentID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedByAgentID = "created_by_agent_id",
            IsActive = true,
            Page = 1,
            PageSize = 1,
            Search = "search",
            XProfileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        WebhookListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
