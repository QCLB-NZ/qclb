namespace DoctorFriendlyFire
{
    using Exiled.API.Interfaces;

    public class Config : IConfig
    {
        public bool IsEnabled { get; set; }
        public bool Debug { get; set; }

        public Config()
        {
            IsEnabled = true;
            Debug = false;
        }
    }
}
