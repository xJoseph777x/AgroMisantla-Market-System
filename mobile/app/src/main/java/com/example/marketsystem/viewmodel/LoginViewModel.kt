package com.example.marketsystem.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.marketsystem.repository.AuthRepository
import com.example.marketsystem.utils.TokenManager
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

class LoginViewModel(
    private val repository: AuthRepository,
    private val tokenManager: TokenManager
) : ViewModel() {

    // --- PROPIEDADES CORREGIDAS ---
    private val _userRolId = MutableStateFlow(3) // 3 = Cliente por defecto
    val userRolId: StateFlow<Int> = _userRolId.asStateFlow()

    private val _isLoading = MutableStateFlow(false)
    val isLoading = _isLoading.asStateFlow()

    private val _errorMessage = MutableStateFlow<String?>(null)
    val errorMessage = _errorMessage.asStateFlow()

    private val _navigateToVendedor = MutableStateFlow(false)
    val navigateToVendedor = _navigateToVendedor.asStateFlow()

    private val _navigateToCliente = MutableStateFlow(false)
    val navigateToCliente = _navigateToCliente.asStateFlow()

    fun login(correo: String, contrasena: String) {
        if (correo.isBlank() || contrasena.isBlank()) {
            _errorMessage.value = "Por favor, completa todos los campos"
            return
        }

        viewModelScope.launch {
            _isLoading.value = true
            _errorMessage.value = null

            val result = repository.login(correo, contrasena)

            result.onSuccess { response ->
                // 1. Guardar token
                tokenManager.saveToken(response.token)

                // 2. ACTUALIZAR EL IDROL (Vital para el PerfilScreen)
                _userRolId.value = response.idRol

                // 3. Lógica de redirección
                when (response.idRol) {
                    2 -> _navigateToVendedor.value = true
                    3 -> _navigateToCliente.value = true
                    else -> _errorMessage.value = "Rol no autorizado"
                }
            }.onFailure { exception ->
                _errorMessage.value = exception.message ?: "Error de conexión"
            }
            _isLoading.value = false
        }
    }

    fun clearError() { _errorMessage.value = null }
}