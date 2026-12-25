import { DynamoDBClient, PutItemCommand } from "@aws-sdk/client-dynamodb";


// Initialize the client (automatically uses your local AWS credentials/region or IAM role)
const client = new DynamoDBClient({ region: "ap-southeast-2" });

import users from './users.json' with { type: 'json' };
// users is already parsed as a JS object by import command

for(const user of users){
    const command = new PutItemCommand({
        TableName: "Users",
        Item: user,
        ConditionExpression: "attribute_not_exists(Username)"
    });

    try {
      await client.send(command);
      console.log(`Inserted user: ${user.Username}`);
    } catch (error) {
      console.error(`Failed to insert ${user.Username}:`, error);
    }
};