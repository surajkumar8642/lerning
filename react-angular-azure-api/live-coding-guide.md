# Live Coding Guide: React, Angular, and Azure APIs

## 1. Create the workspace

```powershell
mkdir react-angular-azure-api-live
cd react-angular-azure-api-live
dotnet new web -n BackendApi
npm create vite@latest react-client -- --template react
ng new angular-client --routing --style css
```

Install and run the frontend projects:

```powershell
cd react-client
npm install
npm run dev
```

In another terminal:

```powershell
cd angular-client
ng serve
```

Say: “We have two clients, but both should call a backend API. The browser should not call Azure OpenAI with a secret key.”

## 2. Create a simple ASP.NET Core API

Replace `BackendApi/Program.cs` with:

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();
app.UseCors("Frontend");

app.MapGet("/api/hello", () => Results.Ok(new
{
    message = "Hello from ASP.NET Core"
}));

app.Run("http://localhost:5000");
```

Run it:

```powershell
dotnet run --project BackendApi
```

Test it:

```powershell
curl http://localhost:5000/api/hello
```

## 3. Call the API from React

In React, use:

```javascript
const response = await fetch('http://localhost:5000/api/hello');
const data = await response.json();
console.log(data.message);
```

Add loading and error state before displaying the result.

## 4. Call the API from Angular

Import `provideHttpClient()` in the Angular application configuration, then inject `HttpClient` into a service:

```typescript
constructor(private http: HttpClient) {}

getMessage() {
  return this.http.get<{ message: string }>(
    'http://localhost:5000/api/hello'
  );
}
```

Subscribe from the component and display the response.

## 5. Add Azure OpenAI behind the backend

Set configuration on the backend machine, never in frontend code:

```powershell
$env:AZURE_OPENAI_ENDPOINT="https://your-resource.openai.azure.com/"
$env:AZURE_OPENAI_API_KEY="your-secret-key"
$env:AZURE_OPENAI_DEPLOYMENT="your-deployment-name"
```

Register an `IAzureOpenAIService`, add a backend `/api/chat` endpoint, and have React and Angular call that endpoint.

## 6. Add an Azure Function endpoint

Create a separate Function project or Function App with an HTTP-triggered function. The function should read its Azure settings from application configuration and return a JSON response. The frontend calls the Function URL, or the ASP.NET Core API can call the Function server-to-server.

## 7. Final testing

Test each layer in order:

1. Open `/api/hello` directly.
2. Call it from React.
3. Call it from Angular.
4. Test `/api/chat` with a backend-only key.
5. Test the Azure Function URL.
6. Confirm no secret appears in browser DevTools or frontend source.
