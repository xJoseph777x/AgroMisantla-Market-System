package com.example.marketsystem.viewmodel // <--- Revisa que sea igual al import

import androidx.compose.runtime.State
import androidx.compose.runtime.mutableStateOf
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.marketsystem.models.ProductoResponse
import com.example.marketsystem.repository.ProductRepository
import kotlinx.coroutines.launch

// El HomeState debe estar dentro de este mismo archivo para que el import funcione
sealed class HomeState {
    object Loading : HomeState()
    data class Success(val productos: List<ProductoResponse>) : HomeState()
    data class Error(val mensaje: String) : HomeState()
}

class HomeViewModel : ViewModel() {
    private val repository = ProductRepository()
    private val _state = mutableStateOf<HomeState>(HomeState.Loading)
    val state: State<HomeState> = _state

    init { obtenerProductos() }

    fun obtenerProductos() {
        viewModelScope.launch {
            _state.value = HomeState.Loading
            try {
                val lista = repository.getProductos()
                _state.value = HomeState.Success(lista)
            } catch (e: Exception) {
                _state.value = HomeState.Error("Error: ${e.localizedMessage}")
            }
        }
    }
}