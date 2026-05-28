using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Zk.Data.Ef.Forum;

namespace Zk.Data.Ef
{
    [Index(nameof(Title)),Index(nameof(WikiKey))]
    public class ForumThread
    {
        public ForumThread()
        {
            Created = DateTime.UtcNow;
            LastPost = DateTime.UtcNow;

            Clans = new HashSet<Clan>();
            ForumThreadLastReads = new HashSet<ForumThreadLastRead>();
            Missions = new HashSet<Mission>();
            News = new HashSet<News>();
            Planets = new HashSet<Planet>();
            Resources = new HashSet<Resource>();
            SpringBattles = new HashSet<SpringBattle>();
            ForumPosts = new HashSet<ForumPost>();
        }

        public int ForumThreadID { get; set; }
        [Required]
        [StringLength(300)]
        public string Title { get; set; }

        [MaxLength(100)]
        public string WikiKey { get; set; }

        public DateTime Created { get; set; }
        public int? CreatedAccountID { get; set; }
        public DateTime? LastPost { get; set; }
        public int? LastPostAccountID { get; set; }
        public int PostCount { get; set; }
        public int ViewCount { get; set; }
        public bool IsLocked { get; set; }
        public int? ForumCategoryID { get; set; }
        public bool IsPinned { get; set; }
        public int? RestrictedClanID { get; set; }

        public virtual Account.Account AccountByCreatedAccountID { get; set; }
        public virtual Account.Account AccountByLastPostAccountID { get; set; }
        public virtual ICollection<Clan> Clans { get; set; }
        public virtual Clan Clan { get; set; }
        public virtual ForumCategory ForumCategory { get; set; }
        public virtual ICollection<ForumThreadLastRead> ForumThreadLastReads { get; set; }
        public virtual ICollection<Mission> Missions { get; set; }
        public virtual ICollection<News> News { get; set; }
        public virtual ICollection<Planet> Planets { get; set; }
        public virtual ICollection<Resource> Resources { get; set; }
        public virtual ICollection<SpringBattle> SpringBattles { get; set; }
        public virtual ICollection<ForumPost> ForumPosts { get; set; }

        [InverseProperty("ForumThread")]
        public virtual ICollection<GameMode> GameMode { get; set; } = new List<GameMode>();

        public int UpdateLastRead(int accountID, bool isPost, DateTime? time = null)
        {
            int unreadPostID = 0;
            ViewCount++;
            if (accountID > 0)
            {
                if (time == null) time = DateTime.UtcNow;

                var lastRead = ForumThreadLastReads.SingleOrDefault(x => x.AccountID == accountID);
                if (lastRead == null)
                {
                    lastRead = new ForumThreadLastRead() { AccountID = accountID };
                    ForumThreadLastReads.Add(lastRead);
                }

                var firstUnreadPost = ForumPosts.FirstOrDefault(x => x.Created > (lastRead.LastRead ?? DateTime.MinValue));
                if (firstUnreadPost != null) unreadPostID = firstUnreadPost.ForumPostID;
                else unreadPostID = ForumPosts.OrderByDescending(x => x.ForumPostID).Select(x => x.ForumPostID).FirstOrDefault();

                lastRead.LastRead = time;
                if (isPost) lastRead.LastPosted = time;
            }
            return unreadPostID;
        }
    }
}
