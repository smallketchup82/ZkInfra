using System.ComponentModel.DataAnnotations.Schema;

namespace Zk.Data.Ef
{
    public class CommanderDecorationSlot
    {
        
        public CommanderDecorationSlot()
        {
            CommanderDecorations = new HashSet<CommanderDecoration>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CommanderDecorationSlotID { get; set; }
        
        public virtual ICollection<CommanderDecoration> CommanderDecorations { get; set; }
    }
}
