using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Vettori/Spedizionieri
/// </summary>
[PrimaryKey("tb_codvett", "codditt")]
[Table("tabvett")]
public partial class tabvett
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Vettore
    /// </summary>
    [Key]
    public short tb_codvett { get; set; }

    /// <summary>
    /// Denominazione Vettore (1.a parte)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desvett { get; set; }

    /// <summary>
    /// Denominazione Vettore (2.a parte)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desvet2 { get; set; }

    /// <summary>
    /// Num. telef.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_ntelef { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_nfax { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? tb_vettemail { get; set; }

    /// <summary>
    /// Codice fornitore associato al vettore
    /// </summary>
    public int tb_codforn { get; set; }

    /// <summary>
    /// Iscrizione albo autotrasportatori
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_iscralb { get; set; }
}
