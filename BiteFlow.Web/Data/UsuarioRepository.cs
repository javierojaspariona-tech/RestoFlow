using BiteFlow.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BiteFlow.Web.Data;

public class UsuarioRepository
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher _hasher;

    public UsuarioRepository(AppDbContext db, PasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default) =>
        await _db.Usuarios.Include(x => x.Rol).OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres).ToListAsync(ct);

    public async Task<bool> CambiarEstadoAsync(int id, int idUsuarioActual, CancellationToken ct = default)
    {
        var u = await _db.Usuarios.FindAsync(new object[] { id }, ct)
            ?? throw new InvalidOperationException("Usuario no encontrado.");
        if (u.Activo && u.IdUsuario == idUsuarioActual)
            throw new InvalidOperationException("No puedes desactivar tu propia cuenta.");
        u.Activo = !u.Activo;
        await _db.SaveChangesAsync(ct);
        return u.Activo;
    }

    public async Task GuardarAsync(int id, string nombres, string apellidos, string correo, string? password, string rol, CancellationToken ct = default)
    {
        nombres = nombres.Trim();
        apellidos = apellidos.Trim();
        correo = correo.Trim();

        if (await _db.Usuarios.AnyAsync(x => x.Correo == correo && x.IdUsuario != id, ct))
            throw new InvalidOperationException("El correo ya está registrado.");

        var r = await _db.Roles.SingleOrDefaultAsync(x => x.Nombre == rol, ct)
            ?? throw new InvalidOperationException("El rol seleccionado no existe. Ejecuta BiteFlow.Web/Data/Sp/02_seed.sql.");

        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        Usuario u;
        if (id == 0)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Ingresa una contraseña.");
            u = new Usuario
            {
                IdRol = r.IdRol,
                Nombres = nombres,
                Apellidos = apellidos,
                Correo = correo,
                PasswordHash = _hasher.Hash(password),
                Activo = true,
                FechaCreacion = DateTime.Now
            };
            _db.Usuarios.Add(u);
        }
        else
        {
            u = await _db.Usuarios.FindAsync(new object[] { id }, ct)
                ?? throw new InvalidOperationException("Usuario no encontrado.");
            u.Nombres = nombres;
            u.Apellidos = apellidos;
            u.Correo = correo;
            u.IdRol = r.IdRol;
            if (!string.IsNullOrWhiteSpace(password))
                u.PasswordHash = _hasher.Hash(password);
        }
        await _db.SaveChangesAsync(ct);

        if (r.Nombre == Roles.Cliente && !await _db.Clientes.AnyAsync(x => x.IdUsuario == u.IdUsuario, ct))
        {
            _db.Clientes.Add(new Cliente { IdUsuario = u.IdUsuario });
            await _db.SaveChangesAsync(ct);
        }

        await tx.CommitAsync(ct);
    }
}
