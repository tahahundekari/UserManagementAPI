### Authentication
Copy the `example.env` file and rename it to `.env`.
Here you can add tokens that you would like to use separated by commas.
For example:
```bash
AUTH_TOKENS=token1,token2,token3
```
In the app, while making a request, you will set the `Bearer Token` as one of the valid tokens.
