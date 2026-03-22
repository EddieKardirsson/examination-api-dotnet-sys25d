# examination-api-dotnet-sys25d

### Table of Contents
1. [Introduction](#introduction)
2. [Setup](#setup)
3. [Architecture](#architecture)

## Introduction
This is a REST API application built using .NET 10. The name Vapor is a parody of Steam.
The purpose of this is to demonstrate the backend development skills as part of the examination.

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
5. Run `docker-compose up -d` in the terminal from the root directory of the SOLUTION. This will build and start the Docker container and set up the database 
   for the application. After this initial setup, next time you want to run, you can just press the Play button in Docker Desktop on the container named vapor_db, 
   and it will start the database without needing to run the docker-compose command again. You can also stop the container when you don't need it running, 
6. and start it again when you want to use it.
   Install Rider or visual Studio 2022 (or any other IDE of choice that supports C# and .NET 10 development).
7. Navigate to the root directory of the SOLUTION and open the solution file in the IDE.
8. Create the EnvironmentVariables.env in the PROJECT root file and set the values for the following environment variables, 
   make sure to use the same values as in the secret.env file used for the docker-compose setup:

```
DB_USERNAME=your_db_username
DB_PASSWORD=your_db_password
```
9. These variables are used for the connection string to the database that connects the application to the database. The private method in Program.cs uses these variables to create the connection string. 
   If you use a different port, you can change it there. But I assume you'll be using the default port: 5432.
   In Program.cs, you'll notice another private method below LoadConnectionString() named LoadJwtSecret(). Read the commented instructions 
   in that method to set the JWT secret key, and add this line to the EnvironmentVariables.env file as well:
```
JWT_SECRET_KEY=your_jwt_secret_key
```
10. Restore the NuGet packages for the each project in the solution and build the solution.
11. Apply the migrations to the database by running `dotnet ef database update` from the PROJECT root in the terminal or use the EF Core tool in the IDE if it supports it. (Which both Rider and Visual Studio (not VSCode) should do)
12. Run the application by pressing the Run/Debug command in the IDE, or by typing `dotnet run` in the terminal at the PROJECT root. 
13. First time the application is running, it will seed the database with sample data. You can modify the seeding logic in the SeedData.cs file if you want to add more sample data or change the existing data.
14. The application will start listening on http://localhost:5281 by default, as in launchSettings.json. You can try the endpoints by using a tool like Postman or Insomnia. 
    You can also use the VaporApi.http file in the project root to test the endpoints directly from the IDE. The Swagger documentation 
    will be available at http://localhost:5281/swagger/index.html. I attached a Postman collection as well (located in the SOLUTION root) for reference, 
    you can import it to Postman.
15. If you want to test the protected endpoints and how the auth works, here are the login "credentials" for the seeded users,
    which you can use to login with the login endpoint with a JSON request body:
- Admin user:
  - email: admin@vapor.local
  - password: Admin123!
- Regular user:
  - email: user@vapor.local
  - password: User123!

## Tech Stack

**Backend:**
- .NET 10
- C#
- ASP.NET Core Minimal API
- Entity Framework Core 10
- PostgreSQL

**Architecture:**
- Three-layer architecture
- SOLID principles
- Dependency Injection
- Unit Testing
- Integration Testing
- Layered Pattern
- Fluent API
- JWT Authentication
- Identity

**Tools:**
- Jetbrains Rider
- Docker Desktop
- Postman
- Swagger

**Testing:**
- xUnit
- Entity Framework Core InMemory Database

## Architecture
The application follows a layered architecture. It is known as Service-Repository Architecture or 3-layer architecture. 
This backend API server uses the following layers:
- API Layer: This layer contains the endpoints that handle HTTP requests and responses. It is responsible for routing and orchestrating the flow of data between the client and the service layer.
- Service Layer: This layer contains the business logic of the application. It processes data, applies business rules, and interacts with the data access layer to retrieve or persist data.
- Data Access Layer: This layer is responsible for interacting with the database. It uses Entity Framework Core to perform CRUD operations on the database entities.

The purpose of this architectural choice is to learn a new way of structuring a .NET application and to demonstrate the use of the SOLID principles. The layered architecture promotes separation of concerns, making the application easier to maintain and extend in the future. Each layer has a specific responsibility, which helps to keep the code organized and modular. This structure also allows for better testability, as each layer can be tested independently.

I am familiar with the old MVC architecture, but I wanted to try something new and more modern. The layered architecture is a common pattern in .NET applications and is widely used in the industry, so I thought it would be a good choice for this project. It also allows for better scalability and flexibility, as we can easily swap out or modify layers without affecting the others.

Here is a high-level overview of the application's architecture, including the directories and files:
~~~text
VaporApi/
├── Endpoints/
│   ├── GameEndpoints.cs
│   ├── DeveloperEndpoints.cs
│   ├── PublisherEndpoints.cs
│   ├── GenreEndpoints.cs
│   └── AuthEndpoints.cs
├── DTOs/
│   ├── GameDtos.cs
│   ├── DeveloperDtos.cs
│   ├── PublisherDtos.cs
│   ├── GenreDtos.cs
│   └── AuthDtos.cs
├── Services/
│   ├── Interfaces/
│   └── Implementations/
├── Data/
│   ├── Entities/
│   ├── Migrations/
│   ├── Seed/
│   └── VaporDbContext.cs
├── Middleware/
├── Common/
│   ├── Exceptions/
│   └── Models/
├── Program.cs
└── appsettings.json
~~~

## Domain Model
The domain model is a representation of the data that the application will manage. In this case, the domain model consists of the following entities:
- Game: Represents a video game, with properties such as Id, Title, Description, ReleaseDate, GenreId, DeveloperId, PublisherId, and navigation properties to Genre, Developer, and Publisher.
- Developer: Represents a game developer, with properties such as Id, Name, and navigation property to a collection of Games.
- Publisher: Represents a game publisher, with properties such as Id, Name, and navigation property to a collection of Games.
- Genre: Represents a game genre, with properties such as Id, Name, and navigation property to a collection of Games.

The entity relationships between these entities are as follows:
- Game has a Genre through GenreId
- Game has a Developer through DeveloperId
- Game has a Publisher through PublisherId
- Developer has a collection of Games through DeveloperId
- Publisher has a collection of Games through PublisherId
- Genre has a collection of Games through GenreId

## Approach
I started with setting up an empty solution, then I laid out a plan for how I would structure the application's architecture 
design. When the high-level plan was ready, I created a docker-compose file to set up the database. Then I created a new
project VaporApi, added the necessary NuGet packages, configured the connection string and updated the .gitignore file.

I started with the Data Access Layer first, and created the entities and then configured the database context VaporDbContext
with fluent API. Then I made the necessary migrations and added the seed data.

Next, I created the DTOs to have clear data structures for the JSON responses. Then I created the service interfaces and
realized that before I made the service implementations, it would be better to implement the error response model, custom
exception types and global exception handler middleware using ILogger.
After that, I implemented the services implementations, starting with GenreService since it was the least complex.

DeveloperService and PublisherService are almost identical, but that is because I wanted to make the application as simple
as possible, based on the entities and DTOs modeled. In a real world application, Developer and Publisher would be more
different to each other with more different fields. For example, a Publisher would in that case also have first-party 
developers listed and a Developer under a Publisher ownership would have a foreign key to the Publisher. Instead I went
with a more barebones approach since this project is more about learning and understanding the architecture, and practice
on API/Backend development.

The biggest challenge was the GameService, since it has more complex logic and more dependencies. Since it has more endpoints,
as well as more helper methods, and is mapping the data fetched from Game entity's relations with Genre, Developer and Publisher,

One key to tackle the challenges of implementing the services was to make use of the generic type T in helper methods,
for inputs for two different data types such as CreateRequest and UpdateRequest, as well as return types. The helper meethods
make the code more readable and managable. One lesson to be learned is to make better use of inheritance and generics, 
since these are useful when the logic is fairly similar, yet somewhat complex.

The implementation of the endpoints was straightforward, since the services were already implemented. The endpoints mainly
used the service methods to perform the business logic. Afterwards I tested the endpoints with the VaporApi.http file (since
it's quicker than using Postman, and I can stay in the IDE instead of an external application). I noticed an issue with
the GetById endpoints, the problem was the queries were wrong, and I fixed it after debugging the issues. 

After the endpoints, I added the packages required for Identity and JWT authentication. The reason for choosing Identity instead 
of using a custom authentication system is because I wanted to keep the application simple, with a minimal amount of complexity,
since the main focus of this project is the actual API content and not an advanced authentication system. If that was required,
I would've added a separate project for the authentication system and a separate DB for storing the users. The main point is
is to protect the endpoints that made sense requiring authentication. With Identity and extending the DbContext with IdentityDbContext,
the new migration made created the necessary tables in the database to be used for storing users and their roles. Since I don't
use a register endpoint, I just seeded a user and an admin for testing purposes.

Then I added Swagger documentation to the application, using the Swashbuckle.AspNetCore NuGet package. I configured the Swagger 
to use JWT authentication, so that I can test the protected endpoints with Swagger as well. I did run into some issues due to the
.NET 10 framework had changed the way the Swagger UI is generated, which gave me a few red squigglies in the code, but fortunately
I did find a Stackoverflow thread that pointed to a part of the newest documentation where I saw the solution and how this updated
functions AddSecurityRequirement() and OpenApiSecurityRequirement() works.

I also added an xUnit test project to the solution, with a few unit tests for the services and an integration test for the endpoints.
I ran in a little bit of trouble with the integration test, since the environment variables wouldn't load properly, I had to
hard code a mock JWT token instead of calling the method that loaded the JWT secret key.

Lastly, I created a Postman collection and exported it to a JSON file. I used the Postman collection to test every endpoints
and make sure everything works as expected. I finished up with the README.md file that I have been filling out while I was working
on this project.