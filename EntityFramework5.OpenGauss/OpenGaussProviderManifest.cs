using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Common;
using System.Data.Entity.Core.Metadata.Edm;

namespace OpenGauss.NET
{
    /// <summary>
    /// Minimal provider manifest used by EF6 to discover store types.
    /// </summary>
    class OpenGaussProviderManifest : DbProviderManifest
    {
        readonly PrimitiveType[] _storeTypes;

        public OpenGaussProviderManifest()
        {
            // Provide a handful of basic PostgreSQL-compatible types so that
            // EF6 can build basic models. This list can be expanded over time
            // as more database types are surfaced through the provider.
            _storeTypes = new[]
            {
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.Boolean),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.Byte),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.Int16),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.Int32),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.Int64),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.Decimal),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.Double),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.String),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.DateTime),
                PrimitiveType.GetEdmPrimitiveType(PrimitiveTypeKind.Binary)
            };
        }

        public override ReadOnlyCollection<EdmType> GetStoreTypes()
            => new ReadOnlyCollection<EdmType>(_storeTypes);

        public override ReadOnlyCollection<EdmType> GetEdmTypes()
            => new ReadOnlyCollection<EdmType>(PrimitiveType.GetEdmPrimitiveTypes());

        public override ReadOnlyCollection<FunctionDefinition> GetStoreFunctions()
            => new ReadOnlyCollection<FunctionDefinition>(new List<FunctionDefinition>());

        public override TypeUsage? GetEdmType(TypeUsage storeType)
            => storeType;

        public override TypeUsage? GetStoreType(TypeUsage edmType)
            => edmType;

        public override ReadOnlyCollection<DbProviderManifest> GetStoreSchemaDefinitions()
            => new ReadOnlyCollection<DbProviderManifest>(new List<DbProviderManifest>());
    }
}
