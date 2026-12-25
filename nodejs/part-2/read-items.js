import { DynamoDBClient, BatchGetItemCommand } from "@aws-sdk/client-dynamodb";

// Initialize the client (automatically uses your local AWS credentials/region or IAM role)
const client = new DynamoDBClient({ region: "ap-southeast-2" });




const keys = [
    { Actor: { S: "Tom Hanks" }, Movie: { S: "Cast Away" }},
    { Actor: { S: "Tom Hanks" }, Movie: { S: "Toy Story" }},
    { Actor: { S: "Tim Allen" }, Movie: { S: "Toy Story" }},
    { Actor: { S: "Natalie Portman" }, Movie: { S: "Black Swan" }},
]

try {
    const data = await client.send(new BatchGetItemCommand({
        RequestItems: {
            MovieRoles: {
                Keys: keys
            }
        }
    }));

    console.log("Batch write succeeded.", data.Responses.MovieRoles);
    
} catch (err) {
    console.error("Batch write failed:", err);
}