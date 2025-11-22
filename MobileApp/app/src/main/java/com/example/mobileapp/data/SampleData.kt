package com.example.mobileapp.data

import com.example.mobileapp.data.model.Conteudo
import com.example.mobileapp.data.model.Criador
import com.example.mobileapp.data.model.Playlist
import com.example.mobileapp.data.model.Usuario

object SampleData {
    // Autores atualizados
    val canalA = Criador(1, "Canal A")
    val produtorB = Criador(2, "Produtor B")

    // Conteúdos atualizados e reordenados
    val podcast1 = Conteudo(1, "Podcast 1", "Podcast", canalA)
    val video1 = Conteudo(2, "Video 1", "Video", canalA)
    val musica1 = Conteudo(3, "Música 1", "Musica", produtorB)
    val musica2 = Conteudo(4, "Música 2", "Musica", produtorB)

    // Lista principal na nova ordem
    val todosConteudos = listOf(podcast1, video1, musica1, musica2)

    // Lista de favoritos atualizada com o novo conteúdo
    val favoritos = listOf(video1, musica1)

    // Playlists atualizadas
    val playlist1 = Playlist(1, 1, listOf(musica1, musica2)) // Playlist do Produtor B
    val playlist2 = Playlist(2, 1, listOf(podcast1, video1)) // Playlist do Canal A

    // Usuário continua o mesmo
    val usuario = Usuario(1, "Alice", "alice@example.com", listOf(playlist1, playlist2))
}
