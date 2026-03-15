# examination-api-dotnet-sys25d

## Setup

1. Make sure you have .NET 10 SDK installed. You can download it from the official .NET website: https://dotnet.microsoft.com/download/dotnet/10.0
2. Install Docker Desktop if you don't have it already. You can download it from: https://www.docker.com/products/docker-desktop
3. Clone the repository to your local machine:
4. Create a file named secret.env in the root directory of the SOLUTION. Add the following environment variables to the secret.env file, replacing the values with your own:

```
DB_SERVER=vapor_db
DB_USER=your_db_username
DB_PASSWORD=your_db_password
```
NOTE: The DB_SERVER variable should be set to vapor_db. Since this will also be used in the connection string of the application.
5. Run `docker-compose up -d` in the terminal from the root directory of the SOLUTION. This will build and start the Docker container and set up the database for the application.
6. Install Rider or visual Studio 2022 (or any other IDE of choice that supports C# and .NET development).
7. Open the SOLUTION in your IDE and navigate to the API project.