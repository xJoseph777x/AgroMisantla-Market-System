package com.example.marketsystem.models

data class RegistroRequest(
    val nombre: String,
    val apellido: String,
    val correo: String,
    val contrasena: String
)