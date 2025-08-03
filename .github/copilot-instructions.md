**Project Language:** C#
## Common Git & GitHub Commands for Development

### Clone the repository
```
git clone <repo-url>
```

### Create a new branch
```
git checkout -b feature/your-feature-name
```

### Stage and commit changes
```
git add .
git commit -m "Your descriptive commit message"
```

### Push changes to remote
```
git push origin feature/your-feature-name
```

### Fetch and pull latest changes
```
git fetch
git pull origin main
```

### Create a pull request (using GitHub CLI)
```
gh pr create --base main --head feature/your-feature-name --title "PR Title" --body "PR description"
```

### Merge a pull request (using GitHub CLI)
```
gh pr merge <pr-number or url>
```

### View PRs and issues (using GitHub CLI)
```
gh pr list
gh issue list
```

### Delete a branch after merge
```
git branch -d feature/your-feature-name
git push origin --delete feature/your-feature-name
```
## GitHub Actions (CI/CD) Commands & Notes

You can automate build, test, and deployment using GitHub Actions. Here are common steps and commands for a .NET Azure Functions project:

### Example Workflow Steps
- Checkout code:
  ```yaml
  - uses: actions/checkout@v4
  ```
- Set up .NET:
  ```yaml
  - uses: actions/setup-dotnet@v4
    with:
      dotnet-version: '6.0.x'
  ```
- Restore dependencies:
  ```yaml
  - run: dotnet restore
  ```
- Build the project:
  ```yaml
  - run: dotnet build --no-restore --configuration Release
  ```
- Run tests (if any):
  ```yaml
  - run: dotnet test --no-build --configuration Release
  ```
- Deploy to Azure (example):
  ```yaml
  - uses: Azure/functions-action@v1
    with:
      app-name: <YOUR_FUNCTION_APP_NAME>
      package: .
      publish-profile: ${{ secrets.AZURE_FUNCTIONAPP_PUBLISH_PROFILE }}
  ```

### Notes
- Store secrets (like Azure publish profile and Cosmos DB connection) in GitHub repository secrets.
- Adjust workflow steps as needed for your environment and deployment strategy.
## Pull Request & Merging Notes

- Ensure your branch is up to date with `main` before opening a PR.
- Write clear, descriptive PR titles and summaries explaining the purpose and changes.
- Reference related issues or feature requests in the PR description.
- Add or update tests for any new features or bug fixes.
- Run `dotnet build` and `func start` locally to verify changes before submitting a PR.
- Ensure `local.settings.json` does not contain secrets before pushing (use placeholders for connection strings).
- Use meaningful commit messages and squash commits if possible before merging.
- Reviewers should check for code quality, security, and adherence to project conventions.
- After merging, pull the latest changes to your local environment.
<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->

This project is an Azure Functions C# project for a TO-DO list API. Use best practices for Azure Functions and Cosmos DB integration.

## Common Commands

### Build the project
```
dotnet build
```

### Run the Azure Functions app locally
```
func start
```

### Create a new function (if needed)
```
func new
```

### Restore NuGet packages
```
dotnet restore
```

### Run tests (if you add test projects)
```
dotnet test
```

### Set up Cosmos DB connection
Edit `local.settings.json` and set the value for `CosmosDBConnection` to your Cosmos DB connection string.

### Useful Endpoints
- `POST /todolists` - Create a new To-Do list
- `POST /todolists/{listId}/tasks` - Add a task to a list
- `GET /todolists` - Get all To-Do lists
- `GET /todolists/{listId}` - Get a specific list
- `GET /todolists/{listId}/tasks/{taskId}` - Get a specific task
- `PUT /todolists/{listId}` - Edit a list
- `PUT /todolists/{listId}/tasks/{taskId}` - Edit a task
- `DELETE /todolists/{listId}` - Delete a list
- `DELETE /todolists/{listId}/tasks/{taskId}` - Delete a task

### Notes
- Make sure you have Azure Functions Core Tools and .NET 6 SDK installed.
- Cosmos DB database and container will be created automatically if they do not exist.
