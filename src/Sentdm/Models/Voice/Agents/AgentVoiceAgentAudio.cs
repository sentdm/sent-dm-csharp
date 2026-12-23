using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sentdm.Core;

namespace Sentdm.Models.Voice.Agents;

[JsonConverter(typeof(JsonModelConverter<AgentVoiceAgentAudio, AgentVoiceAgentAudioFromRaw>))]
public sealed record class AgentVoiceAgentAudio : JsonModel
{
    public int? SampleRate {
        get {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>(
                "sample_rate"
            );
        }
        init {
            if (value == null) {
                return;
            }

            this._rawData.Set("sample_rate", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    { _ = this.SampleRate; }

    public AgentVoiceAgentAudio ()
    {  }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    public AgentVoiceAgentAudio (
        AgentVoiceAgentAudio agentVoiceAgentAudio
    ) : base(agentVoiceAgentAudio)
    {  }
    #pragma warning restore CS8618

    public AgentVoiceAgentAudio (
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { this._rawData = new(rawData); }

    #pragma warning disable CS8618
    [SetsRequiredMembers]
    AgentVoiceAgentAudio (FrozenDictionary<string, JsonElement> rawData)
    { this._rawData = new(rawData); }
    #pragma warning restore CS8618

    /// <inheritdoc cref="AgentVoiceAgentAudioFromRaw.FromRawUnchecked"/>
    public static AgentVoiceAgentAudio FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    { return new(FrozenDictionary.ToFrozenDictionary(rawData)); }
}

class AgentVoiceAgentAudioFromRaw : IFromRawJson<AgentVoiceAgentAudio>
{
    /// <inheritdoc/>
    public AgentVoiceAgentAudio FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    =>AgentVoiceAgentAudio.FromRawUnchecked(rawData);
}