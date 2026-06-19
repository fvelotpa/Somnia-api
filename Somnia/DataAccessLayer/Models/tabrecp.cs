using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Catalogo Premi
/// </summary>
[PrimaryKey("tb_codrecp", "codditt")]
[Table("tabrecp")]
public partial class tabrecp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice catalogo Premi
    /// </summary>
    [Key]
    public int tb_codrecp { get; set; }

    /// <summary>
    /// Descrizione catalogo Premi
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_desrecp { get; set; }

    /// <summary>
    /// Data inizio validità catalogo premi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datini { get; set; }

    /// <summary>
    /// Data fine validità catalogo premi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datfin { get; set; }

    /// <summary>
    /// Data massima ritiro premi
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datmax { get; set; }
}
