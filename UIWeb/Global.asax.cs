namespace UIWeb
{
    using System;
    using System.Data.SqlClient;
    using System.Configuration;
    using Helper;
    using Entities;
    using Interfaces;

    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
            /*
             *    Create admin if require
             */
            int x = 0;
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString))
                {
                    SqlCommand comCheckAdmin = new SqlCommand(@"SELECT COUNT([dbo].[Roles].Id_User) FROM [dbo].[Roles] WHERE [dbo].[Roles].[Role]=@Admin", conn);
                    comCheckAdmin.Parameters.AddWithValue("Admin", Roles.SuperAdmin);
                    conn.Open();
                    var reader = comCheckAdmin.ExecuteReader();
                    reader.Read();
                    x = (int)reader[0];
                    reader.Close();
                }

                if (x <= 0)
                {
                    Guid idUser = Guid.NewGuid();
                    SiteHelper.logic.User.RegistUser(
                        new UserDTO(idUser, "admin", "admin", DateTime.Now.AddDays(-1), null, new UserLogin("admin", new byte[] { 0 })),
                        "admin",
                        "12345",
                        Roles.User);
                    SiteHelper.logic.User.SetRole(idUser, Roles.Admin);
                    SiteHelper.logic.User.SetRole(idUser, Roles.SuperAdmin);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("global assax init exception", ex);
            }
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
    }
}