using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

// 1. Initialize the low-level client (uses default AWS credentials/region)
var client = new AmazonDynamoDBClient();

// 2. Build the QueryRequest
var request = new QueryRequest
{
    TableName = "Movies",
    IndexName = "GenreYearIndex",
    // Define the key conditions using placeholders
    KeyConditionExpression = "#genre = :genre",
    // ProjectionExpression = "Actor, Movie, #Year",
    ExpressionAttributeNames =  new Dictionary<string, string>{
        {"#genre", "Genre"}
    },
    // Map the placeholders to typed AttributeValues
    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
    {
        { ":genre", new AttributeValue { S = "Drama" } },
    }
};

// 3. Execute the query
QueryResponse response = await client.QueryAsync(request);

// 4. Read the raw AttributeValue dictionaries
foreach (Dictionary<string, AttributeValue> item in response.Items)
{
    string genre = item["Genre"].S;
    string year = item["Year"].N;
    string movie = item["Movie"].S;
    string actor = item["Actor"].S;
    Console.WriteLine($"{genre} | {year} | {movie} | {actor}");
}

