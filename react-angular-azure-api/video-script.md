# Video Script: React, Angular, and Azure API Calls

## Opening

Today we will create both a React application and an Angular application. Both frontends will call the same backend API. Then we will connect the backend to Azure OpenAI and create an Azure Function HTTP endpoint.

## Security first

The browser is public. Therefore, Azure API keys must never be placed in React or Angular code. The safe architecture is browser to backend, then backend to Azure.

## React

We create the React project with Vite, add a button, call the ASP.NET Core endpoint with `fetch`, and show loading, success, and error states.

## Angular

We create the Angular project, enable `HttpClient`, put the request in an injectable service, and call that service from the component.

## Backend

The ASP.NET Core API owns the Azure credentials and configures CORS for the local React and Angular origins.

## Azure OpenAI

The backend reads the endpoint, API key, and deployment name from configuration. The frontend calls our backend, never Azure OpenAI directly.

## Azure Functions

An HTTP-triggered Azure Function can also act as a small API endpoint. It reads settings from Function App configuration and returns JSON to the frontend.

## Closing

The important pattern is reusable: create the frontend, call your own API, keep secrets on the server, validate requests, and then call Azure services from trusted backend code.
