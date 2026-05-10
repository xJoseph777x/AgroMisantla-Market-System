using Microsoft.EntityFrameworkCore;
using MarketSystemAPI.Data;
using MarketSystemAPI.DTOs.Web;
using MarketSystemAPI.Models;
using MarketSystemAPI.Models.Web;

namespace MarketSystemAPI.Services.Web;

public class AgricultoresServiceWeb
{
    private readonly AppDbContext _db;

    public AgricultoresServiceWeb(AppDbContext db)
    {
        _db = db;
    }

    // Listado con filtros opcionales por nombre y estado
    public async Task<List<AgricultorListadoWeb>> ListarAsync(string? buscar, string? estado)
    {
        var query = _db.Vendedores
            .Include(v => v.Persona)
                .ThenInclude(p => p!.Usuario)
            .AsQueryable();

        // Filtro por estado activo/inactivo
        if (estado == "activo")
            query = query.Where(v => v.Persona!.Usuario!.Activo == true);
        else if (estado == "inactivo")
            query = query.Where(v => v.Persona!.Usuario!.Activo == false);

        var vendedores = await query
            .OrderByDescending(v => v.Persona!.FechaCreacion)
            .ToListAsync();

        // Filtro por nombre o correo (en memoria para simplificar)
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.ToLower();
            vendedores = vendedores.Where(v =>
                v.Persona!.Nombre.ToLower().Contains(buscar) ||
                v.Persona.Apellido.ToLower().Contains(buscar) ||
                (v.Persona.Usuario?.Correo.ToLower().Contains(buscar) ?? false)
            ).ToList();
        }

        var resultado = new List<AgricultorListadoWeb>();

        foreach (var v in vendedores)
        {
            var telefono = await _db.Telefonos
                .Include(t => t.TipoTelefono)
                .FirstOrDefaultAsync(t => t.IdPersona == v.IdPersona);

            var direccion = await _db.Direcciones
                .FirstOrDefaultAsync(d => d.IdPersona == v.IdPersona && d.Principal);

            resultado.Add(MapearListado(v, telefono, direccion));
        }

