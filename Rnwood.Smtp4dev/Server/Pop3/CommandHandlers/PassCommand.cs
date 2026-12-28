namespace Rnwood.Smtp4dev.Server.Pop3.CommandHandlers
{
	using System;
	using System.Linq;
	using System.Threading;
	using System.Threading.Tasks;
	using Rnwood.Smtp4dev.Server.Pop3;

	internal class PassCommand : ICommandHandler
	{
		public Task ExecuteAsync(Pop3SessionContext context, string argument, CancellationToken cancellationToken)
		{
			if (string.IsNullOrEmpty(context.Username) || string.IsNullOrEmpty(argument))
			{
				return context.WriteLineAsync("-ERR Authentication failed");
			}

			// Without this, any password would give access to the mailbox of the named user.
			if (context.Options.AuthenticationRequired)
			{
				var user = context.Options.Users?.FirstOrDefault(u =>
					string.Equals(u.Username, context.Username, StringComparison.OrdinalIgnoreCase));
				if (user == null || !string.Equals(argument, user.Password, StringComparison.Ordinal))
				{
					return context.WriteLineAsync("-ERR Authentication failed");
				}
			}

			context.Authenticated = true;
			return context.WriteLineAsync("+OK Authentication successful");
		}
	}
}
