var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Run(async (context) =>
{
    if (context.Request.Path == "/api")
    {
        var query = context.Request.Query;
        if (query.ContainsKey("data"))
        {
            var inputString = query["data"].ToString();
            if (!string.IsNullOrEmpty(inputString))
            {
                await context.Response.WriteAsync($"Length of input string is {inputString.Length}");
            }
            else
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Query parameter 'data' is empty.");
            }
        }
        else
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("Query parameter 'data' is missing.");
        }
    }
    else
    {
        context.Response.StatusCode = 404;
        await context.Response.WriteAsync("Endpoint not found.");
    }
});

app.Run();
