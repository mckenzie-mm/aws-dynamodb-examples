using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;

const string tableName = "Movies";

// Uses your default local AWS credentials and configured region.
// You can also pass a specific region, e.g., new AmazonDynamoDBClient(RegionEndpoint.APSoutheast2)
using var client = new AmazonDynamoDBClient();

await CreateTable(client, tableName);

static async Task CreateTable(IAmazonDynamoDB client, string tableName)
{
    try
    {
        // 1. Check if the table already exists
        var describeResponse = await client.DescribeTableAsync(tableName);
        
        if (describeResponse.Table.TableStatus == TableStatus.ACTIVE)
        {
            Console.WriteLine($"Notification: Table '{tableName}' already exists and is ACTIVE.");
            return;
        }

        Console.WriteLine($"Table '{tableName}' exists with status '{describeResponse.Table.TableStatus}'. Waiting for ACTIVE...");
    }
    catch (ResourceNotFoundException)
    {
        // 2. Table does not exist — create it with Free Tier settings
        Console.WriteLine($"Table '{tableName}' not found. Creating table...");

        var createRequest = new CreateTableRequest
        {
            TableName = tableName,
            TableClass = TableClass.STANDARD, // Free Tier applies to Standard table class
            BillingMode = BillingMode.PROVISIONED, // Must be Provisioned to use Free Tier RCUs/WCUs
            ProvisionedThroughput = new ProvisionedThroughput
            {
                // Free Tier gives 25 RCUs and 25 WCUs total per Region across all tables.
                // Using 5 RCU / 5 WCU leaves room for other tables or GSIs.
                ReadCapacityUnits = 5,
                WriteCapacityUnits = 5
            },
            AttributeDefinitions = new List<AttributeDefinition>
            {
                new AttributeDefinition
                {
                    AttributeName = "Actor",
                    AttributeType = ScalarAttributeType.S // String
                },
                new AttributeDefinition
                {
                    AttributeName = "Movie",
                    AttributeType = ScalarAttributeType.S // String
                },
                new AttributeDefinition
                {
                    AttributeName = "Genre",
                    AttributeType = ScalarAttributeType.S // String
                },
                new AttributeDefinition
                {
                    AttributeName = "Year",
                    AttributeType = ScalarAttributeType.N // String
                }
            },
            KeySchema = new List<KeySchemaElement>
            {
                new KeySchemaElement
                {
                    AttributeName = "Actor",
                    KeyType = KeyType.HASH // Partition key
                },
                new KeySchemaElement
                {
                    AttributeName = "Movie",
                    KeyType = KeyType.RANGE // Sort key
                }
            },

            GlobalSecondaryIndexes = new List<GlobalSecondaryIndex>
            {
                new GlobalSecondaryIndex
                {
                    IndexName = "GenreYearIndex",
                    KeySchema = new List<KeySchemaElement>
                    {
                        new KeySchemaElement
                        {
                            AttributeName = "Genre",
                            KeyType = KeyType.HASH // Partition key
                        },
                        new KeySchemaElement
                        {
                            AttributeName = "Year",
                            KeyType = KeyType.RANGE // Sort key
                        }
                    },
                    Projection = new Projection {
                        ProjectionType = ProjectionType.ALL,
                    },
                    ProvisionedThroughput = new ProvisionedThroughput
                    {
                        // Free Tier gives 25 RCUs and 25 WCUs total per Region across all tables.
                        // Using 5 RCU / 5 WCU leaves room for other tables or GSIs.
                        ReadCapacityUnits = 5,
                        WriteCapacityUnits = 5
                    },
                }
            },
        };

        await client.CreateTableAsync(createRequest);
    }

    // 3. Poll until the table reaches ACTIVE status
    while (true)
    {
        await Task.Delay(TimeSpan.FromSeconds(2));

        var statusResponse = await client.DescribeTableAsync(tableName);
        var currentStatus = statusResponse.Table.TableStatus;

        if (currentStatus == TableStatus.ACTIVE)
        {
            Console.WriteLine($"\nNotification: Table '{tableName}' now exists and is ACTIVE!");
            break;
        }

        Console.Write(".");
    }
}


