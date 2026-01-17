// File: Infrastructure_Layer/Services/LLMInvocationService.cs
using AI_Workforce_HR_Assistant.Models.DocumentModels;
using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;

namespace AI_Workforce_HR_Assistant.Services
{
    public class LLMInvocationService
    {
        private readonly KeyVaultService _keyVaultService;
        private readonly ILogger<LLMInvocationService> _logger;

        public LLMInvocationService(KeyVaultService keyVaultService, ILogger<LLMInvocationService> logger)
        {
            _keyVaultService = keyVaultService;
            _logger = logger;
        }

        public async Task<string> CallLLMAsync(PromptDetail prompt, LLMEndpointDetails endpoint)
        {
            try
            {
                string endpointUri = await _keyVaultService.GetSecretAsync(endpoint.KeyVaultReference.EndpointSecretName);
                string apiKey = await _keyVaultService.GetSecretAsync(endpoint.KeyVaultReference.ApiKeySecretName);

                var client = new AzureOpenAIClient(new Uri(endpointUri), new AzureKeyCredential(apiKey));
                var chatClient = client.GetChatClient(endpoint.Name);

                List<ChatMessage> messages = new List<ChatMessage>()
                {
                new SystemChatMessage(prompt.SystemRole),
                new UserChatMessage(prompt.UserRole)
                };

                var response = await chatClient.CompleteChatAsync(messages);
                return response.Value.Content[0].Text;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occured while calling Azure OpenAI endpoint. Error: \n" + ex);

                //Error is not getting logged. This could happen because Application insights is not supported.
                //Trying to write the error directly to console and this might be picked up 
                Console.WriteLine("Error occured while calling Azure OpenAI endpoint. Error: \n" + ex.ToString());
                throw;
            }   
        }

        public PromptDetail GetAgentPrompt(string agentKey, LLMConfigFile config)
        {
            return agentKey switch
            {
                "Agent1" => config.Prompts.Agent1Prompt,
                "Agent2" => config.Prompts.Agent2Prompt,
                "Agent3" => config.Prompts.Agent3Prompt,
                "Agent4" => config.Prompts.Agent4Prompt,
                _ => throw new ArgumentException($"Unknown agent key: {agentKey}")
            };
        }
    }
}