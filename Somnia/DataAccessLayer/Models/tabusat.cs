using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica beni usati (regime IVA del margine)
/// </summary>
[PrimaryKey("codditt", "tb_codusat")]
[Table("tabusat")]
public partial class tabusat
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. bene usato
    /// </summary>
    [Key]
    public int tb_codusat { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_desusat { get; set; } = null!;

    /// <summary>
    /// G=globale A=analitico F=forfettario S=asta (non gestito)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipo { get; set; } = null!;

    /// <summary>
    /// Solo per forfettario. Percentuale sul prezzo di vendita che idendifica base imponibile (assume solo valori 60 - 50 - 25) in prg è un combo
    /// </summary>
    public short tb_percforf { get; set; }

    /// <summary>
    /// Ulteriore descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tb_note { get; set; }

    /// <summary>
    /// Ceduto totalmente S/N (solo per ANALITICO)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ceduto { get; set; } = null!;
}
