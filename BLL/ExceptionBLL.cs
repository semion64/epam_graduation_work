namespace BLL
{
    using System;

    public class ExceptionBLL : Exception
    {
        public ExceptionBLL(String message) : base(message)
        {
        }

        public ExceptionBLL(String message, Exception inner) : base(message, inner)
        {
        }
    }

    public class BLLLoadDALException : ExceptionBLL
    {
        public BLLLoadDALException(String message) : base(message)
        {
        }

        public BLLLoadDALException(String message, Exception inner) : base(message, inner)
        {
        }
    }

    public class BLLCastException : ExceptionBLL
    {
        public BLLCastException(String message) : base(message)
        {
        }

        public BLLCastException(String message, Exception inner) : base(message, inner)
        {
        }
    }

    public class BLLArgumentException : ExceptionBLL
    {
        public BLLArgumentException(String message) : base(message)
        {
        }

        public BLLArgumentException(String message, Exception inner) : base(message, inner)
        {
        }
    }

    public class BLLAlreadyExistsException : ExceptionBLL
    {
        public BLLAlreadyExistsException(String message) : base(message)
        {
        }

        public BLLAlreadyExistsException(String message, Exception inner) : base(message, inner)
        {
        }
    }

    public class BLLTooShortException : ExceptionBLL
    {
        public BLLTooShortException(String message) : base(message)
        {
        }
    }
}
