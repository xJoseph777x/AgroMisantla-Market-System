package com.example.marketsystem.models

data class LoginResponse(
    val token: String,
    val mensaje: String,
    val idRol: Int,     // 2 = Vendedor, 3 = Cliente
    val nombre: String,
    val apellido: String
)