using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// quesiti - assegnazioni (ss)
/// </summary>
[PrimaryKey("qsa_progr", "qsa_riga", "codditt")]
public partial class ssquesa
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo del quesito
    /// </summary>
    [Key]
    public int qsa_progr { get; set; }

    /// <summary>
    /// riga , id dell&apos;assegnazione per quel quesito
    /// </summary>
    [Key]
    public int qsa_riga { get; set; }

    /// <summary>
    /// nome operatore (operat) che ha inserito l&apos;assegnazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? qsa_opnome { get; set; }

    /// <summary>
    /// cod. organig di chi ha inserito l&apos;assegnazione
    /// </summary>
    public int qsa_codorga { get; set; }

    /// <summary>
    /// nome operatore (operat) che deve prendere in carico il quesito (a cui è stato assegnato)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? qsa_opnomeinc { get; set; }

    /// <summary>
    /// cod. organig di chi deve prendere  in carico il quesito (sarà op. nts ) (a cui è stato assegnato)
    /// </summary>
    public int qsa_codorgainc { get; set; }

    /// <summary>
    /// data inserim./apertura dell&apos;assegnazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qsa_datins { get; set; }

    /// <summary>
    /// ora ins. (hh,dd) dell&apos;assegnazione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qsa_orains { get; set; }
}
