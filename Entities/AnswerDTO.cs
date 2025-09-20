namespace Entities
{
    using System;

    public class AnswerDTO
    {
        public AnswerDTO(Guid id, Guid questionId, string text, bool isCorrect, int number=0, ImageEntity image = null)
        {
            if (id == null)
            {
                throw new EntityBadArgumentException("id", typeof(AnswerDTO), new ArgumentNullException());
            }

            if (questionId == null)
            {
                throw new EntityBadArgumentException("testId", typeof(AnswerDTO), new ArgumentNullException());
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new EntityBadArgumentException("text", typeof(AnswerDTO), new ArgumentNullException());
            }

            this.Id = id;
            this.QuestionId = questionId;
            this.Text = text;
            this.Image = image;
            this.IsCorrect = isCorrect;
            this.Number = number;
        }

        public Guid Id { get; set; }

        public Guid QuestionId { get; set; }

        public string Text { get; set; }

        public ImageEntity Image { get; set; }

        public bool IsCorrect { get; set; }

        public int Number { get; set; }
    }
}