using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "lse_conto", "codditt", "lse_codlead", "lse_ogprogr")]
[Table("TTLISTSEL")]
[Index("lse_ogprogr", Name = "TTLISTSEL_keyter")]
public partial class TTLISTSEL
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice cliente/fornitore
    /// </summary>
    [Key]
    public int lse_conto { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? lse_note { get; set; }

    /// <summary>
    /// des cliente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? lse_descr1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? lse_citta { get; set; }

    /// <summary>
    /// Num.telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? lse_telef { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? lse_faxtlx { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? lse_email { get; set; }

    /// <summary>
    /// cod.LEAD
    /// </summary>
    [Key]
    public int lse_codlead { get; set; }

    /// <summary>
    /// tipo L=lead C=conto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lse_tipolc { get; set; } = null!;

    /// <summary>
    /// principale (S/N) ( per i valori multipli nello stesso raggrupp.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lse_princip { get; set; } = null!;

    /// <summary>
    /// cod. organig (solo per ill temporaneo)
    /// </summary>
    public int lse_codorga { get; set; }

    /// <summary>
    /// identificativo risorse-contatto nell&apos;ambito dell&apos;organizzazione (può essere zero) (come in listsel)
    /// </summary>
    [Key]
    public int lse_ogprogr { get; set; }
}
