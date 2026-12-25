import { DynamoDBClient, DeleteTableCommand } from "@aws-sdk/client-dynamodb";


// Initialize the client (automatically uses your local AWS credentials/region or IAM role)
const client = new DynamoDBClient({ region: "ap-southeast-2" });

const tableName = "MovieRoles";
const command = new DeleteTableCommand({
    TableName: tableName,
});

 try {
    await client.send(command);
    console.log("Deleted table");
} 
catch (error) {
    console.error('Failed', error);
}

