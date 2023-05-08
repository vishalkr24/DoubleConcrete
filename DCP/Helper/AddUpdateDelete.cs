namespace DCP.Helper
{
    public class AddUpdateDelete
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public dynamic data { get; set; }
        public List<ErrorModel> errors { get; set; }
    }
    public class ErrorModel
    {
        public string key { get; set; }
        public List<string> errors { get; set; }
    }
}
