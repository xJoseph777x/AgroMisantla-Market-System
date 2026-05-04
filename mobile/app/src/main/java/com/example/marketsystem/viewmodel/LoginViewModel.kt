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

    // Estado para mostrar el progreso (ProgressBar)
    private val _isLoading = MutableStateFlow(false)
    val isLoading = _isLoading.asStateFlow()

    // Estado para mensajes de error (Pop-ups o texto rojo)
    private val _errorMessage = MutableStateFlow<String?>(null)
    val errorMessage = _errorMessage.asStateFlow()

    // Estados de navegación según idRol
    private val _navigateToVendedor = MutableStateFlow(false)
    val navigateToVendedor = _navigateToVendedor.asStateFlow()

    private val _navigateToCliente = MutableStateFlow(false)
    val navigateToCliente = _navigateToCliente.asStateFlow()

    /**
     * Ejecuta la lógica de inicio de sesión conectando con el repositorio
     * @param correo Email ingresado por el usuario
     * @param contrasena Clave ingresada por el usuario
     */
    fun login(correo: String, contrasena: String) {
        // Validaciones básicas antes de llamar a la API
        if (correo.isBlank() || contrasena.isBlank()) {
            _errorMessage.value = "Por favor, completa todos los campos"
            return
        }

        viewModelScope.launch {
            _isLoading.value = true
            _errorMessage.value = null

            val result = repository.login(correo, contrasena)

            result.onSuccess { response ->
                // 1. Guardar el token JWT en el teléfono
                tokenManager.saveToken(response.token)

                // 2. Lógica de redirección por idRol
                // 2 = Vendedor, 3 = Cliente
                when (response.idRol) {
                    2 -> _navigateToVendedor.value = true
                    3 -> _navigateToCliente.value = true
                    else -> _errorMessage.value = "Rol de usuario no autorizado para esta plataforma"
                }
            }.onFailure { exception ->
                // Captura los errores definidos en el backend (401, 404, etc.)
                _errorMessage.value = exception.message ?: "Error de conexión con el servidor"
            }

            _isLoading.value = false
        }
    }

    /**
     * Limpia el mensaje de error después de ser mostrado en la UI
     */
    fun clearError() {
        _errorMessage.value = null
    }
}