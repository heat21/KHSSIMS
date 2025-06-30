using System;
using System.Collections.Generic;
using System.Text;

namespace DAV.Application.Common;

public class ExceptionMessages
{
    public const string MessageValidation = "Message Here";
}

public class ValueNotSetException : Exception
{
    public ValueNotSetException(string message)
        : base(message)
    {

    }
}
