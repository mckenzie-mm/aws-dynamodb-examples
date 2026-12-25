import { DynamoDBClient, 
    CreateTableCommand, 
    waitUntilTableExists 
} from "@aws-sdk/client-dynamodb";

// Uses credentials from your environment variables (~/.aws/credentials or IAM role)
const client = new DynamoDBClient({ region: "ap-southeast-2" }); // Sydney region

async function setupFreeTierTable() {                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       

    const tableName = "Users";
    const command = new CreateTableCommand({
        TableName: tableName,
        AttributeDefinitions: [{ 
            AttributeName: "Username", 
            AttributeType: "S" 
        }, // S = String, N = Number, B = Binary
        ],
        KeySchema: [
        { AttributeName: "Username", KeyType: "HASH" }, // Partition key
        ],
        TableClass: "STANDARD", // Required for Free Tier eligibility
        BillingMode: "PROVISIONED", // Free Tier applies ONLY to Provisioned, not PAY_PER_REQUEST
        ProvisionedThroughput: {
        ReadCapacityUnits: 5,  // Account-wide free limit: 25 RCUs total
        WriteCapacityUnits: 5, // Account-wide free limit: 25 WCUs total
        },
    });

    await client.send(command);
    console.log("Creating table...");

    // Wait until the table is ACTIVE before reading/writing
    await waitUntilTableExists({ client, maxWaitTime: 60 }, { TableName: tableName });
    console.log(`Table "${tableName}" is active and ready!`);
}

setupFreeTierTable().catch(console.error);