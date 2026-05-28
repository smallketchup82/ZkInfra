using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Zk.Data.Ef.Campaign;

namespace Zk.Data.Ef.Account
{
    public class AccountCampaignVar
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int AccountID { get; set; }
        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CampaignID { get; set; }
        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int VarID { get; set; }
        [Required]
        public string Value { get; set; }
        public virtual Account Account { get; set; }
        public virtual Campaign.Campaign Campaign { get; set; }
        public virtual CampaignVar CampaignVar { get; set; }
    }
}
