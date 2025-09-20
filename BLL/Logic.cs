namespace BLL
{
    using System;
    using System.Configuration;

    using AwardDBDAL;
    using DBDAL;
    using Interfaces;

    public class Logic
    {
        private IUserDAL userDal;
        private ICourseDAL courseDal;
        private ITestDAL testDal;
        private IQuestionDAL questDal;
        private IAnswerDAL answerDal;
        private IPassedDAL passedDal;

        public Logic()
        {
            try
            {
                string s = ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                this.userDal = new UserDBDAL(s);
                this.courseDal = new CourseDBDAL(s);
                this.Image = new ImageDBDAL(s);
                this.testDal = new TestDBDAL(s);
                this.questDal = new QuestionDBDAL(s);
                this.answerDal = new AnswerDBDAL(s);
                this.passedDal = new PassedDBDAL(s);


                this.Test = new TestBLL(this.testDal);
                this.User = new UserBLL(this.userDal);
                this.Course = new CourseBLL(this.courseDal);
                this.Passed = new PassedBLL(this.passedDal);

                this.Question = new QuestionBLL(this.questDal);
                this.Answer = new AnswerBLL(this.answerDal);
            }
            catch (Exception ex)
            {
                throw new BLLLoadDALException("exception in loading DAL", ex);
            }
        }

        public UserBLL User { get; private set; }

        public CourseBLL Course { get; private set; }

        public IImage Image { get; private set; }

        public TestBLL Test { get; private set; }

        public QuestionBLL Question { get; private set; }

        public AnswerBLL Answer { get; private set; }

        public PassedBLL Passed { get; private set; }
    }
}
