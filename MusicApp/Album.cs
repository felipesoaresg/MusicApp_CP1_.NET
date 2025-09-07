namespace MusicApp;

public class Album
{
    public int IdAlbum { get; set; }
    public string Titulo { get; set; }
    public int AnoLancamento { get; set; }
    public string Genero { get; set; }
    
    public int ArtistaId { get; set; }
    public Artista? Artista { get; set; }
    
    public ICollection<Musica> Musicas { get; set; } = new List<Musica>();
}