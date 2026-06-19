using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("dd_coddwim", "dd_progr", "codditt")]
public partial class dwcru
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. analisi
    /// </summary>
    [Key]
    public short dd_coddwim { get; set; }

    /// <summary>
    /// progressivo (dal counter del temporaneo, riscritto ogni volta)
    /// </summary>
    [Key]
    public int dd_progr { get; set; }

    /// <summary>
    /// alias del campo di tabdimd (chiave logica)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string dd_alias { get; set; } = null!;

    /// <summary>
    /// valore minimo per il cruscotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_minimo { get; set; }

    /// <summary>
    /// valore massimo per il cruscotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_massimo { get; set; }

    /// <summary>
    /// Descrizione cruscotto
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string dd_descr { get; set; } = null!;

    /// <summary>
    /// Descrizione2 cruscotto
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? dd_descr2 { get; set; }

    /// <summary>
    /// Nome controllo collegato (chiave logica)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string dd_control { get; set; } = null!;

    /// <summary>
    /// Layout cruscotto
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string dd_layout { get; set; } = null!;

    /// <summary>
    /// fine primo scaglione per applicare colore verde
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_range1fin { get; set; }

    /// <summary>
    /// fine secondo scaglione per applicare colore giallo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_range2fin { get; set; }

    /// <summary>
    /// range S/N: S = inverti verde con rosso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_reverse { get; set; } = null!;
}
