using System.ComponentModel.DataAnnotations;
using Zk.Data.Ef.WHR;

namespace Zk.Data.Ef
{
    public class MapPollOutcome
    {
        [Key]
        public int MapPollID { get; set; }

        // TODO: Fix
        // public MapRatings.Category Category { get; set; }
        
        public virtual List<MapPollOption> MapPollOptions { get; set; }
    }
}
