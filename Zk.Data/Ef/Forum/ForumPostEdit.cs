using Zk.Data.Ef.Forum;

namespace Zk.Data.Ef
{
    public class ForumPostEdit
    {
        public int ForumPostEditID { get; set; }
        public int ForumPostID { get; set; }
        public int EditorAccountID { get; set; }
        public string OriginalText { get; set; }
        public string NewText { get; set; }
        public DateTime EditTime { get; set; }

        public virtual Account.Account Account { get; set; }
        public virtual ForumPost ForumPost { get; set; }
    }
}
