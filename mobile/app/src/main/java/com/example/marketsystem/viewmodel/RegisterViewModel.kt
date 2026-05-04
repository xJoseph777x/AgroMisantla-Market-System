package com.example.marketsystem.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.marketsystem.repository.AuthRepository
import com.example.marketsystem.models.RegistroRequest
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

class RegisterViewModel(private val repository: AuthRepository) : ViewModel() {

    private val _isLoading = MutableStateFlow(false)
    val isLoading = _isLoading.asStateFlow()

    private val _errorMessage = MutableStateFlow<String?>(null)
    val errorMessage = _errorMessage.asStateFlow()

    private val _isSuccess = MutableStateFlow(false)
    val isSuccess = _isSuccess.asStateFlow()

    fun registrar(nombre: String, apellido: String, correo: String, contrasena: String) {
        if (nombre.isBlank() || apellido.isBlank() || correo.isBlank() || contrasena.isBlank()) {
            _errorMessage.value = "Todos los campos son obligatorios"
            return
        }

        viewModelScope.launch {
            _isLoading.value = true
            _errorMessage.value = null

            val request = RegistroRequest(nombre, apellido, correo, contrasena)
            val result = repository.registro(request) // Asegúrate de tener esta función en AuthRepository

            result.onSuccess {
                _isSuccess.value = true
            }.onFailure { e ->
                _errorMessage.value = e.message ?: "Error al registrarse"
            }
            _isLoading.value = false
        }
    }

    fun clearError() { _errorMessage.value = null }
}