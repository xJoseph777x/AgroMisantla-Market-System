package com.example.marketsystem.models

data class LoginResponse(
    val token: String,
    val idUsuario: Int,
    val idPersona: Int,   // Nuevo campo según tu script SQL
    val nombre: String,
    val apellido: String, // Nuevo campo según tu script SQL
    val correo: String,
    val idRol: Int
)