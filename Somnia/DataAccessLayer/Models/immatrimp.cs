using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Parco installato matricole, struttura impianto
/// </summary>
[PrimaryKey("codditt", "imp_progr")]
[Table("immatrimp")]
[Index("codditt", "imp_codartroot", "imp_matricroot", "imp_progr", Name = "IMMATRIMP_Key2")]
public partial class immatrimp
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Identificativo record
    /// </summary>
    [Key]
    public int imp_progr { get; set; }

    /// <summary>
    /// Codice articolo componente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string imp_codart { get; set; } = null!;

    /// <summary>
    /// Matricola componente
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? imp_matric { get; set; }

    /// <summary>
    /// Livello componente
    /// </summary>
    public int imp_level { get; set; }

    /// <summary>
    /// Identificativo elemento padre
    /// </summary>
    public int imp_progrp { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal imp_quant { get; set; }

    /// <summary>
    /// Codice articolo elemento radice
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string imp_codartroot { get; set; } = null!;

    /// <summary>
    /// Matricola elemento radice
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? imp_matricroot { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    public short? imp_ivmid { get; set; }

    /// <summary>
    /// note (es. spiegazione perchè non è più in uso)
    /// </summary>
    [Unicode(false)]
    public string? imp_note { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime imp_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string imp_opnome { get; set; } = null!;
}
