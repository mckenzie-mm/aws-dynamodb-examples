import { DynamoDBClient, CreateTableCommand, waitUntilTableExists } 
    from "@aws-sdk/client-dynamodb";

// Uses credentials from your environment variables (~/.aws/credentials or IAM role)
const client = new DynamoDBClient({ region: "ap-southeast-2" }); // Sydney region

async function setupFreeTierTable() {       
    
    // S = String, N = Number, B = Binary

    const tableName = "MovieRoles";
    const command = new CreateTableCommand({
        TableName: tableName,
        AttributeDefinitions: [{ 
            AttributeName: "Actor", 
            AttributeType: "S" 
        }, 
        {
            AttributeName: "Movie",
            AttributeType: "S"
        },
        {
            AttributeName: "Genre",
            AttributeType: "S"
        },
        {
            AttributeName: "Year",
            AttributeType: "N"
        }
        ],
        KeySchema: [
            { AttributeName: "Actor", KeyType: "HASH" }, // Partition key
            { AttributeName: "Movie", KeyType: "RANGE" }, // Sort key
        ],
        GlobalSecondaryIndexes: [
            {
                IndexName:  "GenreYearIndex",
                KeySchema: [
                    { AttributeName: "Genre", KeyType: "HASH" }, // Partition key
                    { AttributeName: "Year", KeyType: "RANGE" }, // Sort key
                ],
                Projection: {
                    ProjectionType: "ALL",
                },
                ProvisionedThroughput: {
                    ReadCapacityUnits: 5,  // Account-wide free limit: 25 RCUs total
                    WriteCapacityUnits: 5, // Account-wide free limit: 25 WCUs total
                },
                TableClass: "STANDARD", // Required for Free Tier eligibility
                BillingMode: "PROVISIONED", // Free Tier applies ONLY to Provisioned, not PAY_PER_REQUEST
            }
        ],
        TableClass: "STANDARD", // Required for Free Tier eligibility
        BillingMode: "PROVISIONED", // Free Tier applies ONLY to Provisioned, not PAY_PER_REQUEST
        ProvisionedThroughput: {
            ReadCapacityUnits: 5,  // Account-wide free limit: 25 RCUs total
            WriteCapacityUnits: 5, // Account-wide free limit: 25 WCUs total
        },
    });

    await client.send(command);
    console.log("Creating table");

    // Wait until the table is ACTIVE before reading/writing
    await waitUntilTableExists({ client, maxWaitTime: 60 }, { TableName: tableName });
    console.log(`Table "${tableName}" is active and ready!`);
}

setupFreeTierTable().catch(console.error);