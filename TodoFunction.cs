using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Microsoft.Azure.Cosmos;

namespace PersonalProgram
{
    public static class TodoFunction
    {
        // In-memory store for demo (commented out for Cosmos DB integration)
        // private static readonly List<Models.TodoList> todoLists = new();

        [FunctionName("TodoFunction")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", "put", "delete", Route = "todolists/{listId?}/tasks/{taskId?}")] HttpRequest req,
            string listId,
            string taskId,
            ILogger log)
        {
            string method = req.Method.ToLower();
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            log.LogInformation($"HTTP {method} request for listId={listId}, taskId={taskId}");

            // Ensure request content-type is application/json
            if (!string.Equals(req.ContentType, "application/json", StringComparison.OrdinalIgnoreCase) &&
                (method == "post" || method == "put"))
            {
                return new ContentResult { StatusCode = 415, Content = "Content-Type must be application/json", ContentType = "application/json" };
            }

            // Cosmos DB SDK setup
            string connectionString = Environment.GetEnvironmentVariable("CosmosDBConnection");
            var cosmosClient = new CosmosClient(connectionString);
            var container = cosmosClient.GetContainer("TodoDb", "TodoLists");

            switch (method)
            {
                case "post":
                    if (string.IsNullOrEmpty(listId))
                    {
                        // Create new ToDo list
                        var newList = JsonConvert.DeserializeObject<Models.TodoList>(requestBody);
                        newList.Id = Guid.NewGuid().ToString();
                        await container.CreateItemAsync(newList, new PartitionKey(newList.Id));
                        return new JsonResult(newList) { StatusCode = 200 };
                    }
                    else
                    {
                        // Add task to existing list
                        try
                        {
                            var response = await container.ReadItemAsync<Models.TodoList>(listId, new PartitionKey(listId));
                            var list = response.Resource;
                            var newTask = JsonConvert.DeserializeObject<Models.TodoTask>(requestBody);
                            newTask.Id = Guid.NewGuid().ToString();
                            list.Tasks.Add(newTask);
                            await container.ReplaceItemAsync(list, list.Id, new PartitionKey(list.Id));
                            return new JsonResult(list) { StatusCode = 200 };
                        }
                        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return new ContentResult { StatusCode = 404, Content = "Not Found", ContentType = "application/json" };
                        }
                    }
                case "delete":
                    if (!string.IsNullOrEmpty(listId) && string.IsNullOrEmpty(taskId))
                    {
                        // Delete entire list
                        try
                        {
                            await container.DeleteItemAsync<Models.TodoList>(listId, new PartitionKey(listId));
                            return new ContentResult { StatusCode = 200, Content = "{}", ContentType = "application/json" };
                        }
                        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return new NotFoundResult();
                        }
                    }
                    else if (!string.IsNullOrEmpty(listId) && !string.IsNullOrEmpty(taskId))
                    {
                        // Delete a task from a list
                        try
                        {
                            var response = await container.ReadItemAsync<Models.TodoList>(listId, new PartitionKey(listId));
                            var list = response.Resource;
                            var removed = list.Tasks.RemoveAll(t => t.Id == taskId);
                            if (removed > 0)
                            {
                                await container.ReplaceItemAsync(list, list.Id, new PartitionKey(list.Id));
                                return new ContentResult { StatusCode = 200, Content = "{}", ContentType = "application/json" };
                            }
                            else
                            {
                                return new ContentResult { StatusCode = 404, Content = "Not Found", ContentType = "application/json" };
                            }
                        }
                        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return new NotFoundResult();
                        }
                    }
                        return new ContentResult { StatusCode = 400, Content = "Bad Request", ContentType = "application/json" };
                case "get":
                    if (string.IsNullOrEmpty(listId))
                    {
                        // Get all lists
                        var query = container.GetItemQueryIterator<Models.TodoList>("SELECT * FROM c");
                        var results = new System.Collections.Generic.List<Models.TodoList>();
                        while (query.HasMoreResults)
                        {
                            var response = await query.ReadNextAsync();
                            results.AddRange(response);
                        }
                        return new JsonResult(results) { StatusCode = 200 };
                    }
                    else if (!string.IsNullOrEmpty(listId) && string.IsNullOrEmpty(taskId))
                    {
                        // Get a specific list
                        try
                        {
                            var response = await container.ReadItemAsync<Models.TodoList>(listId, new PartitionKey(listId));
                            return new JsonResult(response.Resource) { StatusCode = 200 };
                        }
                        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return new ContentResult { StatusCode = 404, Content = "Not Found", ContentType = "application/json" };
                        }
                    }
                    else if (!string.IsNullOrEmpty(listId) && !string.IsNullOrEmpty(taskId))
                    {
                        // Get a specific task in a list
                        try
                        {
                            var response = await container.ReadItemAsync<Models.TodoList>(listId, new PartitionKey(listId));
                            var list = response.Resource;
                            var task = list.Tasks.Find(t => t.Id == taskId);
                            return task != null
                                ? new JsonResult(task) { StatusCode = 200 }
                                : new ContentResult { StatusCode = 404, Content = "Not Found", ContentType = "application/json" };
                        }
                        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return new NotFoundResult();
                        }
                    }
                        return new ContentResult { StatusCode = 400, Content = "Bad Request", ContentType = "application/json" };
                case "put":
                    if (!string.IsNullOrEmpty(listId) && string.IsNullOrEmpty(taskId))
                    {
                        // Edit a list
                        try
                        {
                            var response = await container.ReadItemAsync<Models.TodoList>(listId, new PartitionKey(listId));
                            var list = response.Resource;
                            var updatedList = JsonConvert.DeserializeObject<Models.TodoList>(requestBody);
                            list.Name = updatedList.Name;
                            await container.ReplaceItemAsync(list, list.Id, new PartitionKey(list.Id));
                            return new JsonResult(list) { StatusCode = 200 };
                        }
                        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return new ContentResult { StatusCode = 404, Content = "Not Found", ContentType = "application/json" };
                        }
                    }
                    else if (!string.IsNullOrEmpty(listId) && !string.IsNullOrEmpty(taskId))
                    {
                        // Edit a task in a list
                        try
                        {
                            var response = await container.ReadItemAsync<Models.TodoList>(listId, new PartitionKey(listId));
                            var list = response.Resource;
                            var task = list.Tasks.Find(t => t.Id == taskId);
                            if (task == null) return new NotFoundResult();
                            var updatedTask = JsonConvert.DeserializeObject<Models.TodoTask>(requestBody);
                            task.Title = updatedTask.Title;
                            task.Description = updatedTask.Description;
                            task.IsCompleted = updatedTask.IsCompleted;
                            await container.ReplaceItemAsync(list, list.Id, new PartitionKey(list.Id));
                            return new JsonResult(task) { StatusCode = 200 };
                        }
                        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                        {
                            return new ContentResult { StatusCode = 404, Content = "Not Found", ContentType = "application/json" };
                        }
                    }
                    return new ContentResult { StatusCode = 400, Content = "Bad Request", ContentType = "application/json" };
                default:
                    return new ContentResult { StatusCode = 400, Content = "Bad Request", ContentType = "application/json" };
            }
        }
    }
}
