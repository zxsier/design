using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Org
{
    public static class CurrentUser
    {
        public static int UserId { get; set; }
        public static string Username { get; set; }
        public static int RoleId { get; set; }

        public static void Clear()
        {
            UserId = 0;
            Username = null;
            RoleId = 0;
        }
    }
}
