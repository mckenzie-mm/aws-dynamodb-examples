using System.Text.Json;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

// 1. Initialize the low-level client (uses default AWS credentials/profile)
var client = new AmazonDynamoDBClient(RegionEndpoint.APSoutheast2); // e.g., Sydney
const string tableName = "Users";

// 2. Read and deserialize the JSON file
string jsonContent = await File.ReadAllTextAsync("users.json");
var users = JsonSerializer.Deserialize<List<User>>(jsonContent);

if (users is null || users.Count == 0)
{
    Console.WriteLine("No users found in JSON.");
    return;
}

// 3. Insert each user using PutItemAsync
foreach (var user in users)
{
    var item = new Dictionary<string, AttributeValue>
    {
        // Partition Key
        ["Username"] = new AttributeValue { S = user.Username },
        ["Name"] = new AttributeValue { S = user.Name },
        ["Interests"] = new AttributeValue
        {
            L = user.Interests.Select(t => new AttributeValue{S = t}).ToList()
        },
        ["Address"] = new AttributeValue
        {
            M = new Dictionary<string, AttributeValue>
            {
                ["Street"] = new AttributeValue { S = user.Address.Street },
                ["City"] = new AttributeValue { S = user.Address.City },
                ["State"] = new AttributeValue { S = user.Address.State }
            }
        },
    };

    // Console.WriteLine(item["Interests"].L[0].S);

    var putRequest = new PutItemRequest
    {
        TableName = tableName,
        Item = item
  
    };

    await client.PutItemAsync(putRequest);
    Console.WriteLine($"Inserted: {user.Username}");
}

// POCO matching the JSON structure
public record Address(string Street, string City, string State);
public record User(
    string Username, 
    string Name, 
    string[] Interests,
    Address Address
);
