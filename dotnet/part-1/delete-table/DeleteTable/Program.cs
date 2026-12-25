using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

// Initialize the low-level client (uses your default AWS credentials/profile)
var region = RegionEndpoint.APSoutheast2; // e.g., Sydney
using var client = new AmazonDynamoDBClient(region);

var tableName = "Users";

try
{
    Console.WriteLine($"Requesting deletion of table '{tableName}'...");

    // 1. Send the low-level DeleteTable request
    var request = new DeleteTableRequest
    {
        TableName = tableName
    };
    
    var response = await client.DeleteTableAsync(request);
    Console.WriteLine($"Initial status: {response.TableDescription.TableStatus}");

    // 2. (Optional) Poll until the table is completely removed
    await WaitUntilTableDeletedAsync(client, tableName);
    
    Console.WriteLine($"Table '{tableName}' has been deleted.");
}
catch (ResourceNotFoundException)
{
    Console.WriteLine($"Table '{tableName}' does not exist.");
}
catch (ResourceInUseException)
{
    Console.WriteLine($"Table '{tableName}' is currently being created or modified. Try again later.");
}
catch (Exception ex)
{
    Console.WriteLine($"Error deleting table: {ex.Message}");
}

static async Task WaitUntilTableDeletedAsync(IAmazonDynamoDB client, string tableName)
{
    while (true)
    {
        try
        {
            var describeResponse = await client.DescribeTableAsync(tableName);
            Console.WriteLine($"Current status: {describeResponse.Table.TableStatus}...");
            await Task.Delay(2000);
        }
        catch (ResourceNotFoundException)
        {
            // DescribeTable throws ResourceNotFoundException once deletion is complete
            break;
        }
    }
}