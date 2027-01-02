using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SetBuilder.Core.Models;

[Table("SetlistSong")]
public class SetlistSong : INotifyPropertyChanged {
    [Key]
    public int Id { get; set; }

    [Required]
    public int Order { get; set; }

    [Required]
    public int SetlistId { get; set; }
    public Setlist Setlist { get; set; } = null!;

    [Required]
    public int SongId { get; set; }
    public Song Song { get; set; } = null!;

    public string? Note {
        get;
        set {
            if (field == value) {
                return;
            }

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Note)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
