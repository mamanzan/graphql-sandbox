using GraphQLSandbox.Queries;
using HotChocolate.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

//var tenantId = builder.Configuration["AzureAd:TenantId"];
//var clientId = builder.Configuration["AzureAd:ClientId"];
// Add Azure AD authentication


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

// Token events, added on top of the defaults hence "PostConfigure")
builder.Services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
{
	var originalOnAuthenticationFailed = options.Events.OnAuthenticationFailed;
	options.Events.OnAuthenticationFailed = async context =>
	{
		// Your custom logic
		Console.WriteLine("Custom: Authentication failed: " + context.Exception.Message);

		// Call the original handler (if any)
		if (originalOnAuthenticationFailed != null)
			await originalOnAuthenticationFailed(context);
	};

	var originalOnTokenValidated = options.Events.OnTokenValidated;
	options.Events.OnTokenValidated = async context =>
	{
		// Your custom logic
		var claims = context.Principal.Claims.Select(c => $"{c.Type}: {c.Value}");
		Console.WriteLine("Token validated with claims: " + string.Join(", ", claims));
		Console.WriteLine("Custom: Token validated successfully.");

		// Call the original handler (if any)
		if (originalOnTokenValidated != null)
			await originalOnTokenValidated(context);
	};
});



builder.Services.AddAuthorization(options =>
{
	options.AddPolicy("IsUser", policy =>
	policy.RequireClaim("http://schemas.microsoft.com/identity/claims/scope", "External.GraphQL.Read External.GraphQL.Write IFS_External_Project_User"));
});

// Add services to the container.
builder.Services.AddGraphQLServer()
	.AddAuthorization() //For the Hotchocolate.AspNetCore.Authorization
	.AddQueryType(q => q.Name("Query")) // Set the root query type name, can only be donce once
	.AddTypeExtension<BasicQueries>()
	.InitializeOnStartup();


var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
//Needs to be Embedded otherwise it uses a CDN which is blocked
app.MapGraphQL()
	.WithOptions(new GraphQLServerOptions() { Tool = { ServeMode = GraphQLToolServeMode.Embedded } });


// Configure the HTTP request pipeline.
app.UseHttpsRedirection();


app.Run();



#region Catch token events
//builder.Services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
//{
//	options.Events = new JwtBearerEvents
//	{
//		OnAuthenticationFailed = context =>
//		{
//			Console.WriteLine("Authentication failed: " + context.Exception.Message);
//			return Task.CompletedTask;
//		},
//		OnTokenValidated = context =>
//		{
//			Console.WriteLine("Token validated successfully.");
//			return Task.CompletedTask;
//		}
//	};
//});
#endregion

#region AddJwtBearer
//.AddJwtBearer(options =>
//{
//	options.Authority = $"https://login.microsoftonline.com/{tenantId}/v2.0";
//	options.Audience = $"api://{clientId}";

//	options.TokenValidationParameters.ValidIssuer = $"https://login.microsoftonline.com/{tenantId}/v2.0";
//	options.TokenValidationParameters.ValidAudiences = new[] { clientId };

//	options.Events = new JwtBearerEvents
//	{
//		OnAuthenticationFailed = context =>
//		{
//			Console.WriteLine("Authentication failed: " + context.Exception.Message);
//			return Task.CompletedTask;
//		},
//		OnTokenValidated = context =>
//		{
//			Console.WriteLine("Token validated successfully.");
//			return Task.CompletedTask;
//		}
//	};
//});
#endregion