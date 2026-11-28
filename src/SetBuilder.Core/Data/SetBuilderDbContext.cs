using System.Collections.Generic;

using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public class SetBuilderDbContext {
    public List<Song> Songs { get; set; } = [
        new Song() { Title = "Yesterdays"},
        new Song() { Title = "Where's Sly?"},
        new Song() { Title = "Full House"},
        new Song() { Title = "Speak No Evil"},
        new Song() { Title = "Road Song"},
        new Song() { Title = "Burger Barn Waltz"}
    ];
}
