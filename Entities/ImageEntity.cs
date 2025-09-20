using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class ImageEntity
    {
        public ImageEntity(Guid id)
        {
            if (id == null)
            {
                throw new EntityBadArgumentException("image guid is null", typeof(ImageEntity), new ArgumentNullException());
            }

            this.Id = id;
        }

        public ImageEntity(Guid id, byte[] array, string mime)
        {
            if (id == null)
            {
                throw new EntityBadArgumentException("image guid is null", typeof(ImageEntity), new ArgumentNullException());
            }

            if (array == null)
            {
                throw new EntityBadArgumentException("image array is null", typeof(ImageEntity), new ArgumentNullException());
            }

            if (string.IsNullOrWhiteSpace(mime))
            {
                throw new EntityBadArgumentException("image MIME is null", typeof(ImageEntity), new ArgumentNullException());
            }

            this.Id = id;
            this.Array = array;
            this.MIME = mime;
        }

        public Guid Id { get; set; }

        public byte[] Array { get; set; }

        public string MIME { get; set; }
    }
}
