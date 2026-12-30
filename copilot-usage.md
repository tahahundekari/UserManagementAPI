### Task 1:

I did not use copilot for setting up the basic endpoints. I thought it would be good practice to write them myself.



### Task 2: 

Copilot identified the following issues:

1. Missing users don’t return 404 Not FoundFind returns null when there’s no match. In a Minimal API, returning null typically produces 204 No Content, not 404. That affects both GET /users/{id} and PUT /users/{id}. Return Results.NotFound() explicitly.
2. DELETE doesn’t tell the client whether anything was deleted When the user doesn’t exist, the handler silently returns. When deletion succeeds, it also doesn’t explicitly state the outcome. A clearer API returns 404 Not Found for a missing user and 204 No Content after a successful deletion.
3. POST returns 200 OK instead of 201 Created The user is created successfully, but returning 201 Created with a Location pointing to the new resource is the more appropriate REST response.
4. The in-memory list is temporary and not thread-safe Data disappears when the application restarts. Also, simultaneous requests can read or modify the List<User> and currentId at the same time, potentially causing inconsistent results or errors. Use a database or another suitable persistent store for real use; protect shared in-memory state if you keep it for a demo.
5. There’s no input validation Requests can include values such as a blank name or a negative age. Validate the request before creating or updating the user, and return a suitable 400 Bad Request response when it’s invalid.
6. Updating removes and re-adds the user This changes the user’s position in the list. It may not matter for your API, but if list order is meaningful, update the existing object instead. Also, PUT generally represents replacing the resource, so clients should send all required fields.

I then used copilot to help me fix 3, 5 and 6. For 1 and 2, it was enough to fix it myself, because it was a really fast fix. Perhaps I would use Copilot if it were for bigger APIs. And for 4, since we do not yet use databases, I decided to ignore this, as this is not an issue that is within the scope of this course.


### Tash 3:

Copilot helped me define a proper middleware pipeline. Which I then used to get individual implementations from Copilot for each middleware in the pipeline order. It mainly helped me used built-in Middlewares and explain the authentication process to me.

After each middleware was added, I tested whether it worked as intended. At this point, copilot helped me debug when it did not. An example of this was the logging middleware that did not log anything. Copilot suggested that I add the Middleware to the `application.json` at the Info logging level.