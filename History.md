
# Project History: TO-DO List Azure Functions

This file documents the step-by-step process for creating the TO-DO List Azure Functions project, with clarifications for each step so you can learn and repeat the process yourself.

## 1. Project Initialization
- **Install Azure Functions Core Tools:**
  ```
  npm install -g azure-functions-core-tools@4 --unsafe-perm true
  ```
  This installs the Azure Functions Core Tools globally, which are required to scaffold and run Azure Functions projects locally.
  ```
  dotnet new classlib -n PersonalProgram
  cd PersonalProgram
  ```
  This creates a new .NET class library project, which you can use as a base for your Azure Functions app.
  ```
  func init . --worker-runtime dotnet --target-framework net6.0
  ```
  This command sets up the basic structure for an Azure Functions app using C# and .NET 6.
**Create a new .NET project (optional but recommended for structure):**
  ```
  dotnet new classlib -n PersonalProgram --framework net8.0
  cd PersonalProgram
  ```
  This creates a new .NET class library project targeting .NET 8.0, which you can use as a base for your Azure Functions app.
**Initialize an Azure Functions project in C# (.NET 8):**
  ```
  func init . --worker-runtime dotnet --target-framework net8.0
  ```
  This command sets up the basic structure for an Azure Functions app using C# and .NET 8.

- **Create an HTTP-triggered function for the TO-DO API:**
  ```
  func new --name TodoFunction --template "Http trigger" --authlevel anonymous
  ```
  This creates a new function that responds to HTTP requests, which is perfect for building APIs.

## 3. Add Models
- **Add C# classes for `TodoList` and `TodoTask` in a `Models` folder:**
  These classes define the structure of your data (what a to-do list and a task look like in code).

## 4. Implement CRUD Logic
- **Update the function to support:**
  - Creating a to-do list (POST)
  - Adding tasks to a list (POST)
  - Editing lists and tasks (PUT)
  - Deleting lists and tasks (DELETE)
  - Retrieving lists and tasks (GET)
  This makes your API fully functional for all basic operations.

## 5. Integrate Cosmos DB
- **Install the Cosmos DB SDK:**
  ```
  dotnet add package Microsoft.Azure.Cosmos
  ```
  This allows your app to connect to Azure Cosmos DB for persistent storage.
- **Update the function to use Cosmos DB for storage:**
  Replace any in-memory storage with Cosmos DB SDK calls so your data is saved in the cloud.
- **Add a `CosmosDBConnection` string to `local.settings.json`:**
  This is where you put your Cosmos DB connection string for local development.

## 6. Add Documentation and Instructions
- **Update `README.md` with getting started, build, run, and deployment instructions:**
  This helps you and others understand how to use and contribute to the project.
- **Add `.github/copilot-instructions.md` for Copilot and development guidance:**
  This file provides custom instructions for GitHub Copilot to generate better code suggestions.

## 7. Version Control
- **Initialize a git repository:**
  ```
  git init
  ```
  This lets you track changes, collaborate, and back up your code.
- **Add, commit, and push code to a remote repository:**
  This makes your code available on GitHub or another git hosting service.

## 8. Testing and Running
- **Build and run the project locally:**
  ```
  dotnet build
  func start
  ```
  This ensures your code compiles and your functions run as expected.
- **Test endpoints using Postman or curl:**
  This helps you verify that your API works as intended.

## 9. (Optional) CI/CD
- **Add a GitHub Actions workflow for automated build, test, and deployment:**
  This automates your development workflow and helps catch issues early.

---

### How to Clone and Run This Project Yourself
1. **Clone the repo:**
   ```
   git clone <repo-url>
   cd <repo-folder>
   ```
2. **Restore dependencies:**
   ```
   dotnet restore
   ```
3. **Set up your `local.settings.json` with your Cosmos DB connection string.**
4. **Build and run the project locally.**
5. **Test the API endpoints as described above.**

Happy coding!
