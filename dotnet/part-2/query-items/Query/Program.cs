using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

// 1. Initialize the low-level client (uses default AWS credentials/region)
var client = new AmazonDynamoDBClient();

// 2. Build the QueryRequest
var request = new QueryRequest
{
    TableName = "Movies",
    // Define the key conditions using placeholders
    KeyConditionExpression = "Actor = :actor",
    ProjectionExpression = "Actor, Movie, #Year",
    ExpressionAttributeNames =  new Dictionary<string, string>{
        {"#Year", "Year"}
    },
    // Map the placeholders to typed AttributeValues
    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
    {
        { ":actor", new AttributeValue { S = "Tom Hanks" } },
    }
};

// 3. Execute the query
QueryResponse response = await client.QueryAsync(request);

// 4. Read the raw AttributeValue dictionaries
foreach (Dictionary<string, AttributeValue> item in response.Items)
{
    string actor = item["Actor"].S;
    string movie = item["Movie"].S;
    string year = item["Year"].N;
    Console.WriteLine($"{actor} {movie} {year}");
}
