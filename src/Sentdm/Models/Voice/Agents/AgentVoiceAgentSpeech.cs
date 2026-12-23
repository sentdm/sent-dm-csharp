using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Voice.Agents;

[JsonConverter(typeof(JsonModelConverter<AgentVoiceAgentSpeech, AgentVoiceAgentSpeechFromRaw>))]
public sealed record class AgentVoiceAgentSpeech : JsonModel
{
    public string? Language {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "language"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("language", value);
        }
    }

    public string? Setting {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "setting"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("setting", value);
        }
    }

    public string? Voice {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>(
                "voice"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("voice", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Language;
        _ = this.Setting;
        _ = this.Voice;
    }

    public AgentVoiceAgentSpeech ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public AgentVoiceAgentSpeech (
        AgentVoiceAgentSpeech agentVoiceAgentSpeech
    ) : base(agentVoiceAgentSpeech)
    {  }
    #pragma warning restore CS8618

    public AgentVoiceAgentSpeech (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    AgentVoiceAgentSpeech (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="AgentVoiceAgentSpeechFromRaw.FromRawUnchecked"/>
    public static AgentVoiceAgentSpeech FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class AgentVoiceAgentSpeechFromRaw : IFromRawJson<AgentVoiceAgentSpeech>
{
    /// <inheritdoc/>
    public AgentVoiceAgentSpeech FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>AgentVoiceAgentSpeech.FromRawUnchecked(rawData);
}