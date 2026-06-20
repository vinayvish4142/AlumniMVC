namespace DPSAlumniMVC.Models
{
    public class User:ModelBase
    {
        public string UserName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool Active { get; set; } = true;
        public bool Blocked { get; set; } = false;
        public UserType UserType { get; set; }
        public string CreatedDate { get; set; } = string.Empty;
    }
}
