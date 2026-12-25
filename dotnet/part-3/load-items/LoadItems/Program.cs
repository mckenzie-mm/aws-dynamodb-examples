using System.Text.Json;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

// 1. Initialize the low-level client (uses default AWS credentials/profile)
var client = new AmazonDynamoDBClient(RegionEndpoint.APSoutheast2); // e.g., Sydney
const string tableName = "Movies";

// 2. Read and deserialize the JSON file
string jsonContent = await File.ReadAllTextAsync("items.json");
var items = JsonSerializer.Deserialize<List<Item>>(jsonContent);

if (items is null || items.Count == 0)
{
    Console.WriteLine("No users found in JSON.");
    return;
}

List<WriteRequest> writeRequests = items.Select(item =>
{
    return new WriteRequest
    {
        PutRequest = new PutRequest
        {
            Item = new Dictionary<string, AttributeValue>
            {
                { "Actor", new AttributeValue { S = item.Actor } },
                { "Movie", new AttributeValue { S = item.Movie } },
                { "Role", new AttributeValue { S = item.Role } },
                { "Year", new AttributeValue { N = item.Year.ToString() } },
                { "Genre", new AttributeValue { S = item.Genre } }
            }
        }
    };
}).ToList();

BatchWriteItemResponse response;
response = await client.BatchWriteItemAsync(new BatchWriteItemRequest
{
    RequestItems = new Dictionary<string, List<WriteRequest>>
    {
        { tableName, writeRequests }
    }
});

 // Check if DynamoDB throttled any items and prepare to retry them
if (response.UnprocessedItems != null && response.UnprocessedItems.Count > 0)
{
    Console.WriteLine("Unable to load items");
}
else
{
    Console.WriteLine("Items loaded");
}

// POCO matching the JSON structure

public record Item (
    string Actor, 
    string Movie, 
    string Role,
    int Year,
    string Genre
);

