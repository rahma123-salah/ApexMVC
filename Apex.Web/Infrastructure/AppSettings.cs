namespace Apex.Web.Infrastructure
{
    public class AppSettings
    {
        public bool EnabledHttpsRedirection { get; set; }
        public string EmployeeUrl { get; set; }
        public string EmailHost { get; set; }
        public string TeamSmartyEmail { get; set; }
        public string TeamEmail { get; set; }
        public int EmailPort { get; set; }

        public string EmailUser { get; set; }
        public string EmailPassword { get; set; }
        public bool SendSMS { get; set; }
        public string BaseUrl { get; set; }

    }
}
