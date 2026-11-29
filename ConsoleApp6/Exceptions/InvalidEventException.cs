using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityEventsConsole.Exceptions
{
    public class InvalidEventException : Exception
    {
        public InvalidEventException(string message)
            : base(message)
        {
        }
    }
}