        return resultado;
    }

    // Detalle de un agricultor por su idVendedor
    public async Task<AgricultorDetalleWeb?> ObtenerPorIdAsync(int idVendedor)
    {
        var v = await _db.Vendedores
            .Include(v => v.Persona)
                .ThenInclude(p => p!.Usuario)
            .FirstOrDefaultAsync(v => v.IdVendedor == idVendedor);

        if (v == null) return null;

        var telefono = await _db.Telefonos
            .Include(t => t.TipoTelefono)
            .FirstOrDefaultAsync(t => t.IdPersona == v.IdPersona);

        var direccion = await _db.Direcciones
            .FirstOrDefaultAsync(d => d.IdPersona == v.IdPersona && d.Principal);

        return new AgricultorDetalleWeb
        {
            IdVendedor = v.IdVendedor,
            IdPersona = v.IdPersona,
            Nombre = v.Persona!.Nombre,
            Apellido = v.Persona.Apellido,
            Correo = v.Persona.Usuario?.Correo ?? "",
            Telefono = telefono?.Numero ?? "",
            TipoTelefono = telefono?.TipoTelefono?.Nombre ?? "",
            Municipio = direccion?.Municipio ?? "",
            Ciudad = direccion?.Ciudad ?? "",
            Descripcion = v.Descripcion,
            Verificado = v.Verificado,
            FechaRegistro = v.Persona.FechaCreacion,
            Activo = v.Persona.Usuario?.Activo ?? false
        };
    }

    // Crear agricultor: Persona + Usuario + Vendedor + Telefono + Direccion
    public async Task<(bool exito, string mensaje)> CrearAsync(AgricultorCrearWeb request)
    {
        // Verificar correo unico
        bool correoExiste = await _db.Usuarios.AnyAsync(u => u.Correo == request.Correo);
        if (correoExiste)
            return (false, "El correo ya esta registrado");

        // Obtener tipo de telefono
        var tipoTel = await _db.TiposTelefono
            .FirstOrDefaultAsync(t => t.Nombre == request.TipoTelefono);
        if (tipoTel == null)
            return (false, "Tipo de telefono no valido");

        // 1. Persona (rolId = 2 para Vendedor/Agricultor)
        var persona = new Persona
        {
            Nombre = request.Nombre,
            Apellido = request.Apellido,
            RolId = 2,
            FechaCreacion = DateTime.Now
        };
        _db.Personas.Add(persona);
        await _db.SaveChangesAsync();

        // 2. Usuario
        var usuario = new Usuario
        {
            IdPersona = persona.IdPersona,
            Correo = request.Correo,
            Contrasena = request.Contrasena,
            Activo = true
        };
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        // 3. Vendedor
        var vendedor = new Vendedor
        {
            IdPersona = persona.IdPersona,
            Descripcion = request.Descripcion,
            Verificado = request.Verificado
        };
        _db.Vendedores.Add(vendedor);

        // 4. Telefono
        var telefono = new TelefonoWeb
        {
            IdPersona = persona.IdPersona,
            Numero = request.Telefono,
            TipoId = tipoTel.IdTipoTelefono
        };
        _db.Telefonos.Add(telefono);

        // 5. Direccion principal
        var direccion = new DireccionWeb
        {
            IdPersona = persona.IdPersona,
            Municipio = request.Municipio,
            Ciudad = request.Ciudad,
            Principal = true
        };
        _db.Direcciones.Add(direccion);

        await _db.SaveChangesAsync();

        return (true, "Agricultor creado correctamente");
    }

    // Editar datos de un agricultor existente
    public async Task<(bool exito, string mensaje)> EditarAsync(int idVendedor, AgricultorCrearWeb request)
    {
        var vendedor = await _db.Vendedores
            .Include(v => v.Persona)
                .ThenInclude(p => p!.Usuario)
            .FirstOrDefaultAsync(v => v.IdVendedor == idVendedor);

        if (vendedor == null)
            return (false, "Agricultor no encontrado");

        // Verificar correo unico si cambio
        bool correoRepetido = await _db.Usuarios
            .AnyAsync(u => u.Correo == request.Correo && u.IdPersona != vendedor.IdPersona);
        if (correoRepetido)
            return (false, "El correo ya esta en uso por otro usuario");

        // Actualizar Persona
        vendedor.Persona!.Nombre = request.Nombre;
        vendedor.Persona.Apellido = request.Apellido;

        // Actualizar Usuario
        vendedor.Persona.Usuario!.Correo = request.Correo;
        if (!string.IsNullOrWhiteSpace(request.Contrasena))
            vendedor.Persona.Usuario.Contrasena = request.Contrasena;

        // Actualizar Vendedor
        vendedor.Descripcion = request.Descripcion;
        vendedor.Verificado = request.Verificado;

        // Actualizar Telefono
        var telefono = await _db.Telefonos
            .FirstOrDefaultAsync(t => t.IdPersona == vendedor.IdPersona);
        var tipoTel = await _db.TiposTelefono
            .FirstOrDefaultAsync(t => t.Nombre == request.TipoTelefono);

        if (telefono != null && tipoTel != null)
        {
            telefono.Numero = request.Telefono;
            telefono.TipoId = tipoTel.IdTipoTelefono;
        }

        // Actualizar Direccion principal
        var direccion = await _db.Direcciones
            .FirstOrDefaultAsync(d => d.IdPersona == vendedor.IdPersona && d.Principal);
        if (direccion != null)
        {
            direccion.Municipio = request.Municipio;
            direccion.Ciudad = request.Ciudad;
        }

        await _db.SaveChangesAsync();
        return (true, "Agricultor actualizado correctamente");
    }

    // Activar o desactivar el usuario del agricultor
    public async Task<(bool exito, string mensaje)> CambiarEstadoAsync(int idVendedor)
    {
        var vendedor = await _db.Vendedores
            .Include(v => v.Persona)
                .ThenInclude(p => p!.Usuario)
            .FirstOrDefaultAsync(v => v.IdVendedor == idVendedor);

        if (vendedor == null || vendedor.Persona?.Usuario == null)
            return (false, "Agricultor no encontrado");

        vendedor.Persona.Usuario.Activo = !vendedor.Persona.Usuario.Activo;
        await _db.SaveChangesAsync();

        string estado = vendedor.Persona.Usuario.Activo ? "activado" : "desactivado";
        return (true, $"Agricultor {estado} correctamente");
    }

    // Eliminar agricultor — cascade elimina Usuario, Vendedor, Telefono, Direccion
    public async Task<(bool exito, string mensaje)> EliminarAsync(int idVendedor)
    {
        var vendedor = await _db.Vendedores
            .Include(v => v.Persona)
            .FirstOrDefaultAsync(v => v.IdVendedor == idVendedor);

        if (vendedor == null) return (false, "Agricultor no encontrado");

        // Eliminar Persona activa el cascade en BD
        _db.Personas.Remove(vendedor.Persona!);
        await _db.SaveChangesAsync();

        return (true, "Agricultor eliminado correctamente");
    }

    // Mapear entidad Vendedor a DTO de listado
    private AgricultorListadoWeb MapearListado(Vendedor v, TelefonoWeb? tel, DireccionWeb? dir)
    {
        return new AgricultorListadoWeb
        {
            IdVendedor = v.IdVendedor,
            IdPersona = v.IdPersona,
            NombreCompleto = $"{v.Persona!.Nombre} {v.Persona.Apellido}",
            Correo = v.Persona.Usuario?.Correo ?? "",
            Telefono = tel?.Numero ?? "",
            TipoTelefono = tel?.TipoTelefono?.Nombre ?? "",
            Municipio = dir?.Municipio ?? "",
            Ciudad = dir?.Ciudad ?? "",
            Verificado = v.Verificado,
            FechaRegistro = v.Persona.FechaCreacion,
            Activo = v.Persona.Usuario?.Activo ?? false
        };
    }
}
