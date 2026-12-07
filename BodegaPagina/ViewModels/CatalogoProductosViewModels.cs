using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BodegaPagina.ViewModels;

public sealed class CatalogoProductosIndexViewModel
{
    public string? Buscar { get; set; }
    public int? MarcaId { get; set; }
    public int? CategoriaProductoId { get; set; }
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public string? ListaGeneralEtiqueta { get; set; }
    public string? AvisoPrecio { get; set; }
    public List<SelectListItem> Marcas { get; set; } = new();
    public List<SelectListItem> Categorias { get; set; } = new();
    public IReadOnlyList<ProductoCatalogoFilaViewModel> Productos { get; set; } = Array.Empty<ProductoCatalogoFilaViewModel>();
}

public sealed class ProductoCatalogoFilaViewModel
{
    public int ProductoId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string? Marca { get; set; }
    public string? NombreSubcategoria { get; set; }
    public string? CategoriaSubcategoria { get; set; }
    public string CategoriasTexto { get; set; } = string.Empty;
    public string CodigosBarrasTexto { get; set; } = string.Empty;
    public string ImpuestosTexto { get; set; } = string.Empty;
    public decimal? PrecioVigente { get; set; }
    public string? Moneda { get; set; }
    public bool? EsPrecioPorPeso { get; set; }
}

public sealed class CatalogoProductoDetalleViewModel
{
    public int ProductoId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? Marca { get; set; }
    public string? NombreSubcategoria { get; set; }
    public string? CategoriaSubcategoria { get; set; }
    public List<string> Categorias { get; set; } = new();
    public string UnidadMedida { get; set; } = string.Empty;
    public string AbreviaturaUnidad { get; set; } = string.Empty;
    public bool ControlaInventario { get; set; }
    public bool EsPesable { get; set; }
    public bool PermiteVentaFraccionada { get; set; }
    public short? DiasVidaUtil { get; set; }
    public string? ListaGeneralEtiqueta { get; set; }
    public string? AvisoPrecio { get; set; }
    public decimal? PrecioVigente { get; set; }
    public string? Moneda { get; set; }
    public bool? EsPrecioPorPeso { get; set; }
    public List<CodigoBarrasCatalogoViewModel> CodigosBarras { get; set; } = new();
    public List<ImpuestoCatalogoViewModel> Impuestos { get; set; } = new();
}

public sealed class CodigoBarrasCatalogoViewModel
{
    public string CodigoBarras { get; set; } = string.Empty;
    public string TipoCodigo { get; set; } = string.Empty;
    public DateOnly FechaInicioVigencia { get; set; }
    public DateOnly? FechaFinVigencia { get; set; }
}

public sealed class ImpuestoCatalogoViewModel
{
    public string CodigoImpuesto { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal TasaPorcentaje { get; set; }
    public bool EsIncluidoEnPrecio { get; set; }
}
