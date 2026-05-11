package com.example.marketsystem.screens

import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.grid.GridCells
import androidx.compose.foundation.lazy.grid.LazyVerticalGrid
import androidx.compose.foundation.lazy.grid.items
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Search
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.lifecycle.viewmodel.compose.viewModel
import com.example.marketsystem.screens.components.ProductoItem
import com.example.marketsystem.viewmodel.HomeState
import com.example.marketsystem.viewmodel.HomeViewModel

@Composable
fun HomeScreen(viewModel: HomeViewModel = viewModel()) {
    val state = viewModel.state.value
    val agroBackground = Color(0xFF2C2C1A)

    Column(modifier = Modifier.fillMaxSize().background(agroBackground)) {
        // 1. BARRA DE BÚSQUEDA (Mantiene tu diseño original)
        SearchBarCustom()

        LazyColumn(
            modifier = Modifier.fillMaxSize(),
            contentPadding = PaddingValues(16.dp)
        ) {
            // 2. SECCIÓN CATEGORÍAS (Mantiene tu diseño original)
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
                Spacer(modifier = Modifier.height(24.dp))
            }

            // 3. PRODUCTOS DESTACADOS (Título)
            item {
                Text("Productos Destacados", color = Color.White, fontSize = 20.sp, fontWeight = FontWeight.Bold)
                Spacer(modifier = Modifier.height(16.dp))
            }

            // 4. LÓGICA DE ESTADOS (Carga, Éxito, Error)
            when (state) {
                is HomeState.Loading -> {
                    item {
                        Box(modifier = Modifier.fillMaxWidth().height(200.dp), contentAlignment = Alignment.Center) {
                            CircularProgressIndicator(color = Color(0xFF8BC34A))
                        }
                    }
                }
                is HomeState.Success -> {
                    // Usamos un Grid manual dentro de la columna o chunks de la lista
                    // Para mantener el scroll suave con LazyColumn, agrupamos de 2 en 2
                    val filas = state.productos.chunked(2)
                    items(filas) { fila ->
                        Row(
                            modifier = Modifier.fillMaxWidth(),
                            horizontalArrangement = Arrangement.spacedBy(8.dp)
                        ) {
                            for (producto in fila) {
                                Box(modifier = Modifier.weight(1f)) {
                                    ProductoItem(producto = producto)
                                }
                            }
                            // Si la fila solo tiene un elemento, añadimos un espacio vacío
                            if (fila.size == 1) Spacer(modifier = Modifier.weight(1f))
                        }
                    }
                }
                is HomeState.Error -> {
                    item {
                        Column(
                            modifier = Modifier.fillMaxWidth().padding(24.dp),
                            horizontalAlignment = Alignment.CenterHorizontally
                        ) {
                            Text(text = state.mensaje, color = Color.Red)
                            Button(onClick = { viewModel.obtenerProductos() }) {
                                Text("Reintentar")
                            }
                        }
                    }
                }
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
        modifier = Modifier.fillMaxWidth().padding(16.dp),
        placeholder = { Text("Buscar productos, vendedores...", color = Color.Gray) },
        leadingIcon = { Icon(Icons.Default.Search, contentDescription = null, tint = Color.Gray) },
        shape = RoundedCornerShape(12.dp),
        colors = TextFieldDefaults.textFieldColors(
            containerColor = Color(0xFF1B1B1B),
            focusedIndicatorColor = Color.Transparent,
            unfocusedIndicatorColor = Color.Transparent,
            cursorColor = Color.White
        )
    )
}

@Composable
fun CategoriesRow() {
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
            Text(nombre.take(1), color = Color.White, fontWeight = FontWeight.Bold)
        }
        Spacer(modifier = Modifier.height(4.dp))
        Text(nombre, color = Color.Gray, fontSize = 12.sp)
    }
}