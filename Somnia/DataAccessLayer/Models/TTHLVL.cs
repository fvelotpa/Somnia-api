using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "hl_conto", "hl_codice", "codditt")]
[Table("TTHLVL")]
public partial class TTHLVL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice cliente (0= generico, interno)
    /// </summary>
    [Key]
    public int hl_conto { get; set; }

    /// <summary>
    /// Codice attribuito da cliente/interno
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string hl_codice { get; set; } = null!;

    /// <summary>
    /// tipo voce G=generico (conto=0) S=speciale (conto&lt;&gt;0)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string hl_tipovoce { get; set; } = null!;

    /// <summary>
    /// descrizione
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string hl_descr { get; set; } = null!;

    /// <summary>
    /// Note, descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? hl_note { get; set; }

    /// <summary>
    /// un. di misura voce
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string hl_unmis { get; set; } = null!;

    /// <summary>
    /// prezzo a listino di costo (da listini)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal? hl_costoun { get; set; }

    /// <summary>
    /// prezzo a listino di vendita (da listini)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal? hl_prezzoun { get; set; }

    /// <summary>
    /// Note, da listini
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? hl_notelist { get; set; }

    /// <summary>
    /// Da quantità costo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal hl_daquantc { get; set; }

    /// <summary>
    /// A quantità costo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal hl_aquantc { get; set; }

    /// <summary>
    /// Da quantità prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal hl_daquantp { get; set; }

    /// <summary>
    /// A quantità prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal hl_aquantp { get; set; }
}
