# React, Angular, and Azure API Calls

This project teaches how to create React and Angular frontends that call APIs securely.

## Architecture

```text
React or Angular
        |
        v
ASP.NET Core API or Azure Function
        |
        v
Azure OpenAI or another Azure service
```

Never place Azure API keys in React or Angular source code. Browser code is public. Put Azure credentials in the backend or Azure Function configuration.

## Resources

- [live-coding-guide.md](live-coding-guide.md): command-by-command lesson
- [security.md](security.md): CORS, secrets, environment variables, and API keys
- [frontend-examples/](frontend-examples/): React and Angular API-call examples
- [03-aspnetcore-api/](03-aspnetcore-api/): secure backend proxy
- [04-azure-openai/](04-azure-openai/): Azure OpenAI service code
- [05-azure-functions/](05-azure-functions/): Azure Function HTTP endpoint
