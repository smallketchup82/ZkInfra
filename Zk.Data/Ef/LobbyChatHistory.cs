using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Zk.Data.Ef
{
    [Index(nameof(Target)), Index(nameof(User)), Index(nameof(Time))]
    public class LobbyChatHistory
    {
        [Key]
        public int LobbyChatHistoryID { get; set; }
        public bool Ring { get; set; }

        // TODO: Fix
        // public SayPlace SayPlace { get; set; }

        [MaxLength(255)]
        public string Target { get; set; }

        public string Text { get; set; }
        public DateTime Time { get; set; }

        [MaxLength(255)]
        public string User { get; set; }

        public bool IsEmote { get; set; }

        /*
        public SaySource? Source { get; set; }


        public Say ToSay()
        {
            return new Say() { IsEmote = IsEmote, Place = SayPlace, User = User, Ring = Ring, Target = Target, Text = Text, Time = Time, Source = Source};
        }

        public void SetFromSay(Say say)
        {
            this.IsEmote = say.IsEmote;
            this.SayPlace = say.Place;
            this.User = say.User;
            this.Ring = say.Ring;
            this.Target = say.Target;
            this.Text = say.Text;
            this.Time = say.Time ?? DateTime.UtcNow;
            this.Source = say.Source;
        }
        */

    }
}