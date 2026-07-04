using DataAccessLayer5;
using DataBusinessUser;
namespace clsCurrentUser
{
    public class clsGlobal
    {
        public static clsBasnaUser CurrentUser = null;

      public  static void _Logout()
        {
            CurrentUser = null;
        }
    }
    }
