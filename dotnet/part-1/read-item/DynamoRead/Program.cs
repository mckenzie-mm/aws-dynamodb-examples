using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

// Initialize the client (automatically picks up local AWS credentials/profile)
using var client = new AmazonDynamoDBClient(RegionEndpoint.APSoutheast2);

var tableName = "Users";

// Define the primary key of the item to retrieve
var key = new Dictionary<string, AttributeValue>
{
    { "Username", new AttributeValue { S = "alexdebrie" } },
    // Include the Sort Key here if your table uses a composite primary key:
    // { "OrderId", new AttributeValue { N = "1001" } }
};

var request = new GetItemRequest
{
    TableName = tableName,
    Key = key,
    // Optional: Set to true if you need strongly consistent reads
    ConsistentRead = false 
};

try
{
    var response = await client.GetItemAsync(request);

    // Check if the item exists (in AWS SDK v4+, response.Item may be null or empty if not found)
    if (response.Item == null || response.Item.Count == 0)
    {
        Console.WriteLine("Item not found.");
        return;
    }

    // Extract attributes manually using their DynamoDB type properties
    var username = response.Item["Username"].S;
    var name = response.Item["Name"].S;
    var street = response.Item["Address"].M["Street"].S;
    var city = response.Item["Address"].M["City"].S;

    Console.WriteLine($"ID: {username}, Name: {name}, City: {city}");
}
catch (AmazonDynamoDBException ex)
{
    Console.WriteLine($"DynamoDB error: {ex.Message}");
}
