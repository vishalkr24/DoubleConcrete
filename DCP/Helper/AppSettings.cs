namespace DCP.Helper
{
    public class AppSettings
    {
        public string SecretKey { get; set; }
        public string Expires { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }

    public enum FormAction
    {
        Record = 32,
        Save = 1,
        Update = 2,
        ManageForm = 6,
        DeleteForm = 3
    }

    public enum FormRole
    {
        MOODIES_USER = 3,
        COUNSELLOR = 2,
        Admin = 1,
        GuestUser = 4
    }
}
