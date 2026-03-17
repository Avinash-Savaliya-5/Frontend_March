namespace Clinic_Queue_Management_FrontendExam.Models
{
    public class LoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponse
    {
        public string token { get; set; }
        public User user { get; set; }
    }

    public class User
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string role { get; set; }
        public int clinicId { get; set; }
        public string clinicName { get; set; }
        public string clinicCode { get; set; }
    }
}