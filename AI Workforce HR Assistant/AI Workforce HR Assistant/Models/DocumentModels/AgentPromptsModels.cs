using AI_Workforce_HR_Assistant.Models.DocumentModels;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using static AI_Workforce_HR_Assistant.Application_Layer.Enums.Statuses;

public class LLMConfigFile
{
    public string Id { get; set; } = default!;
    public string? FileId { get; set; } = default!;
    public string? FileType { get; set; } = "LLMConfig";
    public string FileName { get; set; } = default!;
    public string ProjectId { get; set; } = default!;
    public bool LLMConfigFileActive { get; set; } = default!;
    public LLMConfigPrompts Prompts { get; set; } = new();
    public AccessControl? AccessControl { get; set; } = new();
    public CreatedByInfo? CreatedBy { get; set; } = new();
    public MetadataInfo Metadata { get; set; } = new();
}

public class PromptDetail
{
    public string? Id { get; set; }
    public int Version { get; set; } = 1!;
    public bool IsDefault { get; set; } = false;
    public string Topic { get; set; } = default!;
    public string SystemRole { get; set; } = default!;
    public string UserRole { get; set; } = default!;
    public MetadataInfo Metadata { get; set; } = new();
    public AgentStatus Status { get; set; } = AgentStatus.Inactive;
}


public class LLMConfigPrompts
{
    public PromptDetail Agent1Prompt { get; set; } = new();
    public PromptDetail Agent2Prompt { get; set; } = new();
    public PromptDetail Agent3Prompt { get; set; } = new();
    public PromptDetail Agent4Prompt { get; set; } = new();
}

public class AccessControl
{
    public List<string> AllowedRoles { get; set; } = new();
}

public enum AgentType {
    [EnumMember(Value = "agent_1")]
    Agent1,
    [EnumMember(Value = "agent_2")]
    Agent2,
    [EnumMember(Value = "agent_3")]
    Agent3,
    [EnumMember(Value = "agent_4")]
    Agent4,
    [EnumMember(Value = "agent_5")]
    Agent5,
    [EnumMember(Value = "agent_6")]
    Agent6,
    [EnumMember(Value = "agent_7")]
    Agent7,
}

public class NewAgentPrompt
{
    public string? AgentId { get; set; }
    public required string UserRole { get; set; }
    public required string SystemRole { get; set; }
}

public class NewSystemAgent
{
    public required string Name { get; set; }
    public required string Topic { get; set; }
    public required AgentType Type { get; set; }
    public required NewAgentPrompt Prompts { get; set; }
}

public class AgentPrompt
{
    public required string Id { get; set; }
    public required string Version { get; set; }
    public required string UserRole { get; set; }
    public required string SystemRole { get; set; }
    public required AgentStatus Status { get; set; }
    public MetadataInfo Metadata { get; set; }
}

public class SystemAgent
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public required string Topic { get; set; }
    public required AgentType Type { get; set; }
    public required List<AgentPrompt> Prompts { get; set; }
    public required MetadataInfo Metadata { get; set; }
}

public class SystemAgentSummary
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Topic { get; set; }
    public required MetadataInfo Metadata { get; set; }
    public required AgentType Type { get; set; }
}
