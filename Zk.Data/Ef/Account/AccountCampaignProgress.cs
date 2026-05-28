using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zk.Data.Ef.Campaign;

namespace Zk.Data.Ef.Account
{
    public class AccountCampaignProgress
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CampaignID { get; set; }
        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PlanetID { get; set; }
        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int AccountID { get; set; }
        public bool IsUnlocked { get; set; }
        public bool IsCompleted { get; set; }
        public virtual Account Account { get; set; }
        public virtual Campaign.Campaign Campaign { get; set; }
        public virtual CampaignPlanet CampaignPlanet { get; set; }
    }
}
