namespace Mod2_ITimeProvider.Services
{
    public class SystemTime : ITimeProvider
    {
        public DateTime Now
        {
            get {  return DateTime.Now; }
        }
    } 
}
