namespace Entities
{
    using System;

    public class EntityException : Exception
    {
        public EntityException(string message, Type entityType) : base(message)
        {
            this.EntityType = entityType;
            this.Date = DateTime.Now;
        }

        public EntityException(string message, Type entityType, Exception inner) : base(message, inner)
        {
        }

        public Type EntityType { get; }

        public DateTime Date { get; }
    }

    public class EntityBadArgumentException : EntityException
    {
        public EntityBadArgumentException(string message, Type entityType) : base(message, entityType)
        {
        }

        public EntityBadArgumentException(string message, Type entityType, Exception inner) : base(message, entityType, inner)
        {
        }
    }
}
