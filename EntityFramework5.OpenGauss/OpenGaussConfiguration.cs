using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using OpenGauss.NET;

namespace OpenGauss.NET
{
    /// <summary>
    /// Entity Framework 6 configuration entry point for OpenGauss.NET.
    /// Registering this configuration allows EF to discover the provider
    /// without requiring explicit configuration in <c>app.config</c>.
    /// </summary>
    public class OpenGaussConfiguration : DbConfiguration
    {
        public const string ProviderInvariantName = "OpenGauss";

        public OpenGaussConfiguration()
        {
            SetProviderFactory(ProviderInvariantName, OpenGaussFactory.Instance);
            SetProviderServices(ProviderInvariantName, OpenGaussServices.Instance);
            SetDefaultConnectionFactory(new OpenGaussConnectionFactory());
        }
    }

    /// <summary>
    /// Simple connection factory used by EF6 when a connection string name is supplied.
    /// </summary>
    class OpenGaussConnectionFactory : IDbConnectionFactory
    {
        public System.Data.Common.DbConnection CreateConnection(string nameOrConnectionString)
            => new OpenGaussConnection(nameOrConnectionString);
    }
}
