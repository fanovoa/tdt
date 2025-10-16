using FluentAssertions;

namespace CarritoCompras;

public class AgregarProductoTest
{
    [Theory]
    [InlineData("", false)]
    [InlineData("saxofon", false)]
    [InlineData("computador", true)]
    [InlineData("carro", true)]
    public void Si_AgregaProductoSinNombreValido_Debe_RetornarFalse(string nombreProducto, bool esperado)
    {
        //arrange
        var compra = new Compra();


        //act
        var productoAgregado = compra.AgregarProducto(new Producto(nombreProducto, 1, 0));

        //assert
        productoAgregado.Should().Be(esperado);
    }

    //  AGREGAR CON CANTIDAD MAYOR A CERO
    [Theory]
    [InlineData("carro", 0, 10, false)]
    [InlineData("carro", 101, 10, false)]
    public void SI_AgregaProductoCantidadEsCero_Debe_RetornarFalse(string nombreProducto, int cantidad, double precio,
        bool esperado)
    {
        //arrange
        var compra = new Compra();
        //act
        var productoAgregado = compra.AgregarProducto(new Producto(nombreProducto, cantidad, precio));
        //assert
        productoAgregado.Should().Be(esperado);
    }

    [Theory]
    [InlineData("carro", 3, 100.2, false)]
    public void Si_AgregarProductoPrecioEsDecimal_Debe_RetornarFalse(string nombreProducto, int cantidad, double precio,
        bool esperado)
    {
        //arrange
        var compra = new Compra();
        //act
        var producto = compra.AgregarProducto(new Producto(nombreProducto, cantidad, precio));
        //assert
        producto.Should().Be(esperado);
    }

    //Si agrego 2 productos me debe retornar la cantidad de productos
    [Fact]
    public void Si_AgregoDosProductos_DebeRetornar2()
    {
        //arrange
        var compra = new Compra();
        var mensaje = "";
        var producto1 = new Producto("carro", 1, 0);
        
        //act
        var agregaProducto1 = compra.AgregarProducto(producto1);
        //assert
        producto1.Should().Equals("Cantidad de productos 2");
    }
}