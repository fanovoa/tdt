namespace CarritoCompras;

public record Producto(string Nombre, int Cantidad, double Precio);

public class Compra
{
    public List<Producto> Productos { get; set; }
    public string Mensaje { get; set; } = "Cantidad de productos 2";
    public bool AgregarProducto(Producto producto)
    {
          
        if (!ElProductoEsValido(producto)) return false;
        Productos.Add(producto);
        return true;
        
    }

    private static bool ElProductoEsValido(Producto producto)
    {
        if (!EsNombreValido(producto)) return false;


        if (!EsCantidadValida(producto)) return false;

        if (!ElPrecioNoContieneDecimal(producto)) return false;
        return true;
    }

    private static bool EsNombreValido(Producto producto)
    {
        if (producto.Nombre.Contains("x") || String.IsNullOrEmpty(producto.Nombre))
            return false;
        return true;
    }

    private static bool ElPrecioNoContieneDecimal(Producto producto)
    {
        if (producto.Precio.ToString().Contains("."))
            return false;
        return true;
    }

    private static bool EsCantidadValida(Producto producto)
    {
        if (producto.Cantidad <= 0 || producto.Cantidad > 100)
            return false;
        return true;
    }
}