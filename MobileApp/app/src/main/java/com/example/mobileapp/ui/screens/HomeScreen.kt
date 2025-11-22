package com.example.mobileapp.ui.screens

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.MusicNote
import androidx.compose.material.icons.filled.PlayCircleFilled
import androidx.compose.material.icons.filled.Podcasts
import androidx.compose.material.icons.filled.Star
import androidx.compose.material.icons.outlined.StarOutline
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Button
import androidx.compose.material3.Card
import androidx.compose.material3.Icon
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.material3.TextField
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableIntStateOf
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.vector.ImageVector
import androidx.compose.ui.unit.dp
import com.example.mobileapp.data.SampleData
import com.example.mobileapp.data.model.Conteudo
import com.example.mobileapp.data.model.Review

@Composable
fun HomeScreen(paddingValues: PaddingValues) {
    val conteudos = SampleData.todosConteudos
    var reviews by remember { mutableStateOf(listOf<Review>()) }
    var showDialog by remember { mutableStateOf<Conteudo?>(null) }

    if (showDialog != null) {
        ReviewDialog(
            conteudo = showDialog!!,
            onDismiss = { showDialog = null },
            onSubmit = { review ->
                reviews = reviews + review
                showDialog = null
            }
        )
    }

    LazyColumn(
        modifier = Modifier.fillMaxSize().padding(paddingValues),
        verticalArrangement = Arrangement.spacedBy(8.dp),
        contentPadding = PaddingValues(start = 16.dp, end = 16.dp, bottom = 16.dp)
    ) {
        item {
            Text(
                text = "Conteúdos Populares",
                style = MaterialTheme.typography.headlineMedium,
                modifier = Modifier.padding(bottom = 8.dp)
            )
        }
        items(conteudos) { conteudo ->
            ConteudoListItem(conteudo = conteudo, onClick = { showDialog = conteudo })
        }

        if (reviews.isNotEmpty()) {
            item {
                Spacer(modifier = Modifier.height(24.dp))
                Text(
                    text = "Avaliações Recentes",
                    style = MaterialTheme.typography.headlineMedium,
                    modifier = Modifier.padding(bottom = 8.dp)
                )
            }
            items(reviews) { review ->
                ReviewItem(review)
            }
        }
    }
}

@Composable
fun ConteudoListItem(conteudo: Conteudo, onClick: () -> Unit) {
    Card(
        modifier = Modifier.fillMaxWidth().clickable(onClick = onClick)
    ) {
        Row(
            modifier = Modifier.padding(16.dp),
            verticalAlignment = Alignment.CenterVertically
        ) {
            Icon(
                imageVector = getIconForConteudo(conteudo.tipo),
                contentDescription = null,
                modifier = Modifier.size(40.dp)
            )
            Spacer(modifier = Modifier.width(16.dp))
            Column {
                Text(text = conteudo.titulo, style = MaterialTheme.typography.bodyLarge)
                Text(text = conteudo.criador.nome, style = MaterialTheme.typography.bodySmall)
            }
        }
    }
}

@Composable
fun ReviewDialog(conteudo: Conteudo, onDismiss: () -> Unit, onSubmit: (Review) -> Unit) {
    var rating by remember { mutableIntStateOf(0) }
    var comment by remember { mutableStateOf("") }

    AlertDialog(
        onDismissRequest = onDismiss,
        title = { Text("Avaliar: ${conteudo.titulo}") },
        text = {
            Column {
                Row {
                    (1..5).forEach { star ->
                        Icon(
                            imageVector = if (star <= rating) Icons.Filled.Star else Icons.Outlined.StarOutline,
                            contentDescription = null,
                            modifier = Modifier.clickable { rating = star }.size(32.dp),
                            tint = Color.Yellow
                        )
                    }
                }
                Spacer(modifier = Modifier.height(16.dp))
                TextField(
                    value = comment,
                    onValueChange = { comment = it },
                    label = { Text("Adicionar um comentário") }
                )
            }
        },
        confirmButton = {
            Button(onClick = { onSubmit(Review(conteudo, rating, comment)) }) {
                Text("Enviar")
            }
        },
        dismissButton = {
            Button(onClick = onDismiss) {
                Text("Cancelar")
            }
        }
    )
}

@Composable
fun ReviewItem(review: Review) {
    Card(modifier = Modifier.fillMaxWidth().padding(vertical = 4.dp)) {
        Column(modifier = Modifier.padding(16.dp)) {
            Text(text = review.conteudo.titulo, style = MaterialTheme.typography.titleMedium)
            Row(verticalAlignment = Alignment.CenterVertically) {
                (1..5).forEach { star ->
                    Icon(
                        imageVector = if (star <= review.rating) Icons.Filled.Star else Icons.Outlined.StarOutline,
                        contentDescription = null,
                        tint = Color.Yellow,
                        modifier = Modifier.size(20.dp)
                    )
                }
            }
            if (review.comment.isNotEmpty()) {
                Text(text = "\"${review.comment}\"", style = MaterialTheme.typography.bodyMedium)
            }
        }
    }
}

private fun getIconForConteudo(tipo: String): ImageVector {
    return when (tipo) {
        "Musica" -> Icons.Filled.MusicNote
        "Video" -> Icons.Filled.PlayCircleFilled
        "Podcast" -> Icons.Filled.Podcasts
        else -> Icons.Filled.MusicNote
    }
}
