import { DynamoDBClient, QueryCommand } from "@aws-sdk/client-dynamodb";

// Initialize the client (automatically uses your local AWS credentials/region or IAM role)
const client = new DynamoDBClient({ region: "ap-southeast-2" });



try {
    const data = await client.send(new QueryCommand(
        {
            TableName: "MovieRoles",
            IndexName: "GenreYearIndex",
            KeyConditionExpression: "#genre = :genre",
            ExpressionAttributeNames: {
                "#genre": "Genre"
            },
            ExpressionAttributeValues: {
                ":genre": { S: "Drama" }
            }
        }))
       
    console.log("query succeeded.", data.Items);
    
} catch (err) {
    console.error("Batch write failed:", err);
}