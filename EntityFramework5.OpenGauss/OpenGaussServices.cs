using System.Data.Common;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;

namespace OpenGauss.NET
{
    /// <summary>
    /// Entity Framework 6 provider services for OpenGauss.NET.
    /// </summary>
    public class OpenGaussServices : DbProviderServices
    {
        OpenGaussServices() { }

        public static OpenGaussServices Instance { get; } = new OpenGaussServices();

        protected override DbProviderManifest GetDbProviderManifest(string manifestToken)
            => new OpenGaussProviderManifest();

        protected override string GetDbProviderManifestToken(DbConnection connection)
            => "OpenGauss";

        protected override void DbCreateDatabase(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $"CREATE DATABASE \"{connection.Database}\"";
            if (commandTimeout.HasValue)
                cmd.CommandTimeout = commandTimeout.Value;
            cmd.ExecuteNonQuery();
        }

        protected override void DbDeleteDatabase(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $"DROP DATABASE IF EXISTS \"{connection.Database}\"";
            if (commandTimeout.HasValue)
                cmd.CommandTimeout = commandTimeout.Value;
            cmd.ExecuteNonQuery();
        }

        protected override bool DbDatabaseExists(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "select 1 from pg_database where datname = current_database()";
            if (commandTimeout.HasValue)
                cmd.CommandTimeout = commandTimeout.Value;
            using var reader = cmd.ExecuteReader();
            return reader.Read();
        }

        protected override DbCommandDefinition CreateDbCommandDefinition(DbProviderManifest manifest, DbCommand prototype)
            => CreateCommandDefinition(prototype);

        protected override DbProviderManifest GetProviderManifest(string manifestToken)
            => GetDbProviderManifest(manifestToken);
    }
}
