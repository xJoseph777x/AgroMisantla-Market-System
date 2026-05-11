package com.example.marketsystem.screens

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.unit.dp
import androidx.lifecycle.viewmodel.compose.viewModel
import androidx.navigation.NavController
import com.example.marketsystem.api.RetrofitClient
import com.example.marketsystem.models.RegistroRequest
import com.example.marketsystem.repository.AuthRepository
import com.example.marketsystem.viewmodel.RegisterViewModel
import com.example.marketsystem.viewmodel.RegisterViewModelFactory
import androidx.compose.runtime.collectAsState // CRÍTICO
import androidx.compose.runtime.getValue     // Para usar 'by'
import androidx.compose.ui.text.input.VisualTransformation
import androidx.lifecycle.viewmodel.compose.viewModel

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun RegisterScreen(navController: NavController) {
    // 1. Configuración de Arquitectura
    val apiService = RetrofitClient.apiService
    val repository = AuthRepository(apiService)
    val factory = RegisterViewModelFactory(repository)
    val viewModel: RegisterViewModel = viewModel(factory = factory)

    // 2. Observación de Estados
    val isLoading by viewModel.isLoading.collectAsState()
    val isSuccess by viewModel.isSuccess.collectAsState()
    val error by viewModel.error.collectAsState()

    // 3. Estados locales para el formulario
    var nombre by remember { mutableStateOf("") }
    var apellido by remember { mutableStateOf("") }
    var correo by remember { mutableStateOf("") }
    var contrasena by remember { mutableStateOf("") }
    var confirmarContrasena by remember { mutableStateOf("") }

    // 4. Navegación al tener éxito
    LaunchedEffect(isSuccess) {
        if (isSuccess) {
            navController.popBackStack() // Vuelve al login tras registrarse
        }
    }

    Column(
        modifier = Modifier
            .fillMaxSize()
            .background(Color.White)
            .padding(32.dp)
            .verticalScroll(rememberScrollState()),
        horizontalAlignment = Alignment.Start
    ) {
        Text(
            text = "Market System",
            style = MaterialTheme.typography.headlineSmall.copy(fontWeight = FontWeight.Bold)
        )

        Spacer(modifier = Modifier.height(16.dp))
        Text(text = "Registro", style = MaterialTheme.typography.headlineLarge)
        Spacer(modifier = Modifier.height(32.dp))

        // Formulario Modular
        CustomField("Nombre", nombre, { nombre = it }, isLoading)
        CustomField("Apellido", apellido, { apellido = it }, isLoading)
        CustomField("Correo", correo, { correo = it }, isLoading)
        CustomField("Contraseña", contrasena, { contrasena = it }, isLoading, isPassword = true)
        CustomField("Confirmar contraseña", confirmarContrasena, { confirmarContrasena = it }, isLoading, isPassword = true)

        // Mensaje de Error
        error?.let {
            Text(text = it, color = MaterialTheme.colorScheme.error, style = MaterialTheme.typography.bodySmall)
            Spacer(modifier = Modifier.height(8.dp))
        }

        Spacer(modifier = Modifier.height(24.dp))

        Button(
            onClick = {
                if (contrasena == confirmarContrasena) {
                    viewModel.registrar(RegistroRequest(nombre, apellido, correo, contrasena))
                }
            },
            modifier = Modifier.fillMaxWidth().height(56.dp),
            shape = RoundedCornerShape(12.dp),
            enabled = !isLoading && nombre.isNotBlank() && correo.isNotBlank(),
            colors = ButtonDefaults.buttonColors(containerColor = Color.Black)
        ) {
            if (isLoading) {
                CircularProgressIndicator(
                    modifier = Modifier.size(20.dp), // El tamaño se define aquí
                    color = Color.White,
                    strokeWidth = 2.dp // Opcional: para que sea más fino y minimalista
                )
            } else {
                Text("Crear Cuenta", color = Color.White)
            }
        }

        TextButton(
            onClick = { navController.popBackStack() },
            modifier = Modifier.align(Alignment.CenterHorizontally)
        ) {
            Text("Ya tengo cuenta, volver", color = Color.Gray)
        }
    }
}

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun CustomField(
    label: String,
    value: String,
    onValueChange: (String) -> Unit,
    enabled: Boolean,
    isPassword: Boolean = false
) {
    Text(text = label, style = MaterialTheme.typography.bodySmall, color = Color.Gray)
    Spacer(modifier = Modifier.height(8.dp))
    OutlinedTextField(
        value = value,
        onValueChange = onValueChange,
        modifier = Modifier.fillMaxWidth().padding(bottom = 16.dp),
        visualTransformation = if (isPassword) PasswordVisualTransformation() else VisualTransformation.None,
        shape = RoundedCornerShape(12.dp),
        enabled = !enabled,
        colors = TextFieldDefaults.outlinedTextFieldColors(
            focusedBorderColor = Color(0xFF0078D4),
            unfocusedBorderColor = Color.Transparent,
            containerColor = Color(0xFFF7F7F7)
        )
    )
}