

using HotChocolate.Authorization;

namespace GraphQLSandbox.Queries
{
	[ExtendObjectType("Query")]
	[Authorize]
	public class BasicQueries
	{
		[Authorize(Policy = "IsUser")]
		public string HelloWorld() => "Hello, World!";
		public string HelloZano() => "Hello, Zano!";
	}
}
