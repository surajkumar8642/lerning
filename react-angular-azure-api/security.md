# Frontend and Azure API Security

## Never put secrets in frontend code

React and Angular code is downloaded by the browser. Do not put an Azure OpenAI key in:

- React or Angular source files
- `VITE_*` values that are secrets
- Angular environment files committed to Git
- Browser local storage
- Query-string parameters

## Recommended flow

```text
Browser -> Your backend -> Azure OpenAI
```

The backend stores the endpoint, deployment name, and API key in environment variables, managed identity, Azure Key Vault, or App Service configuration.

## CORS

CORS should allow only known frontend origins in production. `AllowAnyOrigin()` is convenient for a demo but is not a production security policy.

## Authentication

For production, protect the backend or Function with authentication and authorization. Validate request size, rate-limit expensive AI calls, and avoid returning internal exception details.

## Configuration names

```text
AZURE_OPENAI_ENDPOINT
AZURE_OPENAI_API_KEY
AZURE_OPENAI_DEPLOYMENT
```
