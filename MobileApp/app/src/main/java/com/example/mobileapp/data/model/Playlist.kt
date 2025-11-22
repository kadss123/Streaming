package com.example.mobileapp.data.model

data class Playlist(
    val id: Int,
    val usuarioId: Int,
    var conteudos: List<Conteudo>
)
