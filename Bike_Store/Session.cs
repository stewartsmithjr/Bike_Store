using System;

namespace Bike_Store
{
    public static class Session
    {
        public static string Username { get; set; }

        public static string DisplayUserName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Username))
                    return Username;
                return Environment.UserDomainName + "\\" + Environment.UserName;
            }
        }
    }
}
