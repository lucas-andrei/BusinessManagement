
using MongoDB.Driver;

namespace BusinessFramework.Database;

public class MongoDbProvider
{
    private readonly IMongoDatabase database;

    public MongoDbProvider(
        MongoClient client,
        string databaseName)
    {
        database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<T> GetCollection<T>(
        string collectionName)
    {
        return database.GetCollection<T>(collectionName);
    }
}