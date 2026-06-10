using System;
using System.ServiceModel;
using ExchangeOffice.Contracts.Services;
using ExchangeOffice.ServiceHost.Services;

namespace ExchangeOffice.ServiceHost
{
    internal static class Program
    {
        private static void Main()
        {
            Uri baseAddress = new Uri("http://localhost:5357/ExchangeOfficeService");

            using (System.ServiceModel.ServiceHost host = new System.ServiceModel.ServiceHost(typeof(ExchangeOfficeService), baseAddress))
            {
                BasicHttpBinding binding = new BasicHttpBinding
                {
                    HostNameComparisonMode = HostNameComparisonMode.Exact
                };
                host.AddServiceEndpoint(typeof(IExchangeOfficeService), binding, string.Empty);

                host.Open();

                Console.WriteLine("ExchangeOfficeService started.");
                Console.WriteLine("Service URL: {0}", baseAddress);
                Console.WriteLine("Press ENTER to stop the service.");
                Console.ReadLine();
            }
        }
    }
}
