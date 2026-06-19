using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Configurazione Bottoni GPV
/// </summary>
[PrimaryKey("codditt", "rb_codstab", "rb_codrere", "rb_pannello", "rb_bottone")]
[Table("rebutton")]
public partial class rebutton
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice stabilimento
    /// </summary>
    [Key]
    public int rb_codstab { get; set; }

    /// <summary>
    /// Codice reparto
    /// </summary>
    [Key]
    public int rb_codrere { get; set; }

    /// <summary>
    /// Pannello assegnazione bottone
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string rb_pannello { get; set; } = null!;

    /// <summary>
    /// Bottone da configurare
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string rb_bottone { get; set; } = null!;

    /// <summary>
    /// Funzione assegnata al pulsante
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rb_funzione { get; set; } = null!;

    /// <summary>
    /// Testo del bottone
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string rb_testo { get; set; } = null!;

    /// <summary>
    /// Immagine assegnata al bottone
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rb_img { get; set; }

    /// <summary>
    /// Valore stringa 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rb_valstr1 { get; set; }

    /// <summary>
    /// Valore stringa 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rb_valstr2 { get; set; }

    /// <summary>
    /// Valore stringa 3
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rb_valstr3 { get; set; }

    /// <summary>
    /// Valore stringa 4
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? rb_valstr4 { get; set; }

    /// <summary>
    /// Valore numerico 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rb_valnum1 { get; set; }

    /// <summary>
    /// Valore numerico 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rb_valnum2 { get; set; }

    /// <summary>
    /// Valore numerico 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rb_valnum3 { get; set; }

    /// <summary>
    /// Valore numerico 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rb_valnum4 { get; set; }

    /// <summary>
    /// valore data 1
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rb_valdata1 { get; set; }

    /// <summary>
    /// Colore del pulsante
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rb_colore { get; set; } = null!;
}
