using System.Collections.Generic;

namespace VodManageSystem.Models.DataModels
{
    public partial class Language
    {
        public Language()
        {
            Songs = new HashSet<Song>();
        }
        // [Key]
        // [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string? LangNa { get; set; }

        // [InverseProperty(nameof(Song.Language))]
        // public virtual ICollection<Song> Songs { get; set; }
        public ICollection<Song> Songs { get; set; }
    }
}
