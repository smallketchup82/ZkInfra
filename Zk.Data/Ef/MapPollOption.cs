using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zk.Data.Ef
{
    public class MapPollOption
    {

        [Key]
        public int MapPollOptionID { get; set; }

        [Required]
        public int ResourceID { get; set; }

        [ForeignKey(nameof(ResourceID))]
        public virtual Resource Resource { get; set; }

        [Required]
        public int MapPollID { get; set; }

        [ForeignKey(nameof(MapPollID))]
        public virtual MapPollOutcome MapPoll { get; set; }

        [Required]
        public int Votes { get; set; }
    }
}
