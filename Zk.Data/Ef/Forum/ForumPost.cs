using System.ComponentModel.DataAnnotations;
using Zk.Data.Ef.Account;
using Zk.Data.Enums;

namespace Zk.Data.Ef.Forum
{
    public class ForumPost
    {
        public int ForumPostID { get; set; }
        public int AuthorAccountID { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        [Required]
        public string Text { get; set; }
        public int ForumThreadID { get; set; }
        public int Upvotes { get; set; }
        public int Downvotes { get; set; }
        
        public virtual ICollection<AccountForumVote> AccountForumVotes { get; set; } = new HashSet<AccountForumVote>();
        public virtual ICollection<ForumPostEdit> ForumPostEdits { get; set; } = new HashSet<ForumPostEdit>();
        public virtual ICollection<ForumPostWord> ForumPostWords { get; set; } = new List<ForumPostWord>();
        public virtual ForumThread ForumThread { get; set; }
        public virtual Account.Account Account { get; set; }

        public bool CanEdit(Account.Account acc) {
            if (acc == null) return false;
            if (ForumThread.IsLocked) return acc.AdminLevel >= AdminLevel.Moderator;
            if (AuthorAccountID == acc.AccountID || acc.AdminLevel >= AdminLevel.Moderator || (
                    // TODO: fix
                ForumThread.ForumCategory.ForumMode == ForumMode.Wiki /* && acc.CanEditWiki()*/) && ForumThread.ForumPosts.First().ForumPostID== ForumPostID) return true;
            return false;
        }


    }
}
