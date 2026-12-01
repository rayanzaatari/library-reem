using System;

namespace LibrarySystem.Domain
{
    public class DomainException : Exception
    {
        public string ErrorCode { get; private set; }

        public DomainException(string errorCode, string message) : base(message)
        {
            ErrorCode = errorCode;
        }
    }
}
