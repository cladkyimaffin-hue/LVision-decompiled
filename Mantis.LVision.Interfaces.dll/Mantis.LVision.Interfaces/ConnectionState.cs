using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Mantis.LVision.Interfaces;

public class ConnectionState
{
	public class ConnectionException : Exception
	{
		public ConnectionException(string msg)
			: base(msg)
		{
		}
	}

	private int _ConnectionState;

	private string _ConnectionMessage;

	public ConnectionState()
	{
		_ConnectionState = 987654;
	}

	public void SetConnectionState(int state, string code, string msg)
	{
		if (Operators.CompareString(code, "_)(!@#$$@!DJN<.>+!Al3x", TextCompare: false) == 0)
		{
			_ConnectionState = state;
			_ConnectionMessage = msg;
		}
	}

	public bool IsConnected()
	{
		if (_ConnectionState == 987654)
		{
			return true;
		}
		if (Operators.CompareString(_ConnectionMessage, string.Empty, TextCompare: false) != 0)
		{
			throw new ConnectionException(_ConnectionMessage);
		}
		return false;
	}
}
