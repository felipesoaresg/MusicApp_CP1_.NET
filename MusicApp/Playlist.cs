namespace MusicApp;

public class Playlist
{
    public int IdPlaylist { get; set; }
    public string Nome { get; set; }
    public DateOnly DataCriacao { get; set; }
    
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    
    public ICollection<Musica> Musicas { get; set; } = new List<Musica>();
}