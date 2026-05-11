package com.example.marketsystem.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.marketsystem.models.RegistroRequest
import com.example.marketsystem.repository.AuthRepository
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

class RegisterViewModel(private val repository: AuthRepository) : ViewModel() {

    // 1. Estado de carga (Loading)
    private val _isLoading = MutableStateFlow(false)
    val isLoading = _isLoading.asStateFlow()

    // 2. Estado de éxito (Success)
    private val _isSuccess = MutableStateFlow(false)
    val isSuccess = _isSuccess.asStateFlow()

    // 3. Estado de error (Mensaje de error)
    // CRÍTICO: Asegúrate de que se llame 'error' para que RegisterScreen lo encuentre
    private val _error = MutableStateFlow<String?>(null)
    val error = _error.asStateFlow()

    /**
     * Proceso de registro asíncrono usando corrutinas
     */
    fun registrar(request: RegistroRequest) {
        viewModelScope.launch {
            _isLoading.value = true
            _error.value = null // Limpiar errores previos
            _isSuccess.value = false

            // Llamada al repositorio
            val result = repository.registro(request)

            result.onSuccess {
                _isSuccess.value = true
            }.onFailure { e ->
                // Captura el mensaje personalizado definido en tu AuthRepository
                _error.value = e.message ?: "Error desconocido al registrar"
            }

            _isLoading.value = false
        }
    }

    /**
     * Función para resetear el estado de éxito si es necesario
     */
    fun resetSuccess() {
        _isSuccess.value = false
    }
}