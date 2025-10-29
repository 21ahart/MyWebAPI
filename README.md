# MyWebAPI

This is a simple .NET WebAPI project that demonstrates how to create a RESTful API. 

## Project Structure

- **Controllers**: Contains the API controllers.
  - `MyNameController.cs`: A controller that returns a JSON object with a name.
  
- **Models**: Intended for model classes (currently empty).

- **Properties**: Contains project properties, including launch settings.

- **appsettings.Development.json**: Configuration settings for the development environment.

- **appsettings.json**: General configuration settings for the application.

- **MyWebAPI.csproj**: Project file that defines the project configuration, dependencies, and build settings.

- **Program.cs**: Entry point of the application that sets up the host and runs the web application.

- **Startup.cs**: Configures services and the app's request pipeline.

## Getting Started

1. Clone the repository:
   ```
   git clone <repository-url>
   ```

2. Navigate to the project directory:
   ```
   cd MyWebAPI
   ```

3. Restore the dependencies:
   ```
   dotnet restore
   ```

4. Run the application:
   ```
   dotnet run
   ```

5. Access the API endpoint:
   ```
   GET /api/myname
   ```

## License

This project is licensed under the MIT License.