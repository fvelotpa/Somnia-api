using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Fabb. indipendenti (PPP) (CP3)
/// </summary>
[PrimaryKey("lp_progr", "codditt")]
[Table("fabind")]
public partial class fabind
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo (nei num. usare &apos;P3&apos; 0, blank )
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_progr { get; set; }

    /// <summary>
    /// Cod. articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lp_codart { get; set; } = null!;

    /// <summary>
    /// fase articolo
    /// </summary>
    public short lp_fase { get; set; }

    /// <summary>
    /// Data fabbisogno
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lp_datcons { get; set; }

    /// <summary>
    /// Stato fabbisogno : P=previsionale R=prenotato C=confermato M=modificato (E=evaso, ic evaso S=ripristinato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lp_statofab { get; set; } = null!;

    /// <summary>
    /// Tipo documento (IC)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lp_motipork { get; set; } = null!;

    /// <summary>
    /// Anno (IC)
    /// </summary>
    public short lp_moanno { get; set; }

    /// <summary>
    /// Serie numerazione documento (IC)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lp_moserie { get; set; } = null!;

    /// <summary>
    /// Numero documento (IC)
    /// </summary>
    public int lp_monumord { get; set; }

    /// <summary>
    /// Riga (IC)
    /// </summary>
    public int lp_moriga { get; set; }

    /// <summary>
    /// cod.  cliente
    /// </summary>
    public int lp_conto { get; set; }

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lp_unmis { get; set; } = null!;

    /// <summary>
    /// N. colli
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_colli { get; set; }

    /// <summary>
    /// Unità misura pricipale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lp_ump { get; set; } = null!;

    /// <summary>
    /// Quantità richiesta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_quant { get; set; }

    /// <summary>
    /// Quantità richiesta virtuale (0 se riga annullata)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lp_quantvirt { get; set; }

    /// <summary>
    /// Cod. magazzino
    /// </summary>
    public short lp_codmaga { get; set; }

    /// <summary>
    /// Data consegna richiesta dal cliente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? lp_datconsor { get; set; }

    /// <summary>
    /// note produttive
    /// </summary>
    [Unicode(false)]
    public string? lp_note { get; set; }

    /// <summary>
    /// ci sono delle note ? S/N (se lp_note = null -&gt; N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lp_flnote { get; set; } = null!;

    /// <summary>
    /// Data inserimento riga (per validità d.b.) (nascosto)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lp_datord { get; set; }

    public int lp_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string lp_subcommeca { get; set; } = null!;
}
