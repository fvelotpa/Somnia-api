using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Linea/Famiglie
/// </summary>
[PrimaryKey("tb_codcfam", "codditt")]
[Table("tabcfam")]
public partial class tabcfam
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codcfam { get; set; } = null!;

    /// <summary>
    /// Descr. Linea
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descfam { get; set; }

    /// <summary>
    /// un. misura (opz)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_unmisfam { get; set; }

    /// <summary>
    /// descr Linea/prodotto (2.a parte)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_descfa2 { get; set; }

    /// <summary>
    /// Cod. dimensione ca
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddica { get; set; } = null!;

    /// <summary>
    /// valore dimensione
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddicv { get; set; } = null!;

    /// <summary>
    /// Cod. tipologia centro di costo/ecc (per l&apos;applic. degli schemi)
    /// </summary>
    public short tb_codtcdc { get; set; }
}
