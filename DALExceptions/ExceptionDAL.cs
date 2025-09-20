namespace DALException
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class DALException : Exception
    {
        public DALException(string message) : base(message)
        {
        }

        public DALException(string message, Exception inner) : base(message, inner)
        {
        }
    }

    public class DALArgumentException : DALException
    {
        public DALArgumentException(string message) : base(message, new ArgumentException())
        {
        }
    }

    public class DALInputException : DALException
    {
        public DALInputException(string message) : base(message)
        {
        }

        public DALInputException(string message, Exception inner) : base(message, inner)
        {
        }
    }

    public class DALOutputException: DALException
    {
        public DALOutputException(string message) : base(message)
        {
        }

        public DALOutputException(string message, Exception inner) : base(message, inner)
        {
        }
    }

    public class DALIncorrectPropertiesException : DALInputException
    {
        public DALIncorrectPropertiesException() : base("incorrect value of properties")
        {
        }
    }

    public class DALNotExistsException : DALException
    {
        public DALNotExistsException(string message) : base(message)
        {
        }
    }

    public class DALInitializingException : DALException
    {
        public DALInitializingException(string message) : base(message)
        {
        }
    }
}
