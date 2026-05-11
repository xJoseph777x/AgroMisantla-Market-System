package com.example.marketsystem.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.example.marketsystem.repository.AuthRepository
import com.example.marketsystem.utils.TokenManager

class LoginViewModelFactory(
    private val repository: AuthRepository,
    private val tokenManager: TokenManager // Nueva pieza requerida
) : ViewModelProvider.Factory {

    @Suppress("UNCHECKED_CAST")
    override fun <T : ViewModel> create(modelClass: Class<T>): T {
        if (modelClass.isAssignableFrom(LoginViewModel::class.java)) {
            return LoginViewModel(repository, tokenManager) as T
        }
        throw IllegalArgumentException("Unknown ViewModel class")
    }
}