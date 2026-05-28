using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Zk.Data.Ef
{
    [Index(nameof(Text), IsUnique = true)]
    public class Word
    {
        [Key]
        public int WordID { get; set; }

        [MaxLength(100)]
        public string Text { get; set; }

        public virtual ICollection<ForumPostWord> ForumPostWords { get; set; } = new List<ForumPostWord>();
    }
}