using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace Zk.Data.Ef.Account
{
    public class Avatar
    {
        [Key]
        [StringLength(50)]
        public string AvatarName { get; set; }

        private static List<Avatar> cachedList = null;
        public static List<Avatar> GetCachedList(ZkDataContext db)
        {

            try
            {
                if (cachedList == null)
                {
                    cachedList = (db).Avatars.ToList();
                }
                return cachedList;
            }
            catch (Exception ex)
            {
                Trace.TraceWarning("Failed getting avatars: {0}", ex);
                return new List<Avatar>();
            }
        }
    }
}
