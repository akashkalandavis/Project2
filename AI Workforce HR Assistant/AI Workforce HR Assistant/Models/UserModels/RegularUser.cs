namespace AI_Workforce_HR_Assistant.Models.UserModels
{
    public class RegularUser : User
    {
        public RegularUser()
        {
            Role = UserRole.RegularUser;
        }
    }
}
