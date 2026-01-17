namespace AI_Workforce_HR_Assistant.Models.UserModels
{
    public class Admin : User
    {
        public Admin()
        {
            Role = UserRole.Admin;
        }

        public string GetLLMConfigFile() => "LLM Config Data";
        public void UpdateLLMConfigFile() { }
    }
}
