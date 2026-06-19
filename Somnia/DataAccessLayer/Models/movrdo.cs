using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe per rich. di offerta
/// </summary>
[PrimaryKey("rdo_progr", "rdo_conto", "codditt")]
[Table("movrdo")]
public partial class movrdo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero Progressivo di ordlist
    /// </summary>
    [Key]
    public int rdo_progr { get; set; }

    /// <summary>
    /// Cod. Fornitore
    /// </summary>
    [Key]
    public int rdo_conto { get; set; }

    /// <summary>
    /// Tipo rda (O=ord fornit, H=lavoraz)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rdo_rdotipork { get; set; } = null!;

    /// <summary>
    /// Anno Rdo
    /// </summary>
    public short rdo_rdoanno { get; set; }

    /// <summary>
    /// Serie Rdo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rdo_rdoserie { get; set; } = null!;

    /// <summary>
    /// Numero rdo
    /// </summary>
    public int rdo_rdonum { get; set; }

    /// <summary>
    /// Riga rdo
    /// </summary>
    public int rdo_rdoriga { get; set; }

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal rdo_prezzo { get; set; }

    /// <summary>
    /// Sconto 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rdo_scont1 { get; set; }

    /// <summary>
    /// Sconto 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rdo_scont2 { get; set; }

    /// <summary>
    /// Sconto 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rdo_scont3 { get; set; }

    /// <summary>
    /// Sconto 4
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rdo_scont4 { get; set; }

    /// <summary>
    /// Sconto 5
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rdo_scont5 { get; set; }

    /// <summary>
    /// Sconto 6
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rdo_scont6 { get; set; }

    /// <summary>
    /// Prezzo in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal rdo_prezvalc { get; set; }

    /// <summary>
    /// Data consegna confermata da fornit
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rdo_datcons { get; set; }

    /// <summary>
    /// Prezzo un. per umprz
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal rdo_przp { get; set; }

    /// <summary>
    /// Prezzo un. per umprz in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal rdo_przpval { get; set; }

    /// <summary>
    /// genera rdo (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rdo_genera { get; set; } = null!;

    /// <summary>
    /// approvato (S/N) (S=da generare l&apos;ordine) P=prezzi inseriti Q=non disp.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rdo_flappr { get; set; } = null!;

    /// <summary>
    /// Data em. rdo
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rdo_datrdo { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? rdo_note { get; set; }

    /// <summary>
    /// Flag prz netto (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string rdo_flprznet { get; set; } = null!;
}
