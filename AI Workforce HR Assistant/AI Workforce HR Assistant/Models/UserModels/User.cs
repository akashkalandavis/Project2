namespace AI_Workforce_HR_Assistant.Models.UserModels
{
    public abstract class User
    {
        public Guid Id { get; set; }
        public string EmailAddress { get; set; }
        public UserRole Role { get; protected set; }

        public void UploadFile() { }
        public UserRole GetUserRole() => Role;
        public string GenerateJobDescription() => "Generated Job Description";
        public Guid GetUserId() => Id;
        public string GenerateSkills() => "Generated Skills";
        public string GenerateTasks() => "Generated Tasks";
    }
}
