package com.example.marketsystem

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.material3.Text
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.ui.graphics.Color
import androidx.lifecycle.viewmodel.compose.viewModel
import androidx.navigation.NavType
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import androidx.navigation.navArgument
import com.example.marketsystem.api.RetrofitClient
import com.example.marketsystem.navigation.MainAppScaffold
import com.example.marketsystem.repository.AuthRepository
import com.example.marketsystem.screens.LoginScreen
import com.example.marketsystem.screens.RegisterScreen
import com.example.marketsystem.ui.theme.MarketSystemTheme
import com.example.marketsystem.utils.TokenManager
import com.example.marketsystem.viewmodel.LoginViewModel
import com.example.marketsystem.viewmodel.LoginViewModelFactory
import com.example.marketsystem.viewmodel.RegisterViewModel

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            MarketSystemTheme {
                MainAppScaffold()
            }
        }
    }
}