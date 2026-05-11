package com.example.marketsystem.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.marketsystem.repository.AuthRepository
import com.example.marketsystem.utils.TokenManager
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

// Añadimos tokenManager al constructor
class LoginViewModel(
    private val repository: AuthRepository,
    private val tokenManager: TokenManager
) : ViewModel() {

    private val _isLoading = MutableStateFlow(false)
    val isLoading = _isLoading.asStateFlow()

    private val _loginSuccess = MutableStateFlow(false)
    val loginSuccess = _loginSuccess.asStateFlow()

    private val _errorMessage = MutableStateFlow<String?>(null)
    val errorMessage = _errorMessage.asStateFlow()

    fun login(correo: String, contrasena: String) {
        viewModelScope.launch {
            _isLoading.value = true
            _errorMessage.value = null

            val result = repository.login(correo, contrasena)

            result.onSuccess { response ->
                // Ahora la referencia existe y el token se guarda
                tokenManager.saveToken(response.token)
                _loginSuccess.value = true
            }.onFailure { e ->
                _errorMessage.value = e.message ?: "Error desconocido"
            }

            _isLoading.value = false
        }
    }
}