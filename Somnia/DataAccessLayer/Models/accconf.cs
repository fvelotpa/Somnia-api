using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Limitazioni utente/ruolo - tipo documento
/// </summary>
[Table("accconf")]
[Index("ac_tipork", "ac_opnome", "ac_ruolo", "ac_serie", "ac_tipobf", "ac_mmcausale", "ac_magaz", "ac_vis", "codditt", Name = "accconf_keyone")]
public partial class accconf
{
    [Key]
    public int ac_progr { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// ruolo operatore (alternativo al nome operatore)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ac_ruolo { get; set; } = null!;

    /// <summary>
    /// nome dell&apos;operatore (alternativo al ruolo)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ac_opnome { get; set; } = null!;

    /// <summary>
    /// tipork a cui si riferisce la regola: 1 = CG, ! = offerte, mo_tipork = ordini/prop. d&apos;ordine, mm_tipork per doc. di magazzino e note prel.
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ac_tipork { get; set; } = null!;

    /// <summary>
    /// Serie documento (no per CG)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ac_serie { get; set; } = null!;

    /// <summary>
    /// Cod. Tipo bolla/fattura (no per CG)
    /// </summary>
    public short ac_tipobf { get; set; }

    /// <summary>
    /// Cod. Causale Magaz. (no per offerte, ordini, cg)
    /// </summary>
    public short ac_mmcausale { get; set; }

    /// <summary>
    /// Cod. magazzino (no per CG)
    /// </summary>
    public short ac_magaz { get; set; }

    /// <summary>
    /// Cod. Causale CG
    /// </summary>
    public short ac_cgcausale { get; set; }

    /// <summary>
    /// documento inseribile S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_ins { get; set; } = null!;

    /// <summary>
    /// documento visibile in modifica S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_vis { get; set; } = null!;

    /// <summary>
    /// documento modificabile S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_mod { get; set; } = null!;

    /// <summary>
    /// documento cancellabile S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_canc { get; set; } = null!;

    /// <summary>
    /// Modello doc
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string ac_modellidoc { get; set; } = null!;
}
