
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

// 1. Initialize the low-level client (uses default AWS credentials/profile)
var client = new AmazonDynamoDBClient(RegionEndpoint.APSoutheast2); // e.g., Sydney
const string tableName = "Movies";


var request = new BatchGetItemRequest {
    RequestItems = new Dictionary<string, KeysAndAttributes> {
        [tableName] = new KeysAndAttributes {
            Keys = new List<Dictionary<string, AttributeValue>>
            {
                new Dictionary<string, AttributeValue>
                {
                    ["Actor"] = new AttributeValue{ S = "Tom Hanks"}, 
                    ["Movie"] = new AttributeValue{ S = "Cast Away"}
                },
                new Dictionary<string, AttributeValue>
                {
                    ["Actor"] = new AttributeValue{ S = "Tom Hanks"}, 
                    ["Movie"] = new AttributeValue{ S = "Toy Story"}
                },
                new Dictionary<string, AttributeValue>
                {
                    ["Actor"] = new AttributeValue{ S = "Tim Allen"}, 
                    ["Movie"] = new AttributeValue{ S = "Toy Story"}
                },
                new Dictionary<string, AttributeValue>
                {
                    ["Actor"] = new AttributeValue{ S = "Natalie Portman"}, 
                    ["Movie"] = new AttributeValue{ S = "Black Swan"}
                }
            }
        }
    }
};
var res = await client.BatchGetItemAsync(request);

foreach (var row in res.Responses["Movies"]) 
{
    var actor = row["Actor"].S;
    var movie = row["Movie"].S;
    var role = row["Role"].S;
    var year = row["Year"].N;
    var genre = row["Genre"].S;

    Console.WriteLine($"{actor}, {movie}, {role}, {year}, {genre}");
}

