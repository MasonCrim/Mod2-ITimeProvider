namespace Mod2_ITimeProvider.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
         
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
