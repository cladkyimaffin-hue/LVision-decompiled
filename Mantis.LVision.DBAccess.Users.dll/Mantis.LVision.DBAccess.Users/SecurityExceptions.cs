using System;

namespace Mantis.LVision.DBAccess.Users;

public class SecurityExceptions
{
	public class LicenceWrongVersionException : Exception
	{
	}

	public class LicenceNotAvailableException : Exception
	{
	}

	public class GeneralException : Exception
	{
	}

	public class MissingKeyException : Exception
	{
	}

	public class InvalidKeyException : Exception
	{
	}

	public class ExpiredKeyException : Exception
	{
	}

	public class LicenceViolationException : Exception
	{
	}
}
