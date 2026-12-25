import { DynamoDBClient, BatchWriteItemCommand } from "@aws-sdk/client-dynamodb";

// Initialize the client (automatically uses your local AWS credentials/region or IAM role)
const client = new DynamoDBClient({ region: "ap-southeast-2" });


import items from './items.json' with { type: 'json' };
// users is already parsed as a JS object by import command


const putRequests =items.map(item => 
        ({
            PutRequest: {
                Item: item
            }
        })
    );

try {
    const response = await client.send(new BatchWriteItemCommand({
        RequestItems: {
            MovieRoles: putRequests
        }
    }));

    // Check for items that were not processed due to throttling
    if (response.UnprocessedItems && Object.keys(response.UnprocessedItems).length > 0) {
        console.log("Unprocessed items to retry:", response.UnprocessedItems);
    } else {
        console.log("Batch write succeeded.");
    }
} catch (err) {
    console.error("Batch write failed:", err);
}