package com.example.marketsystem.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.marketsystem.repository.AuthRepository
import com.example.marketsystem.utils.TokenManager
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

class LoginViewModel(
    private val repository: AuthRepository,
    private val tokenManager: TokenManager
) : ViewModel() {

    private val _isLoading = MutableStateFlow(false)
    val isLoading = _isLoading.asStateFlow()

    private val _errorMessage = MutableStateFlow<String?>(null)
    val errorMessage = _errorMessage.asStateFlow()

    private val _loginSuccess = MutableStateFlow(false)
    val loginSuccess = _loginSuccess.asStateFlow()

    fun login(correo: String, contrasena: String) {
        viewModelScope.launch {
            _isLoading.value = true
            _errorMessage.value = null

            val result = repository.login(correo, contrasena)

            result.onSuccess { response ->
                tokenManager.saveToken(response.token) // Guardamos el JWT
                _loginSuccess.value = true
            }.onFailure { exception ->
                _errorMessage.value = exception.message // Para mostrar en el Pop-up
            }

            _isLoading.value = false
        }
    }
}