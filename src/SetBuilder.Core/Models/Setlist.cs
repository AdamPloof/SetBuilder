using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SetBuilder.Core.Models;

[Table("Setlist")]
public class Setlist {
    [Key]
    public int Id { get; set; }

    [Required]
    public required string Name { get; set; }

    public ICollection<SetlistSong> Songs { get; } = new List<SetlistSong>();
}
