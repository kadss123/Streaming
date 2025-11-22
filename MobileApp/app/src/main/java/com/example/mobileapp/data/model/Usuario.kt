package com.example.mobileapp.data.model

data class Usuario(
    val id: Int,
    val nome: String,
    val email: String,
    var playlists: List<Playlist>
)
