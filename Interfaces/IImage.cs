
namespace Interfaces
{
    using System;
    using Entities;

    public interface IImage
    {
        bool Upload(ImageEntity img);
        bool Get(Guid id, out ImageEntity img);
    }
}
