using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sconti per clienti/articoli/classe cliente/classe art./Promozione
/// </summary>
[PrimaryKey("codditt", "so_codart", "so_conto", "so_clscan", "so_clscar", "so_datagg", "so_codtpro", "so_daquant", "so_fase", "so_coddest", "so_codcfam")]
[Table("sconti")]
[Index("so_codart", Name = "sconti_so_key2")]
[Index("so_clscar", Name = "sconti_so_key4")]
public partial class sconti
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string so_codart { get; set; } = null!;

    /// <summary>
    /// Codice Cliente/Fornitore
    /// </summary>
    [Key]
    public int so_conto { get; set; }

    /// <summary>
    /// Classe di sconto sui clienti/fornitori
    /// </summary>
    [Key]
    public short so_clscan { get; set; }

    /// <summary>
    /// Classe di sconto sugli articoli
    /// </summary>
    [Key]
    public int so_clscar { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_scont1 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_scont2 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_scont3 { get; set; }

    /// <summary>
    /// Data decorrenza/aggiornamento
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime so_datagg { get; set; }

    /// <summary>
    /// Data scadenza/fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime so_datscad { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    [Key]
    public short so_codtpro { get; set; }

    /// <summary>
    /// Da quantità
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_daquant { get; set; }

    /// <summary>
    /// A quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_aquant { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal so_scont6 { get; set; }

    /// <summary>
    /// U.M. (riferito a daquant aquant) non usato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string so_unmis { get; set; } = null!;

    /// <summary>
    /// fase (non gestito)
    /// </summary>
    [Key]
    public short so_fase { get; set; }

    /// <summary>
    /// timestamp per concorrenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime so_ultagg { get; set; }

    /// <summary>
    /// Codice Destinazione (non gestito)
    /// </summary>
    [Key]
    public int so_coddest { get; set; }

    /// <summary>
    /// Codice Famiglia/Linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string so_codcfam { get; set; } = null!;
}
