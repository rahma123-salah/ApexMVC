using Apex.Web;
using System.Text;

namespace Apex.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Register encoding provider to support PDF export in AspNetCore.Reporting
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
