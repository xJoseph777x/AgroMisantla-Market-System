package com.example.marketsystem.models

data class ProductoResponse(
    val idProducto: Int,
    val nombre: String,
    val descripcion: String?,
    val precio: Double,
    val existencias: Int,
    val categoriaNombre: String,
    val vendedorNombre: String,
    val estadoNombre: String,
    val ciudad: String?,
    val provincia: String?,
    val imagenUrl: String?
)