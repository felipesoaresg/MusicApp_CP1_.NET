# MusicApp - CP1

## Integrantes

### Adão Yuri Ferreira da Silva - RM559223
### Felipe Soares Gonçalves - RM559175
### João Vitor Lopes Santana - RM560781

## Descrição do Projeto
**Domínio escolhido:** Aplicativo de música.

### Entidades Modeladas

- **Usuário**: id_usuario, nome, email, senha, data_nascimento, plano.

- **Playlist**: id_playlist, nome, data_criacao.

- **Música**: id_musica, titulo, duracao_segundos, explicit.

- **Álbum**: id_album, titulo, ano_lancamento, genero.

- **Artista**: id_artista, nome, descricao.

### Relacionamento

- **Usuário cria Playlist**: Um usuário pode criar várias playlists;
Uma playlist pertence a um único usuário.

- **Playlist contém Música**: Uma playlist pode conter muitas músicas;
Uma música pode estar em várias playlists.

- **Música pertence a Álbum**: Cada música pertence a exatamente um álbum;
Um álbum pode ter muitas músicas.

- **Álbum pertence a Artista**: Um álbum pertence a um único artista;
Um artista pode ter vários álbuns.

- **Música tem Artista**: Uma música pode ter vários artistas (ex.: feat.); 
Um artista pode participar de várias músicas.