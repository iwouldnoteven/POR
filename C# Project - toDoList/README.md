# README for Task Tracker (ASP.NET Core and JSON Storage)


## Overview
This project is a lightweight, full-stack Task Management application built with ASP.NET Core. It demonstrates the implementation of a RESTful API using the Controller-based pattern, asynchronous JavaScript for frontend-backend communication, and persistent data storage using JSON. It is designed to showcase clean API design and the ability to bridge a modern web interface with a .NET backend.

## Features
- **Task Creation:** Dynamically add new tasks with an automatically incremented ID system.

- **Real-Time Updates:** Mark tasks as completed or pending directly from the UI using PUT requests.

- **Task Deletion:** Remove specific tasks from the list via a dedicated DELETE endpoint.

- **Persistent Storage:** Tasks are saved to a tasks.json file, ensuring data survives application restarts.

- **Responsive UI:** A dark-themed, CSS-flexbox-powered interface for a modern user experience.

- **Static File Hosting:** Configured to serve HTML and CSS directly from the ASP.NET middleware pipeline.

## Data Storage
- This project uses JSON-based file storage for simplicity and portability.

- The repository includes a tasks.json file to store task objects containing Id, Title, and IsDone states.

- Automatic Initialization: If tasks.json is missing, the system automatically initializes a new list upon the first request.

## How to Use
1. Launch the Backend: Run the application using the .NET CLI or Visual Studio.

1. Access the UI: Navigate to the root URL (e.g., https://localhost:5001) to load the task tracker interface.

1. Manage Tasks: - Enter a title and click Add Task to trigger a POST request.

    - Click the Checkbox to toggle the "Done" status via a PUT request.

    - Click Delete to remove a task via a DELETE request.

## API Endpoints
All requests are routed through /api/tasks:

- GET /api/tasks: Returns a list of all current tasks.

- POST /api/tasks: Accepts a task object and assigns a new ID.

- PUT /api/tasks/{id}: Toggles the IsDone boolean for the specified task.

- DELETE /api/tasks/{id}: Permanently removes the task with the matching ID.

## Code Structure
- TasksController.cs: Contains the logic for loading/saving JSON data and handling all CRUD operations.

- Program.cs: Configures the web builder, maps controllers, and sets up the static file server for the frontend.

- index.html: A single-page application (SPA) frontend using the native fetch API for asynchronous updates.

- tasks.json: The flat-file database used to persist task data.

## How to Run
1. Ensure the .NET SDK (6.0 or later) is installed on your machine.

2. Open a terminal in the project root directory.

3. Run the command: dotnet run.

4. Open your browser and go to the localhost address provided in the terminal output.

5. The application will automatically serve index.html and begin communicating with the API.
