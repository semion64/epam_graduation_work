using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLL;
using System.Drawing;
using Entities;

namespace UIWeb.Helper
{
    public static class SiteHelper
    {
        public const int MaxTextLength = 2500;

        public const int MaxNameLength = 255;

        private static Logic logi;

        public static Logic logic 
        {
            get
            {
                if (SiteHelper.logi == null)
                {
                    SiteHelper.logi = new Logic();
                }

                return SiteHelper.logi;
            }
        }

        public static bool CheckRole(Guid userId, Roles role = Roles.Admin)
        {
            foreach (var item in SiteHelper.logic.User.GetRoles(userId))
            {
                if (item == role)
                {
                    return true;
                }
            }

            return false;
        }
        
        public static bool CheckCurseForAdmin(Guid course, Guid user)
        {
            return true;
        }

        public static bool CheckTestForAdmin(Guid test, Guid user)
        {
            return true;
        }

        public static bool CheckQuestionForAdmin(Guid test, Guid user)
        {
            return true;
        }

        public static bool CheckAnswerForAdmin(Guid test, Guid user)
        {
            return true;
        }

        /// <summary>
        /// Scales an image proportionally.  Returns a bitmap.
        /// </summary>
        /// <param name="image"></param>
        /// <param name="maxWidth"></param>
        /// <param name="maxHeight"></param>
        /// <returns></returns>
        static public Bitmap ScaleImage(Image image, int maxWidth, int maxHeight)
        {
            if (image.Width < maxWidth && image.Height < maxHeight)
            {
                return new Bitmap(image);
            }

            var ratioX = (double)maxWidth / image.Width;
            var ratioY = (double)maxHeight / image.Height;
            var ratio = Math.Min(ratioX, ratioY);

            var newWidth = (int)(image.Width * ratio);
            var newHeight = (int)(image.Height * ratio);

            var newImage = new Bitmap(newWidth, newHeight);
            Graphics.FromImage(newImage).DrawImage(image, 0, 0, newWidth, newHeight);
            Bitmap bmp = new Bitmap(newImage);

            return bmp;
        }
    }
}