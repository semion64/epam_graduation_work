namespace Entities
{
    using System;

    public class QuestionDTO
    {
        public QuestionDTO(Guid id, Guid testId, string text, byte type, int number=0, byte weight = 1, ImageEntity image = null)
        {
            if (id == null)
            {
                throw new EntityBadArgumentException("id", typeof(QuestionDTO), new ArgumentNullException());
            }

            if (testId == null)
            {
                throw new EntityBadArgumentException("testId", typeof(QuestionDTO), new ArgumentNullException());
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new EntityBadArgumentException("text", typeof(QuestionDTO), new ArgumentNullException());
            }

            this.Id = id;
            this.TestId = testId;
            this.Weight = weight;
            this.Text = text;
            this.Type = type;
            this.Number = number;
            this.Image = image;
        }

        public Guid Id { get; set; }

        public Guid TestId { get; set; }

        public string Text { get; set; }

        public int Weight { get; set; }

        public ImageEntity Image { get; set; }

        public byte Type { get; private set; }

        public int Number { get; set; }
    }
}
