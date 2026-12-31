using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Sentdm.Core;

namespace Sentdm.Models.Templates;

/// <summary>
/// Creates a new message template with header, body, footer, and buttons. The template
/// can be submitted for review immediately or saved as draft for later submission.
/// `name` is optional: when omitted or blank, a name is generated from the template's
/// content. It can be changed afterwards with `PUT /v3/templates/{id}`. `definition`
/// is either a legacy definition or an STL document (an object with `stlVersion`,
/// see stl.schema.json). An STL template left without `name` or `language` (or with
/// `language` set to `AUTO`) gets them from its text, and one left without `category`
/// gets one too; its optional `channel_definitions` gives channels STL documents
/// of their own (for example `sms`), and `submit_for_review` submits it. It answers
/// `content_format: content` with the STL under `pending` until a version is approved.
/// An STL template's `language` can be changed with `PUT /v3/templates/{id}`; WhatsApp
/// takes it with the next version submitted. An STL document that is not valid answers
/// 400 VALIDATION_001 with `details` keyed by the path inside it (for example `definition.buttons.0.url`,
/// or `channel_definitions.sms.body` for a channel's own). `created_by_agent_id`
/// in the answer is read-only and not a request field: Sent sets it to the deployed
/// agent whose conversation creates the template (or to the agent the Composer is
/// building), and to null for anyone else. It is a label, not a limit: every agent
/// of the account can see and use every template.
///
/// <para>To create an auto-reply, the fixed answer to a keyword a contact sends,
/// set `auto_reply_action` and give `auto_reply_keywords`. A template created without
/// `auto_reply_action` is an ordinary one: it never answers a keyword, whatever its
/// name or text says, and cannot be turned into an auto-reply afterwards. An auto-reply
/// takes a legacy `definition` only (for example `{"body": {"multiChannel": {"type":
/// "text", "template": "We are open 9 to 5."}}}`), its text cannot use variables,
/// and it is reviewed by Sent on every channel once submitted and answers only when
/// approved. Left without `name` it is called `Auto-Reply (ACTION)`, for example
/// `Auto-Reply (HELP)`, and left without `category` it is `UTILITY`. The advice
/// below to write templates as STL is not for auto-replies yet.</para>
///
/// <para>Legacy definitions are deprecated and stop being accepted on 1 March 2027;
/// write templates as STL (an object with `stlVersion`). A request whose `definition`
/// is a legacy one is answered with the headers `Deprecation: true` and `Link: &lt;https://sent.dm/stl/1.0/stl.schema.json&gt;; rel="successor-version"`.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class TemplateCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// Create this template automatically on every sender profile of the organization,
    /// now and in future (default: false). Accepted only from an organization that
    /// has been enabled for it, and only at creation — it cannot be changed afterwards.
    /// </summary>
    public bool? AutoCreateForSp
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("auto_create_for_sp");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("auto_create_for_sp", value);
        }
    }

    /// <summary>
    /// Makes this template an auto-reply: the category of keyword it answers. `OPT_OUT`
    /// (STOP), `OPT_IN` (START), `HELP`, or `OTHER` for keywords of your own. Leave
    /// it out for an ordinary template, which never answers a keyword. Set at creation
    /// only. An auto-reply is written as a legacy `definition`, not an STL document,
    /// and its text cannot use variables: a keyword supplies no values.
    /// </summary>
    public string? AutoReplyAction
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("auto_reply_action");
        }
        init { this._rawBodyData.Set("auto_reply_action", value); }
    }

    /// <summary>
    /// Where the auto-reply applies: `sms`, `whatsapp` or `rcs`. Left out, it answers
    /// on the whole account. Set at creation only. Only with `auto_reply_action`.
    /// </summary>
    public string? AutoReplyChannel
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("auto_reply_channel");
        }
        init { this._rawBodyData.Set("auto_reply_channel", value); }
    }

    /// <summary>
    /// The words that trigger the auto-reply (for example `["HOURS", "OPEN"]`),
    /// matched on the whole message in any case. Required unless `auto_reply_channel`
    /// is given with `OPT_OUT`, `OPT_IN` or `HELP`, which then default to their standard
    /// words. On the whole account those standard words belong to Sent's default
    /// replies, which are added first when the account has none yet: edit the default
    /// with `PUT /v3/templates/{id}` to change what it says, or give words of your
    /// own here. Letters, digits, spaces, hyphens and underscores, up to 50 characters
    /// each and 500 together. Only with `auto_reply_action`.
    /// </summary>
    public IReadOnlyList<string>? AutoReplyKeywords
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<string>>(
                "auto_reply_keywords"
            );
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<string>?>(
                "auto_reply_keywords",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Narrows an `sms` auto-reply to one type of number: `SHORT_CODE`, `SHORT_CODE_SHARED`,
    /// `TOLL_FREE`, `TEN_DLC`, `LOCAL`, `NATIONAL` or `MOBILE`. Only with `auto_reply_channel` `sms`.
    /// </summary>
    public string? AutoReplyNumberType
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("auto_reply_number_type");
        }
        init { this._rawBodyData.Set("auto_reply_number_type", value); }
    }

    /// <summary>
    /// Narrows an `sms` auto-reply to one number or short code the account holds
    /// (for example `+15550100200`). Only with `auto_reply_channel` `sms`.
    /// </summary>
    public string? AutoReplySender
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("auto_reply_sender");
        }
        init { this._rawBodyData.Set("auto_reply_sender", value); }
    }

    /// <summary>
    /// Template category: MARKETING, UTILITY, AUTHENTICATION (optional, auto-detected
    /// if not provided; an auto-reply is UTILITY) When nonblank, use MARKETING,
    /// UTILITY or AUTHENTICATION.
    /// </summary>
    public string? Category
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("category");
        }
        init { this._rawBodyData.Set("category", value); }
    }

    /// <summary>
    /// STL documents of channels that send content of their own instead of definition,
    /// by channel name (for example sms). Only with an STL definition; a null value
    /// gives that channel nothing of its own.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement?>? ChannelDefinitions
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, JsonElement?>>(
                "channel_definitions"
            );
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, JsonElement?>?>(
                "channel_definitions",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Reserved after trimming, ignoring case: from-org-template, from-inherited-template,
    /// from-agent and from-mcp.
    /// </summary>
    public string? CreationSource
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("creation_source");
        }
        init { this._rawBodyData.Set("creation_source", value); }
    }

    /// <summary>
    /// What a template sends: a legacy definition, or an STL document (an object
    /// with `stlVersion`).
    /// </summary>
    public AnyTemplateDefinition? Definition
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<AnyTemplateDefinition>("definition");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("definition", value);
        }
    }

    /// <summary>
    /// Template language code (e.g., en_US) (optional, auto-detected if not provided)
    /// </summary>
    public string? Language
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("language");
        }
        init { this._rawBodyData.Set("language", value); }
    }

    /// <summary>
    /// Template display name (optional). When omitted or blank, a name is generated
    /// from the template's content, and an auto-reply is called `Auto-Reply (ACTION)`,
    /// for example `Auto-Reply (HELP)`. It can be changed afterwards with PUT /v3/templates/{id}.
    /// Up to 255 characters after trimming.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("name");
        }
        init { this._rawBodyData.Set("name", value); }
    }

    /// <summary>
    /// Set to true to simulate this change. Validation can read live data. Rate limits
    /// and replay handling still apply.
    /// </summary>
    public bool? Sandbox
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("sandbox");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("sandbox", value);
        }
    }

    /// <summary>
    /// Whether to submit the template for review after creation (default: false)
    /// </summary>
    public bool? SubmitForReview
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("submit_for_review");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set("submit_for_review", value);
        }
    }

    public string? IdempotencyKey
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("Idempotency-Key");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawHeaderData.Set("Idempotency-Key", value);
        }
    }

    public string? XProfileID
    {
        get
        {
            this._rawHeaderData.Freeze();
            return this._rawHeaderData.GetNullableClass<string>("x-profile-id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawHeaderData.Set("x-profile-id", value);
        }
    }

    public TemplateCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TemplateCreateParams(TemplateCreateParams templateCreateParams)
        : base(templateCreateParams)
    {
        this._rawBodyData = new(templateCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public TemplateCreateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TemplateCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static TemplateCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(TemplateCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/v3/templates")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
