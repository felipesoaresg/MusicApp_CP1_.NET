namespace MusicApp;

public class Musica
{
    public int IdMusica { get; set; }
    public string Titulo { get; set; }
    public int DuracaoSegundos { get; set; }
    public bool Explicit { get; set; }
    
    public int AlbumId { get; set; }
    public Album? Album { get; set; }

    public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();

    public ICollection<Artista> Artistas { get; set; } = new List<Artista>();

}