package com.example.marketsystem.screens

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Add
import androidx.compose.material.icons.filled.Person
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

@Composable
fun PerfilScreen(idRol: Int) {
    // Definimos los colores del diseño de AgroMisantla
    val agroBackground = Color(0xFF2C2C1A)
    val agroGreen = Color(0xFF8BC34A)

    // Lógica basada en tu base de datos: 2 = Vendedor, 3 = Cliente
    val esVendedor = idRol == 2

    Column(
        modifier = Modifier
            .fillMaxSize()
            .background(agroBackground)
            .padding(16.dp)
    ) {
        // Cabecera del Perfil
        Text(
            text = "Mi Perfil",
            color = Color.White,
            fontSize = 24.sp,
            fontWeight = FontWeight.Bold,
            modifier = Modifier.padding(bottom = 24.dp)
        )

        // Tarjeta de información del usuario (Placeholders)
        Card(
            modifier = Modifier.fillMaxWidth().padding(bottom = 24.dp),
            colors = CardDefaults.cardColors(containerColor = Color(0xFF1B1B1B)),
            shape = RoundedCornerShape(12.dp)
        ) {
            Row(
                modifier = Modifier.padding(16.dp),
                verticalAlignment = Alignment.CenterVertically
            ) {
                Icon(
                    imageVector = Icons.Default.Person,
                    contentDescription = null,
                    tint = agroGreen,
                    modifier = Modifier.size(50.dp)
                )
                Spacer(modifier = Modifier.width(16.dp))
                Column {
                    Text("Usuario de AgroMisantla", color = Color.White, fontWeight = FontWeight.Bold)
                    Text(if (esVendedor) "Rol: Vendedor" else "Rol: Cliente", color = Color.Gray)
                }
            }
        }

        // --- SECCIÓN DINÁMICA ---
        if (esVendedor) {
            // VISTA PARA EL VENDEDOR (idRol == 2)
            Text("Gestión de Ventas", color = Color.White, modifier = Modifier.padding(bottom = 8.dp))

            Button(
                onClick = { /* Aquí irá el formulario para subir producto */ },
                modifier = Modifier.fillMaxWidth().height(56.dp),
                colors = ButtonDefaults.buttonColors(containerColor = agroGreen),
                shape = RoundedCornerShape(12.dp)
            ) {
                Icon(Icons.Default.Add, contentDescription = null, tint = Color.Black)
                Spacer(modifier = Modifier.width(8.dp))
                Text("Publicar nuevo producto", color = Color.Black, fontWeight = FontWeight.Bold)
            }

            // Aquí podrías listar los productos del vendedor más adelante
        } else {
            // VISTA PARA EL CLIENTE (idRol == 3)
            Card(
                modifier = Modifier.fillMaxWidth(),
                colors = CardDefaults.cardColors(containerColor = Color(0xFF3E3E2A)),
                shape = RoundedCornerShape(12.dp)
            ) {
                Column(modifier = Modifier.padding(16.dp)) {
                    Text("¿Eres productor agrícola?", color = Color.White, fontWeight = FontWeight.Bold)
                    Text(
                        "Regístrate como vendedor para ofrecer tus productos en Misantla.",
                        color = Color.LightGray,
                        fontSize = 14.sp
                    )
                    Spacer(modifier = Modifier.height(12.dp))
                    Button(
                        onClick = { /* Lógica para actualizar rol */ },
                        colors = ButtonDefaults.buttonColors(containerColor = Color.White)
                    ) {
                        Text("Convertirme en Vendedor", color = Color.Black)
                    }
                }
            }
        }
    }
}