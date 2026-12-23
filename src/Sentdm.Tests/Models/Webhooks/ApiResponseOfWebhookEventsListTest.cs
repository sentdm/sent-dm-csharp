using System;
using System.Collections.Generic;
using System.Text.Json;
using Sentdm.Core;
using Sentdm.Models.Webhooks;

namespace Sentdm.Tests.Models.Webhooks;

public class ApiResponseOfWebhookEventsListTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        ApiResponseOfWebhookEventsListData expectedData = new WebhookEventsList(

        )
        {
            Events =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DeliveryAttempts = 0,
                    DeliveryStatus = "delivery_status",
                    ErrorMessage = "error_message",
                    EventData = new MessageEvent()
                    {
                        Event = "event",
                        Field = "field",
                        Payload = new WebhookMessageEventPayload()
                        {
                            MessageStatus = "message_status",
                            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            AgentID = "agent_id",
                            Body = "body",
                            Channel = "channel",
                            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            Currency = "currency",
                            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            OutboundNumber = "outbound_number",
                            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            Price = 0,
                            Reason = "reason",
                            ReasonCode = "reason_code",
                            ScheduleReason = "schedule_reason",
                            ScheduledAt = "scheduled_at",
                            Segments = 0,
                            SentAgentID = "sent_agent_id",
                            SentInstanceID = "sent_instance_id",
                            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            TemplateName = "template_name",
                            UpdatedAt = "updated_at",
                        },
                        RequestID = "request_id",
                        Timestamp = "timestamp",
                    },
                    EventType = "event_type",
                    HttpStatusCode = 0,
                    ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ResponseBody = "response_body",
                },
            ],
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
        };
        ApiResponseOfWebhookEventsListError expectedError = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        bool expectedSuccess = true;

        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedError, model.Error);
        Assert.Equal(expectedMeta, model.Meta);
        Assert.Equal(expectedSuccess, model.Success);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhookEventsList>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhookEventsList>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        ApiResponseOfWebhookEventsListData expectedData = new WebhookEventsList(

        )
        {
            Events =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DeliveryAttempts = 0,
                    DeliveryStatus = "delivery_status",
                    ErrorMessage = "error_message",
                    EventData = new MessageEvent()
                    {
                        Event = "event",
                        Field = "field",
                        Payload = new WebhookMessageEventPayload()
                        {
                            MessageStatus = "message_status",
                            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            AgentID = "agent_id",
                            Body = "body",
                            Channel = "channel",
                            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            Currency = "currency",
                            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            OutboundNumber = "outbound_number",
                            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            Price = 0,
                            Reason = "reason",
                            ReasonCode = "reason_code",
                            ScheduleReason = "schedule_reason",
                            ScheduledAt = "scheduled_at",
                            Segments = 0,
                            SentAgentID = "sent_agent_id",
                            SentInstanceID = "sent_instance_id",
                            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            TemplateName = "template_name",
                            UpdatedAt = "updated_at",
                        },
                        RequestID = "request_id",
                        Timestamp = "timestamp",
                    },
                    EventType = "event_type",
                    HttpStatusCode = 0,
                    ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ResponseBody = "response_body",
                },
            ],
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
        };
        ApiResponseOfWebhookEventsListError expectedError = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        ApiMeta expectedMeta = new()
        {
            RequestID = "request_id",
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = "version",
        };
        bool expectedSuccess = true;

        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedError, deserialized.Error);
        Assert.Equal(expectedMeta, deserialized.Meta);
        Assert.Equal(expectedSuccess, deserialized.Success);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,Success = null,
        };

        Assert.Null(model.Meta);
        Assert.False(model.RawData.ContainsKey("meta"));Assert.Null(model.Success);
        Assert.False(model.RawData.ContainsKey("success"));

    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },

            // Null should be interpreted as omitted for these properties
            Meta = null,Success = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        Assert.Null(model.Data);
        Assert.False(model.RawData.ContainsKey("data"));Assert.Null(model.Error);
        Assert.False(model.RawData.ContainsKey("error"));

    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,

            Data = null,Error = null,
        };

        Assert.Null(model.Data);
        Assert.True(model.RawData.ContainsKey("data"));Assert.Null(model.Error);
        Assert.True(model.RawData.ContainsKey("error"));

    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,

            Data = null,Error = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ApiResponseOfWebhookEventsList
        {
            Data = new WebhookEventsList()
            {
                Events =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DeliveryAttempts = 0,
                        DeliveryStatus = "delivery_status",
                        ErrorMessage = "error_message",
                        EventData = new MessageEvent()
                        {
                            Event = "event",
                            Field = "field",
                            Payload = new WebhookMessageEventPayload()
                            {
                                MessageStatus = "message_status",
                                AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                AgentID = "agent_id",
                                Body = "body",
                                Channel = "channel",
                                ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Currency = "currency",
                                MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                OutboundNumber = "outbound_number",
                                ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                Price = 0,
                                Reason = "reason",
                                ReasonCode = "reason_code",
                                ScheduleReason = "schedule_reason",
                                ScheduledAt = "scheduled_at",
                                Segments = 0,
                                SentAgentID = "sent_agent_id",
                                SentInstanceID = "sent_instance_id",
                                TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                                TemplateName = "template_name",
                                UpdatedAt = "updated_at",
                            },
                            RequestID = "request_id",
                            Timestamp = "timestamp",
                        },
                        EventType = "event_type",
                        HttpStatusCode = 0,
                        ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ResponseBody = "response_body",
                    },
                ],
                Pagination = new()
                {
                    Cursors = new PaginationCursors()
                    {
                        After = "after",
                        Before = "before",
                    },
                    HasMore = true,
                    Page = 0,
                    PageSize = 0,
                    TotalCount = 0,
                    TotalPages = 0,
                },
            },Error = new ErrorDetail()
            {
                Code = "code",
                Details = new Dictionary<string, IReadOnlyList<string>>()
                {
                    { "foo",
                    [
                        "string"
                    ] },
                },
                DocUrl = "doc_url",
                Message = "message",
            },Meta = new()
            {
                RequestID = "request_id",
                Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Version = "version",
            },Success = true,
        };

        ApiResponseOfWebhookEventsList copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ApiResponseOfWebhookEventsListDataTest : TestBase
{
    [Fact]
    public void WebhookEventsListValidationWorks()
    {
        ApiResponseOfWebhookEventsListData value = new WebhookEventsList()
        {
            Events =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DeliveryAttempts = 0,
                    DeliveryStatus = "delivery_status",
                    ErrorMessage = "error_message",
                    EventData = new MessageEvent()
                    {
                        Event = "event",
                        Field = "field",
                        Payload = new WebhookMessageEventPayload()
                        {
                            MessageStatus = "message_status",
                            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            AgentID = "agent_id",
                            Body = "body",
                            Channel = "channel",
                            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            Currency = "currency",
                            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            OutboundNumber = "outbound_number",
                            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            Price = 0,
                            Reason = "reason",
                            ReasonCode = "reason_code",
                            ScheduleReason = "schedule_reason",
                            ScheduledAt = "scheduled_at",
                            Segments = 0,
                            SentAgentID = "sent_agent_id",
                            SentInstanceID = "sent_instance_id",
                            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            TemplateName = "template_name",
                            UpdatedAt = "updated_at",
                        },
                        RequestID = "request_id",
                        Timestamp = "timestamp",
                    },
                    EventType = "event_type",
                    HttpStatusCode = 0,
                    ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ResponseBody = "response_body",
                },
            ],
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ApiResponseOfWebhookEventsListData value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void WebhookEventsListSerializationRoundtripWorks()
    {
        ApiResponseOfWebhookEventsListData value = new WebhookEventsList()
        {
            Events =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DeliveryAttempts = 0,
                    DeliveryStatus = "delivery_status",
                    ErrorMessage = "error_message",
                    EventData = new MessageEvent()
                    {
                        Event = "event",
                        Field = "field",
                        Payload = new WebhookMessageEventPayload()
                        {
                            MessageStatus = "message_status",
                            AccountID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            AgentID = "agent_id",
                            Body = "body",
                            Channel = "channel",
                            ChargeID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            Currency = "currency",
                            MessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            OutboundNumber = "outbound_number",
                            ParentMessageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            Price = 0,
                            Reason = "reason",
                            ReasonCode = "reason_code",
                            ScheduleReason = "schedule_reason",
                            ScheduledAt = "scheduled_at",
                            Segments = 0,
                            SentAgentID = "sent_agent_id",
                            SentInstanceID = "sent_instance_id",
                            TemplateID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                            TemplateName = "template_name",
                            UpdatedAt = "updated_at",
                        },
                        RequestID = "request_id",
                        Timestamp = "timestamp",
                    },
                    EventType = "event_type",
                    HttpStatusCode = 0,
                    ProcessingCompletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProcessingStartedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ResponseBody = "response_body",
                },
            ],
            Pagination = new()
            {
                Cursors = new PaginationCursors()
                {
                    After = "after",
                    Before = "before",
                },
                HasMore = true,
                Page = 0,
                PageSize = 0,
                TotalCount = 0,
                TotalPages = 0,
            },
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhookEventsListData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ApiResponseOfWebhookEventsListData value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhookEventsListData>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ApiResponseOfWebhookEventsListErrorTest : TestBase
{
    [Fact]
    public void DetailValidationWorks()
    {
        ApiResponseOfWebhookEventsListError value = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        value.Validate();
    }

    [Fact]
    public void JsonElementValidationWorks()
    {
        ApiResponseOfWebhookEventsListError value = JsonSerializer.Deserialize<JsonElement>("{}");
        value.Validate();
    }

    [Fact]
    public void DetailSerializationRoundtripWorks()
    {
        ApiResponseOfWebhookEventsListError value = new ErrorDetail()
        {
            Code = "code",
            Details = new Dictionary<string, IReadOnlyList<string>>()
            {
                { "foo",
                [
                    "string"
                ] },
            },
            DocUrl = "doc_url",
            Message = "message",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhookEventsListError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void JsonElementSerializationRoundtripWorks()
    {
        ApiResponseOfWebhookEventsListError value = JsonSerializer.Deserialize<JsonElement>("{}");
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiResponseOfWebhookEventsListError>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}