using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici Natura giuridica
/// </summary>
[Table("tabngiu")]
public partial class tabngiu
{
    /// <summary>
    /// Codice Categoria
    /// </summary>
    [Key]
    public short tb_codngiu { get; set; }

    /// <summary>
    /// Descrizione Categoria
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desngiu { get; set; }

    /// <summary>
    /// tipo dich.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipodich { get; set; } = null!;

    /// <summary>
    /// Importo tassa sulle società
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_imptsoc { get; set; }
}
