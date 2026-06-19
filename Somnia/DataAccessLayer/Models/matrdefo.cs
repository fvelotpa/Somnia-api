using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi definitivi matricole (copia)
/// </summary>
[PrimaryKey("codditt", "md_codart", "md_fase", "md_magaz", "md_matric", "md_lotto", "md_commeca", "md_ubicaz")]
[Table("matrdefo")]
public partial class matrdefo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string md_codart { get; set; } = null!;

    /// <summary>
    /// fase articolo
    /// </summary>
    [Key]
    public short md_fase { get; set; }

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    [Key]
    public short md_magaz { get; set; }

    /// <summary>
    /// Matricola
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string md_matric { get; set; } = null!;

    /// <summary>
    /// lotto
    /// </summary>
    [Key]
    public int md_lotto { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    [Key]
    public int md_commeca { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string md_ubicaz { get; set; } = null!;

    /// <summary>
    /// Saldo quantità alla data ultimo aggiornamento progressivi matricole di anagrafica ditta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal md_quant { get; set; }

    /// <summary>
    /// valore giacenza (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal md_valore { get; set; }
}
