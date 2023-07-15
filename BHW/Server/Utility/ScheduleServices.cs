namespace BHW.Server.Utility
{
    public class ScheduleServices : BackgroundService
    {
        private static Timer _timer;
        private static IConfiguration _config;
        public ScheduleServices(IConfiguration config)
        {
            _config = config;
        }


        public void SendEmail(object obj)
        {
            EmailServices.SendEmail(_config, "Testing background service", "thecodetime0101@gmail.com", "Background Service");
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            //_timer = new Timer(SendEmail, null, System.TimeSpan.Zero, System.TimeSpan.FromMinutes(1));
            return Task.CompletedTask;
        }
    }
}
