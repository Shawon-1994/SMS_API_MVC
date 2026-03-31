namespace InterviewMVC.Models.EntityModels
{
    public class User
    {
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // <-- Register/Login এর জন্য
        public string PasswordHash { get; set; } = string.Empty; // <-- DB বা memory এর জন্য
        public string Role { get; set; } = "User";
    }
}