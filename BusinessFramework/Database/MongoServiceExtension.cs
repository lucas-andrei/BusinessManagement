using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace BusinessFramework.Database;

public static class MongoServiceExtensions
{
    public static IServiceCollection AddMongoDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        BsonSerializer.RegisterSerializer(
            new GuidSerializer(GuidRepresentation.Standard)
        );

        string connectionString =
            configuration.GetConnectionString("MongoDatabase")
            ?? throw new InvalidOperationException(
                "Connection string-ul MongoDatabase nu a fost definit."
            );

        string databaseName =
            configuration["Database:MongoDatabaseName"]
            ?? throw new InvalidOperationException(
                "Numele bazei de date MongoDB nu a fost definit."
            );

        services.AddSingleton<MongoClient>(_ =>
            new MongoClient(connectionString));

        services.AddSingleton<MongoDbProvider>(serviceProvider =>
            new MongoDbProvider(
                serviceProvider.GetRequiredService<MongoClient>(),
                databaseName));

        return services;
    }
}