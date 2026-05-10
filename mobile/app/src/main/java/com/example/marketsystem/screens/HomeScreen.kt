package com.example.marketsystem.screens

import androidx.compose.foundation.Image
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Search
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

@Composable
fun HomeScreen() {
    // Color de fondo café oscuro/tierra del diseño
    val agroBackground = Color(0xFF2C2C1A)

    Column(modifier = Modifier.fillMaxSize().background(agroBackground)) {
        // 1. BARRA DE BÚSQUEDA
        SearchBarCustom()

        LazyColumn(
            modifier = Modifier.fillMaxSize(),
            contentPadding = PaddingValues(16.dp)
        ) {
            // 2. SECCIÓN CATEGORÍAS
            item {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween,
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Text("Categorías", color = Color.White, fontSize = 20.sp, fontWeight = FontWeight.Bold)
                    TextButton(onClick = { /* Ver todas */ }) {
                        Text("Ver todas", color = Color(0xFF8BC34A))
                    }
                }
                Spacer(modifier = Modifier.height(8.dp))
                CategoriesRow()
            }

            // 3. PRODUCTOS DESTACADOS (Título)
            item {
                Spacer(modifier = Modifier.height(24.dp))
                Text("Productos Destacados", color = Color.White, fontSize = 20.sp, fontWeight = FontWeight.Bold)
                Spacer(modifier = Modifier.height(16.dp))
                // Aquí llamaremos a la cuadrícula de productos más adelante
            }
        }
    }
}

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun SearchBarCustom() {
    TextField(
        value = "",
        onValueChange = {},
        modifier = Modifier
            .fillMaxWidth()
            .padding(16.dp),
        placeholder = { Text("Buscar productos, vendedores...", color = Color.Gray) },
        leadingIcon = { Icon(Icons.Default.Search, contentDescription = null, tint = Color.Gray) },
        shape = RoundedCornerShape(12.dp),
        colors = TextFieldDefaults.textFieldColors(
            containerColor = Color(0xFF1B1B1B),
            focusedIndicatorColor = Color.Transparent,
            unfocusedIndicatorColor = Color.Transparent
        )
    )
}

@Composable
fun CategoriesRow() {
    // Lista temporal de categorías basadas en tu imagen
    val categorias = listOf("Verduras", "Frutas", "Cereales", "Lácteos")

    LazyRow(horizontalArrangement = Arrangement.spacedBy(16.dp)) {
        items(categorias) { categoria ->
            CategoryItem(nombre = categoria)
        }
    }
}

@Composable
fun CategoryItem(nombre: String) {
    Column(horizontalAlignment = Alignment.CenterHorizontally) {
        Box(
            modifier = Modifier
                .size(70.dp)
                .background(Color(0xFF3E3E2A), RoundedCornerShape(16.dp)),
            contentAlignment = Alignment.Center
        ) {
            // Aquí irían tus iconos vectoriales (puedes usar Icons.Default por ahora)
            Text(nombre.take(1), color = Color.White, fontWeight = FontWeight.Bold)
        }
        Spacer(modifier = Modifier.height(4.dp))
        Text(nombre, color = Color.Gray, fontSize = 12.sp)
    }
}