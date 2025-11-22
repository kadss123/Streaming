package com.example.mobileapp

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.AccountBox
import androidx.compose.material.icons.filled.Favorite
import androidx.compose.material.icons.filled.Home
import androidx.compose.material3.Icon
import androidx.compose.material3.Scaffold
import androidx.compose.material3.Text
import androidx.compose.material3.adaptive.navigationsuite.NavigationSuiteScaffold
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.vector.ImageVector
import com.example.mobileapp.ui.screens.FavoritesScreen
import com.example.mobileapp.ui.screens.HomeScreen
import com.example.mobileapp.ui.screens.LoginScreen
import com.example.mobileapp.ui.screens.ProfileScreen
import com.example.mobileapp.ui.theme.MobileAppTheme

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContent {
            MobileAppTheme {
                MobileAppApp()
            }
        }
    }
}

@Composable
fun MobileAppApp() {
    var loggedIn by rememberSaveable { mutableStateOf(false) }

    if (loggedIn) {
        MainAppContent()
    } else {
        LoginScreen(onLoginSuccess = { loggedIn = true })
    }
}

@Composable
fun MainAppContent() {
    var currentDestination by rememberSaveable { mutableStateOf(AppDestinations.INICIO) }

    NavigationSuiteScaffold(
        navigationSuiteItems = {
            AppDestinations.entries.forEach {
                item(
                    icon = {
                        Icon(
                            it.icon,
                            contentDescription = it.label
                        )
                    },
                    label = { Text(it.label) },
                    selected = it == currentDestination,
                    onClick = { currentDestination = it }
                )
            }
        }
    ) {
        Scaffold(modifier = Modifier.fillMaxSize()) { innerPadding ->
            when (currentDestination) {
                AppDestinations.INICIO -> HomeScreen(innerPadding)
                AppDestinations.FAVORITOS -> FavoritesScreen(innerPadding)
                AppDestinations.PERFIL -> ProfileScreen(innerPadding)
            }
        }
    }
}

enum class AppDestinations(
    val label: String,
    val icon: ImageVector,
) {
    INICIO("Início", Icons.Default.Home),
    FAVORITOS("Favoritos", Icons.Default.Favorite),
    PERFIL("Perfil", Icons.Default.AccountBox),
}
