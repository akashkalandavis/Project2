namespace AI_Workforce_HR_Assistant.StartupConfiguration
{
    public class ConfigSettings
    {
        private readonly IConfiguration _configuration;

        public ConfigSettings(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static string CosmosDataBaseName = "AI_Workforce UK";
        public static string ProjectsContainerName = "Projects Metadata";
        public static string ProjectsContainerPartionKey = "/id";
        public static string ProjectContainerPartionKey = "/entityGroup";
        public static string LLMEndpointsContainerName = "System Configurations";
        public static string LLMEndpointsContainerPartionKey = "/configurationGroup";
        public static string UserActivityContainerName = "User Activity";
        public static string UserActivityContainerPartionKey = "/activityGroup";

        public string? KeyVaultEndpoint => _configuration.GetSection("KeyVault")["Url"];
        public string? UmiCliendId => _configuration.GetSection("Azure")["ManagedIdentityClientId"];


    }
}
