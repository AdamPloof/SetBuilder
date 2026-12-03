using System.Collections.Generic;

using SetBuilder.Core.Models;

namespace SetBuilder.Core.Data;

public class SetBuilderDbContext {
    public List<Song> Songs { get; set; } = [
        new Song() { Id = 1, Title = "Yesterdays"},
        new Song() { Id = 2, Title = "Where's Sly?"},
        new Song() { Id = 3, Title = "Full House"},
        new Song() { Id = 4, Title = "Speak No Evil"},
        new Song() { Id = 5, Title = "Road Song"},
        new Song() { Id = 6, Title = "Burger Barn Waltz"}
    ];
}
