package com.example.marketsystem.screens.components // <--- Revisa este package

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import coil.compose.AsyncImage
import com.example.marketsystem.models.ProductoResponse

@Composable
fun ProductoItem(producto: ProductoResponse) {
    Card(
        modifier = Modifier.fillMaxWidth().padding(4.dp),
        colors = CardDefaults.cardColors(containerColor = Color(0xFF1B1B1B)),
        shape = RoundedCornerShape(12.dp)
    ) {
        Column {
            AsyncImage(
                model = producto.imagenUrl,
                contentDescription = null,
                modifier = Modifier.fillMaxWidth().height(120.dp),
                contentScale = ContentScale.Crop
            )
            Column(modifier = Modifier.padding(8.dp)) {
                Text(producto.nombre, color = Color.White, fontWeight = FontWeight.Bold, maxLines = 1)
                Text("${producto.ciudad}", color = Color(0xFF8BC34A), fontSize = 10.sp)
                Text("$${producto.precio}", color = Color.White, fontWeight = FontWeight.Black)
            }
        }
    }
}